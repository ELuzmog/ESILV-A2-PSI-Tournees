namespace TourneeFutee
{
    public class Graph
    {

        // TODO : ajouter tous les attributs que vous jugerez pertinents 
        private bool directed; // indique si le graphe est orienté (true) ou non (false)
        private float noEdgeValue; // valeur utilisée pour représenter l'absence d'arc dans la matrice

        private Matrix adjacency; // matrice d'adjacence qui stocke les poids des arcs
        private List<string> vertexNames; // liste des noms des sommets (index = position dans la matrice)
        private List<float> vertexValues; // valeurs associées aux sommets (parallèle à vertexNames)
        private Dictionary<string, int> nameToIndex; // permet de retrouver rapidement l'indice d’un sommet à partir de son nom

        // --- Construction du graphe ---

        // Contruit un graphe (`directed`=true => orienté)
        // La valeur `noEdgeValue` est le poids modélisant l'absence d'un arc (0 par défaut)
        public Graph(bool isOriented, float noEdgeValue = 0)
        {
            // TODO : implémenter

            this.directed = isOriented; // on stocke si le graphe est orienté ou non
            this.noEdgeValue = noEdgeValue; // valeur spéciale utilisée pour dire "pas d'arc"

            vertexNames = new List<string>(); // liste dynamique pour stocker les noms des sommets
            vertexValues = new List<float>(); // liste parallèle pour stocker les valeurs associées
            nameToIndex = new Dictionary<string, int>(); // permet accès rapide nom -> index en O(1)

            adjacency = new Matrix(0, 0, noEdgeValue); // matrice vide initialement (aucun sommet)
        }

        // Constructeur de compatibilité (LittleTests)
        // Certains tests utilisent le paramètre nommé "directed" au lieu de "isOriented"
        // Ce constructeur redirige donc vers le constructeur principal pour éviter les erreurs
        public Graph(bool directed) : this(isOriented: directed, noEdgeValue: 0)
        {
        }


        // --- Propriétés ---

        // Propriété : ordre du graphe
        // Lecture seule
        public int Order
        {
            get { return vertexNames.Count; }    // TODO : implémenter
                                                 // pas de set
        }

        // Attendu par les tests
        // Certains tests utilisent VertexCount au lieu de Order
        // Permet de renvoyer simplement le nombre de sommets du graphe
        public int VertexCount
        {
            get { return vertexNames.Count; }
        }

        // Propriété : graphe orienté ou non
        // Lecture seule
        public bool Directed
        {
            get { return directed; }    // TODO : implémenter
                                        // pas de set
        }

        // Attendu par les tests
        // Certains tests utilisent IsOriented au lieu de Directed
        // Cette propriété renvoie donc la même information que Directed
        public bool IsOriented
        {
            get { return directed; }
        }


        // --- Gestion des sommets ---

        // Ajoute le sommet de nom `name` et de valeur `value` (0 par défaut) dans le graphe
        // Lève une ArgumentException s'il existe déjà un sommet avec le même nom dans le graphe
        public void AddVertex(string name, float value = 0)
        {
            // TODO : implémenter
            if (nameToIndex.ContainsKey(name)) // vérifie si le sommet existe déjà (unicité des noms)
            {
                throw new ArgumentException(); // on interdit les doublons
            }

            int newIndex = vertexNames.Count; // le nouvel index correspond à la taille actuelle

            vertexNames.Add(name); // ajout du nom dans la liste
            vertexValues.Add(value); // ajout de la valeur associée
            nameToIndex.Add(name, newIndex); // mise à jour du dictionnaire pour accès rapide

            // IMPORTANT : garder la matrice carrée
            adjacency.AddRow(adjacency.NbRows); // ajoute une ligne pour le nouveau sommet
            adjacency.AddColumn(adjacency.NbColumns); // ajoute une colonne pour le nouveau sommet
            // On garantit que la matrice reste n x n
        }


        // Supprime le sommet de nom `name` du graphe (et tous les arcs associés)
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public void RemoveVertex(string name)
        {
            // TODO : implémenter

            if (!nameToIndex.ContainsKey(name)) // vérifie que le sommet existe
            {
                throw new ArgumentException(); // sinon erreur
            }

            int index = nameToIndex[name]; // récupération de l'indice du sommet

            adjacency.RemoveRow(index); // suppression de la ligne correspondante (tous les arcs sortants)
            adjacency.RemoveColumn(index); // suppression de la colonne (tous les arcs entrants)

            vertexNames.RemoveAt(index); // suppression du nom dans la liste
            vertexValues.RemoveAt(index); // suppression de la valeur associée

            RebuildIndex(); // reconstruction complète des indices (car ils ont changé)
        }

        // Renvoie la valeur du sommet de nom `name`
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public float GetVertexValue(string name)
        {
            // TODO : implémenter

            if (!nameToIndex.ContainsKey(name)) // vérifie que le sommet existe
            {
                throw new ArgumentException();
            }

            int index = nameToIndex[name]; // récupération de l'indice
            return vertexValues[index]; // retourne la valeur correspondante
        }

        // Affecte la valeur du sommet de nom `name` à `value`
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public void SetVertexValue(string name, float value)
        {
            // TODO : implémenter

            if (!nameToIndex.ContainsKey(name)) // vérifie que le sommet existe
            {
                throw new ArgumentException();
            }

            int index = nameToIndex[name]; // récupération index
            vertexValues[index] = value; // mise à jour de la valeur
        }

        // Attendu par les tests
        // Permet de vérifier rapidement si un sommet existe dans le graphe
        // Utilise le dictionnaire pour un accès en O(1)
        public bool ContainsVertex(string name)
        {
            return nameToIndex.ContainsKey(name);
        }

        // Renvoie la liste des noms des voisins du sommet de nom `vertexName`
        // (si ce sommet n'a pas de voisins, la liste sera vide)
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public List<string> GetNeighbors(string vertexName)
        {
            List<string> neighborNames = new List<string>(); // liste des voisins à retourner

            // TODO : implémenter

            if (!nameToIndex.ContainsKey(vertexName)) // vérifie existence
            {
                throw new ArgumentException();
            }

            int i = nameToIndex[vertexName]; // index du sommet source

            for (int j = 0; j < adjacency.NbColumns; j++) // on parcourt toutes les colonnes
            {
                if (j != i) // on ignore la diagonale (pas de boucle sur soi-même)
                {
                    float w = adjacency.GetValue(i, j); // poids de l'arc i -> j

                    // FIX : gestion robuste (0 + infini)
                    if (w != noEdgeValue && !float.IsInfinity(w)) // on vérifie qu'un arc existe réellement
                    {
                        neighborNames.Add(vertexNames[j]); // on ajoute le sommet voisin
                    }
                }
            }

            return neighborNames; // retourne tous les voisins trouvés
        }

        // --- Gestion des arcs ---

        /* Ajoute un arc allant du sommet nommé `sourceName` au sommet nommé `destinationName`, avec le poids `weight` (1 par défaut)
         * Si le graphe n'est pas orienté, ajoute aussi l'arc inverse, avec le même poids
         * Lève une ArgumentException dans les cas suivants :
         * - un des sommets n'a pas été trouvé dans le graphe (source et/ou destination)
         * - il existe déjà un arc avec ces extrémités
         */
        public void AddEdge(string sourceName, string destinationName, float weight = 1)
        {
            // TODO : implémenter

            if (!nameToIndex.ContainsKey(sourceName) || !nameToIndex.ContainsKey(destinationName))
            {
                throw new ArgumentException(); // erreur si un sommet n'existe pas
            }

            int i = nameToIndex[sourceName]; // index source
            int j = nameToIndex[destinationName]; // index destination

            if (directed) // cas graphe orienté
            {
                if (adjacency.GetValue(i, j) != noEdgeValue && !float.IsInfinity(adjacency.GetValue(i, j)))
                {
                    throw new ArgumentException(); // arc déjà existant
                }

                adjacency.SetValue(i, j, weight); // ajout de l'arc i -> j
            }
            else // cas non orienté
            {
                if ((adjacency.GetValue(i, j) != noEdgeValue && !float.IsInfinity(adjacency.GetValue(i, j))) || (adjacency.GetValue(j, i) != noEdgeValue && !float.IsInfinity(adjacency.GetValue(j, i))))
                {
                    throw new ArgumentException(); // arc déjà existant dans un sens ou l'autre
                }

                adjacency.SetValue(i, j, weight); // ajout i -> j
                adjacency.SetValue(j, i, weight); // ajout j -> i (symétrie)
            }
        }

        /* Supprime l'arc allant du sommet nommé `sourceName` au sommet nommé `destinationName` du graphe
         * Si le graphe n'est pas orienté, supprime aussi l'arc inverse
         * Lève une ArgumentException dans les cas suivants :
         * - un des sommets n'a pas été trouvé dans le graphe (source et/ou destination)
         * - l'arc n'existe pas
         */
        public void RemoveEdge(string sourceName, string destinationName)
        {
            // TODO : implémenter

            if (!nameToIndex.ContainsKey(sourceName) || !nameToIndex.ContainsKey(destinationName))
            {
                throw new ArgumentException();
            }

            int i = nameToIndex[sourceName]; // index source
            int j = nameToIndex[destinationName]; // index destination

            if (directed)
            {
                if (adjacency.GetValue(i, j) == noEdgeValue) // vérifie existence arc
                {
                    throw new ArgumentException();
                }

                adjacency.SetValue(i, j, noEdgeValue); // suppression arc i -> j
            }
            else
            {
                if (adjacency.GetValue(i, j) == noEdgeValue && adjacency.GetValue(j, i) == noEdgeValue)
                {
                    throw new ArgumentException(); // aucun arc dans les deux sens
                }

                adjacency.SetValue(i, j, noEdgeValue); // suppression i -> j
                adjacency.SetValue(j, i, noEdgeValue); // suppression j -> i
            }
        }

        /* Renvoie le poids de l'arc allant du sommet nommé `sourceName` au sommet nommé `destinationName`
         * Si le graphe n'est pas orienté, GetEdgeWeight(A, B) = GetEdgeWeight(B, A) 
         * Lève une ArgumentException dans les cas suivants :
         * - un des sommets n'a pas été trouvé dans le graphe (source et/ou destination)
         * - l'arc n'existe pas
         */
        public float GetEdgeWeight(string sourceName, string destinationName)
        {
            // TODO : implémenter

            if (!nameToIndex.ContainsKey(sourceName) || !nameToIndex.ContainsKey(destinationName))
            {
                throw new ArgumentException();
            }

            int i = nameToIndex[sourceName];
            int j = nameToIndex[destinationName];

            float w = adjacency.GetValue(i, j); // récupération du poids

            if (w == noEdgeValue || float.IsInfinity(w)) // vérifie existence
            {
                throw new ArgumentException();
            }

            return w; // retourne le poids
        }

        /* Affecte le poids l'arc allant du sommet nommé `sourceName` au sommet nommé `destinationName` à `weight` 
         * Si le graphe n'est pas orienté, affecte le même poids à l'arc inverse
         * Lève une ArgumentException si un des sommets n'a pas été trouvé dans le graphe (source et/ou destination)
         */
        public void SetEdgeWeight(string sourceName, string destinationName, float weight)
        {
            // TODO : implémenter

            if (!nameToIndex.ContainsKey(sourceName) || !nameToIndex.ContainsKey(destinationName))
            {
                throw new ArgumentException();
            }

            int i = nameToIndex[sourceName];
            int j = nameToIndex[destinationName];

            adjacency.SetValue(i, j, weight); // mise à jour du poids

            if (!directed) // si non orienté
            {
                adjacency.SetValue(j, i, weight); // on maintient la symétrie
            }
        }

        // TODO : ajouter toutes les méthodes que vous jugerez pertinentes

        private void RebuildIndex()
        {
            nameToIndex.Clear(); // on vide le dictionnaire

            for (int k = 0; k < vertexNames.Count; k++) // on parcourt tous les sommets
            {
                nameToIndex.Add(vertexNames[k], k); // on recrée le mapping nom -> index
            }
        }

        // Retourne la liste des noms des sommets
        public List<string> GetVertexNames()
        {
            return new List<string>(vertexNames); // retourne une copie (évite modification externe)
        }
    }
}