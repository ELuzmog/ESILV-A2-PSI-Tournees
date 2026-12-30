namespace TourneeFutee
{
    // Résout le problème de voyageur de commerce défini par le graphe `graph`
    // en utilisant l'algorithme de Little
    public class Little
    {
        // TODO : ajouter tous les attributs que vous jugerez pertinents 
        private Graph graph; // stockage du graphe
        private float bestCost = float.PositiveInfinity; // meilleure solution trouvée (borne sup initialisée à +infini)
        private List<(string, string)> bestTour = new List<(string, string)>(); // meilleure tournée trouvée jusqu'à présent

        // Instancie le planificateur en spécifiant le graphe modélisant un problème de voyageur de commerce
        public Little(Graph graph)
        {
            // TODO : implémenter
            this.graph = graph; // on mémorise le graphe pour l'utiliser dans l'algorithme
        }

        // Trouve la tournée optimale dans le graphe `this.graph`
        // (c'est à dire le cycle hamiltonien de plus faible coût)
        public Tour ComputeOptimalTour()
        {
            // TODO : implémenter

            int n = graph.Order; // nombre de villes (taille du problème)
            List<string> names = graph.GetVertexNames(); // liste des noms des sommets

            Matrix m = BuildCostMatrix(names); // construction de la matrice des coûts initiale

            Solve(m, new List<(string, string)>(), 0, names); // lancement de l'algorithme récursif

            Tour t = new Tour(); // objet résultat

            // bestTour contient les arcs dans l'ordre où l'algorithme les a choisis
            // On les remet bout à bout depuis le premier sommet, pour obtenir l'ordre de passage
            string current = n > 0 ? names[0] : "";

            for (int k = 0; k < bestTour.Count; k++)
            {
                var s = bestTour.Find(arc => arc.Item1 == current); // arc qui part du sommet courant
                float w = graph.GetEdgeWeight(s.Item1, s.Item2); // récupération du poids réel
                t.AddSegment(s, w); // ajout dans la tournée finale
                current = s.Item2; // on avance au sommet suivant
            }

            return t; // retourne la meilleure tournée trouvée
        }

        // --- Méthodes utilitaires réalisant des étapes de l'algorithme de Little

        // Réduit la matrice `m` et revoie la valeur totale de la réduction
        // Après appel à cette méthode, la matrice `m` est *modifiée*.
        public static float ReduceMatrix(Matrix m)
        {
            // TODO : implémenter

            float reduction = 0; // coût total ajouté (borne inférieure)

            // réduction lignes
            for (int i = 0; i < m.NbRows; i++) // on parcourt chaque ligne
            {
                float min = float.PositiveInfinity; // on cherche le minimum de la ligne

                for (int j = 0; j < m.NbColumns; j++) // parcours des colonnes
                {
                    float v = m.GetValue(i, j); // valeur de la cellule
                    if (v < min)
                    {
                        min = v; // mise à jour du minimum
                    }
                }

                if (min != float.PositiveInfinity && min > 0) // si réduction utile
                {
                    reduction += min; // on ajoute à la borne

                    for (int j = 0; j < m.NbColumns; j++) // on soustrait le minimum à la ligne
                    {
                        if (!float.IsInfinity(m.GetValue(i, j))) // on ignore les infinis
                        {
                            m.SetValue(i, j, m.GetValue(i, j) - min); // réduction effective
                        }
                    }
                }
            }

            // réduction colonnes
            for (int j = 0; j < m.NbColumns; j++) // parcours colonnes
            {
                float min = float.PositiveInfinity; // minimum colonne

                for (int i = 0; i < m.NbRows; i++) // parcours lignes
                {
                    float v = m.GetValue(i, j);
                    if (v < min)
                    {
                        min = v; // mise à jour
                    }
                }

                if (min != float.PositiveInfinity && min > 0) // si réduction possible
                {
                    reduction += min; // ajout au coût

                    for (int i = 0; i < m.NbRows; i++) // soustraction colonne
                    {
                        if (!float.IsInfinity(m.GetValue(i, j)))
                        {
                            m.SetValue(i, j, m.GetValue(i, j) - min);
                        }
                    }
                }
            }

            return reduction; // retourne la borne inférieure ajoutée
        }

        // Renvoie le regret de valeur maximale dans la matrice de coûts `m` sous la forme d'un tuple `(int i, int j, float value)`
        // où `i`, `j`, et `value` contiennent respectivement la ligne, la colonne et la valeur du regret maximale
        public static (int i, int j, float value) GetMaxRegret(Matrix m)
        {
            // TODO : implémenter

            int bestI = -1; // meilleure ligne trouvée
            int bestJ = -1; // meilleure colonne trouvée
            float bestRegret = -1; // meilleur regret

            for (int i = 0; i < m.NbRows; i++) // parcours lignes
            {
                for (int j = 0; j < m.NbColumns; j++) // parcours colonnes
                {
                    if (m.GetValue(i, j) == 0) // on ne regarde que les zéros (candidats)
                    {
                        float minRow = float.PositiveInfinity; // min ligne hors j
                        float minCol = float.PositiveInfinity; // min colonne hors i

                        for (int k = 0; k < m.NbColumns; k++) // parcours ligne
                        {
                            if (k != j)
                            {
                                minRow = Math.Min(minRow, m.GetValue(i, k)); // minimum ligne
                            }
                        }

                        for (int k = 0; k < m.NbRows; k++) // parcours colonne
                        {
                            if (k != i)
                            {
                                minCol = Math.Min(minCol, m.GetValue(k, j)); // minimum colonne
                            }
                        }

                        float regret = minRow + minCol; // calcul du regret

                        if (regret > bestRegret) // on garde le maximum
                        {
                            bestRegret = regret;
                            bestI = i;
                            bestJ = j;
                        }
                    }
                }
            }

            return (bestI, bestJ, bestRegret); // retourne la meilleure position
        }

        /* Renvoie vrai si le segment `segment` est un trajet parasite, c'est-à-dire s'il ferme prématurément la tournée incluant les trajets contenus dans `includedSegments`
         * Une tournée est incomplète si elle visite un nombre de villes inférieur à `nbCities`
         */
        public static bool IsForbiddenSegment((string source, string destination) segment, List<(string source, string destination)> includedSegments, int nbCities)
        {
            // TODO : implémenter

            // On crée une copie de la liste des segments déjà inclus et on ajoute le nouveau segment que l'on souhaite tester
            List<(string source, string destination)> segments = new List<(string source, string destination)>(includedSegments);
            segments.Add(segment);

            // Pour chaque sommet de départ possible
            for (int i = 0; i < segments.Count; i++)
            {
                string start = segments[i].source; // point de départ du parcours
                string current = start; // sommet courant dans le parcours
                int count = 0; // nombre de sommets visités

                bool finished = false; // indique si on ne peut plus avancer

                // On suit les arcs comme une chaîne
                while (!finished)
                {
                    finished = true; // on suppose qu'on ne va pas trouver de suite

                    for (int j = 0; j < segments.Count; j++)
                    {
                        if (segments[j].source == current) // si un segment part du sommet courant
                        {
                            current = segments[j].destination; // on avance
                            count++; // on compte un sommet de plus
                            finished = false; // on a trouvé une suite

                            break; // on sort du for pour continuer le while
                        }
                    }

                    // Si on revient au point de départ → cycle détecté
                    if (current == start)
                    {
                        // Si le cycle ne contient pas toutes les villes → sous-tour interdit
                        if (count < nbCities)
                        {
                            return true;
                        }
                        else
                        {
                            return false; // cycle complet autorisé
                        }
                    }
                }
            }

            // Aucun sous-tour détecté -> segment autorisé
            return false;
        }

        // TODO : ajouter toutes les méthodes que vous jugerez pertinentes 

        /* Méthode récursive principale de l'algorithme de Little
         * Elle explore l’arbre de recherche en construisant progressivement une tournée
         * Paramètres :
         * - m : matrice des coûts (modifiée à chaque étape)
         * - current : liste des arcs déjà sélectionnés
         * - cost : borne inférieure actuelle
         * - names : correspondance indices -> noms des sommets
         */
        private void Solve(Matrix m, List<(string, string)> current, float cost, List<string> names)
        {
            cost += ReduceMatrix(m); // mise à jour de la borne inférieure

            if (cost >= bestCost)
            {
                return; // inutile de continuer si pire que la meilleure solution
            }

            if (current.Count == names.Count) // si tous les arcs sont choisis
            {
                bestCost = cost; // mise à jour du meilleur coût
                bestTour = new List<(string, string)>(current); // sauvegarde de la solution
                return;
            }

            var (i, j, _) = GetMaxRegret(m); // choix du meilleur arc (regret max)

            if (i == -1) return; // aucun choix possible

            var edge = (names[i], names[j]); // conversion indices -> noms

            // branche inclusion
            if (!IsForbiddenSegment(edge, current, names.Count)) // vérifie qu'on ne crée pas un cycle interdit
            {
                Matrix m1 = CopyMatrix(m); // copie de la matrice
                List<(string, string)> cur1 = new List<(string, string)>(current); // copie de la solution

                cur1.Add(edge); // ajout du segment

                for (int k = 0; k < m1.NbColumns; k++)
                {
                    m1.SetValue(i, k, float.PositiveInfinity); // bloque la ligne
                }

                for (int k = 0; k < m1.NbRows; k++)
                {
                    m1.SetValue(k, j, float.PositiveInfinity); // bloque la colonne
                }

                if (names.Count > 2) // avec deux villes, le retour direct est la seule tournée possible
                {
                    m1.SetValue(j, i, float.PositiveInfinity); // interdit retour direct
                }

                Solve(m1, cur1, cost, names); // appel récursif
            }

            // branche exclusion
            Matrix m2 = CopyMatrix(m); // copie matrice
            m2.SetValue(i, j, float.PositiveInfinity); // interdit cet arc

            Solve(m2, current, cost, names); // appel récursif
        }

        /* Construit la matrice des coûts à partir du graphe
         * Chaque case (i,j) contient le coût de l'arc i -> j
         * Si aucun arc n'existe, on met +infini
         * La diagonale est aussi mise à +infini (pas de boucle sur soi-même)
         */
        private Matrix BuildCostMatrix(List<string> names)
        {
            int n = names.Count; // nombre de sommets
            Matrix m = new Matrix(n, n, 0); // création matrice

            for (int i = 0; i < n; i++) // lignes
            {
                for (int j = 0; j < n; j++) // colonnes
                {
                    if (i == j) // diagonale
                    {
                        m.SetValue(i, j, float.PositiveInfinity); // interdit boucle
                    }
                    else
                    {
                        try
                        {
                            m.SetValue(i, j, graph.GetEdgeWeight(names[i], names[j])); // poids réel
                        }
                        catch
                        {
                            m.SetValue(i, j, float.PositiveInfinity); // pas d'arc = infini
                        }
                    }
                }
            }

            return m; // retourne matrice
        }

        /* Crée une copie complète d'une matrice
         * Nécessaire car chaque branche doit manipuler sa propre matrice
         * Sans copie, toutes les branches modifieraient la même matrice -> bug
         */
        private Matrix CopyMatrix(Matrix m)
        {
            Matrix copy = new Matrix(m.NbRows, m.NbColumns, 0); // nouvelle matrice

            for (int i = 0; i < m.NbRows; i++) // lignes
            {
                for (int j = 0; j < m.NbColumns; j++) // colonnes
                {
                    copy.SetValue(i, j, m.GetValue(i, j)); // copie valeur par valeur
                }
            }

            return copy; // retourne copie indépendante
        }
    }
}