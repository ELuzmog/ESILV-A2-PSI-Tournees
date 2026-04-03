namespace TourneeFutee
{
    // Résout le problème de voyageur de commerce défini par le graphe `graph`
    // en utilisant l'algorithme de Little
    public class Little
    {
        // TODO : ajouter tous les attributs que vous jugerez pertinents 
        private Graph graph; // référence vers le graphe contenant les villes et les coûts

        // Instancie le planificateur en spécifiant le graphe modélisant un problème de voyageur de commerce
        public Little(Graph graph)
        {
            // TODO : implémenter
            this.graph = graph; // on stocke le graphe pour l'utiliser plus tard
        }

        // Trouve la tournée optimale dans le graphe `this.graph`
        // (c'est à dire le cycle hamiltonien de plus faible coût)
        public Tour ComputeOptimalTour() // Trouve la tournée optimale (cycle hamiltonien minimum)
        {
            // TODO : implémenter

            int n = graph.Order; // nombre de sommets (villes)

            // récupération des noms des sommets
            List<string> names = graph.GetVertexNames();

            // construction matrice des coûts
            Matrix m = new Matrix(n, n, 0);

            // remplissage de la matrice des coûts
            for (int i = 0; i < n; i++) // parcours lignes
            {
                for (int j = 0; j < n; j++) // parcours colonnes
                {
                    if (i == j) // cas diagonale (pas de boucle sur soi-même)
                    {
                        m.SetValue(i, j, float.PositiveInfinity); // interdit
                    }
                    else
                    {
                        try
                        {
                            // on récupère le poids réel dans le graphe
                            float w = graph.GetEdgeWeight(names[i], names[j]);
                            m.SetValue(i, j, w); // on le met dans la matrice
                        }
                        catch
                        {
                            // si pas d'arc -> coût infini
                            m.SetValue(i, j, float.PositiveInfinity);
                        }
                    }
                }
            }

            // liste des arcs sélectionnés dans la solution
            List<(string source, string destination)> includedSegments = new List<(string, string)>();

            // boucle principale (construction progressive de la solution)
            while (includedSegments.Count < n)
            {
                // réduction de la matrice
                ReduceMatrix(m);

                // on choisit l’arc avec le regret maximal
                var (i, j, _) = GetMaxRegret(m);

                // si aucun choix valide -> on arrête
                if (i == -1 || j == -1)
                {
                    break;
                }

                var segment = (names[i], names[j]);

                // on vérifie si cet arc ne crée pas un sous-tour interdit
                if (!IsForbiddenSegment(segment, includedSegments, n))
                {
                    includedSegments.Add(segment); // on accepte l’arc

                    // on interdit le retour direct (évite cycle de taille 2)
                    m.SetValue(j, i, float.PositiveInfinity);

                    // on bloque la ligne i (plus de départ depuis i) et la colonne j (plus d'arrivée vers j)
                    for (int k = 0; k < n; k++)
                    {
                        m.SetValue(i, k, float.PositiveInfinity);
                        m.SetValue(k, j, float.PositiveInfinity);
                    }
                }
                else
                {
                    // sinon on exclut cet arc
                    m.SetValue(i, j, float.PositiveInfinity);
                }
            }

            // construction de l'objet Tour final
            Tour tour = new Tour();

            // on transforme les arcs sélectionnés en tournée réelle
            foreach (var s in includedSegments)
            {
                try
                {
                    float w = graph.GetEdgeWeight(s.source, s.destination); // poids réel
                    tour.AddSegment(s, w); // ajout au tour
                }
                catch
                {
                    // ignore si problème (sécurité)
                }
            }

            return tour; // ignore si problème (sécurité)
        }

        // --- Méthodes utilitaires réalisant des étapes de l'algorithme de Little


        // Réduit la matrice `m` et revoie la valeur totale de la réduction
        // Après appel à cette méthode, la matrice `m` est *modifiée*.
        public static float ReduceMatrix(Matrix m)
        {
            // TODO : implémenter

            float reduction = 0; // total des réductions (borne inférieure)

            // --- Réduction des lignes ---
            for (int i = 0; i < m.NbRows; i++)
            {
                float min = float.PositiveInfinity; // minimum de la ligne

                for (int j = 0; j < m.NbColumns; j++)
                {
                    float v = m.GetValue(i, j); // valeur cellule
                    if (v < min)
                    {
                        min = v; // mise à jour du minimum
                    }
                }

                // si minimum valide (>0 et diférent d'infini)
                if (min != float.PositiveInfinity && min > 0)
                {
                    reduction += min; // ajout au coût total

                    for (int j = 0; j < m.NbColumns; j++)
                    {
                        float v = m.GetValue(i, j);

                        if (v != float.PositiveInfinity)
                        {
                            m.SetValue(i, j, v - min); // soustraction du minimum
                        }
                    }
                }
            }

            // --- Réduction des colonnes ---
            for (int j = 0; j < m.NbColumns; j++)
            {
                float min = float.PositiveInfinity;

                for (int i = 0; i < m.NbRows; i++)
                {
                    float v = m.GetValue(i, j);
                    if (v < min)
                        min = v;
                }

                if (min != float.PositiveInfinity && min > 0)
                {
                    reduction += min;

                    for (int i = 0; i < m.NbRows; i++)
                    {
                        float v = m.GetValue(i, j);

                        if (v != float.PositiveInfinity)
                        {
                            m.SetValue(i, j, v - min);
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

            int bestI = -1; // meilleure ligne
            int bestJ = -1; // meilleure colonne
            float bestRegret = -1; // regret max

            for (int i = 0; i < m.NbRows; i++)
            {
                for (int j = 0; j < m.NbColumns; j++)
                {
                    // on ne regarde que les zéros (arcs candidats)
                    if (m.GetValue(i, j) == 0)
                    {
                        float minRow = float.PositiveInfinity;
                        float minCol = float.PositiveInfinity;

                        // min ligne (hors j)
                        for (int k = 0; k < m.NbColumns; k++)
                        {
                            if (k != j)
                            {
                                float v = m.GetValue(i, k);
                                if (v < minRow)
                                    minRow = v;
                            }
                        }

                        // min colonne (hors i)
                        for (int k = 0; k < m.NbRows; k++)
                        {
                            if (k != i)
                            {
                                float v = m.GetValue(k, j);
                                if (v < minCol)
                                    minCol = v;
                            }
                        }

                        float regret = minRow + minCol; // calcul regret

                        if (regret > bestRegret) // on garde le max
                        {
                            bestRegret = regret;
                            bestI = i;
                            bestJ = j;
                        }
                    }
                }
            }

            return (bestI, bestJ, bestRegret);

        }

        /* Renvoie vrai si le segment `segment` est un trajet parasite, c'est-à-dire s'il ferme prématurément la tournée incluant les trajets contenus dans `includedSegments`
         * Une tournée est incomplète si elle visite un nombre de villes inférieur à `nbCities`
         */
        public static bool IsForbiddenSegment((string source, string destination) segment, List<(string source, string destination)> includedSegments, int nbCities)
        {

            // TODO : implémenter

            if (includedSegments.Count == 0)
            {
                return false; // aucun risque de cycle
            }

            string start = segment.destination; // point de départ
            string end = segment.source; // objectif (boucler)

            int count = 1; // longueur du chemin
            bool found = true;

            // on suit les arcs existants pour voir si on boucle
            while (found && start != end)
            {
                found = false;

                foreach (var s in includedSegments)
                {
                    if (s.source == start) // on avance
                    {
                        start = s.destination;
                        count++;
                        found = true;
                    }
                }
            }

            // si on boucle avant d’avoir visité toutes les villes -> interdit
            return (start == end && count < nbCities);
        }

        // TODO : ajouter toutes les méthodes que vous jugerez pertinentes 

    }
}
