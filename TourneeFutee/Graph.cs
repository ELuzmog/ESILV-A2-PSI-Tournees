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
        public Graph(bool directed, float noEdgeValue = 0)
        {
            // TODO : implémenter
            this.directed = directed; // on stocke le type du graphe (orienté ou non)
            this.noEdgeValue = noEdgeValue; // valeur représentant l'absence d'arc

            vertexNames = new List<string>(); // initialisation liste des noms
            vertexValues = new List<float>(); // initialisation liste des valeurs
            nameToIndex = new Dictionary<string, int>(); // initialisation du dictionnaire

            adjacency = new Matrix(0, 0, noEdgeValue); // matrice vide au départ (0 sommet)
        }


        // --- Propriétés ---

        // Propriété : ordre du graphe
        // Lecture seule
        public int Order
        {
            // TODO : implémenter
            get { return vertexNames.Count; }    // nombre de sommets = taille de la liste
                                                 // pas de set
        }

        // Propriété : graphe orienté ou non
        // Lecture seule
        public bool Directed
        {
            // TODO : implémenter
            get { return directed; }    // retourne le type du graphe
                                        // pas de set
        }


        // --- Gestion des sommets ---

        // Ajoute le sommet de nom `name` et de valeur `value` (0 par défaut) dans le graphe
        // Lève une ArgumentException s'il existe déjà un sommet avec le même nom dans le graphe
        public void AddVertex(string name, float value = 0)
        {
            // TODO : implémenter
            if (nameToIndex.ContainsKey(name)) // vérifie si le sommet existe déjà
            {
                throw new ArgumentException(); // erreur si doublon
            }

            int newIndex = vertexNames.Count; // nouvel indice = taille actuelle

            vertexNames.Add(name); // ajout du nom
            vertexValues.Add(value); // ajout de la valeur
            nameToIndex.Add(name, newIndex); // association nom -> index

            adjacency.AddRow(adjacency.NbRows); // ajoute une ligne (nouveau sommet)
            adjacency.AddColumn(adjacency.NbColumns); // ajoute une colonne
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

            int index = nameToIndex[name]; // récupération de l'indice

            adjacency.RemoveRow(index); // suppression ligne dans la matrice
            adjacency.RemoveColumn(index); // suppression colonne

            vertexNames.RemoveAt(index); // suppression du nom
            vertexValues.RemoveAt(index); // suppression de la valeur

            RebuildIndex(); // reconstruction du dictionnaire (indices changent)
        }

        // Renvoie la valeur du sommet de nom `name`
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public float GetVertexValue(string name)
        {
            // TODO : implémenter
            if (!nameToIndex.ContainsKey(name)) // vérification existence
            {
                throw new ArgumentException();
            }

            int index = nameToIndex[name]; // récupération index
            return vertexValues[index]; // retourne la valeur
        }

        // Affecte la valeur du sommet de nom `name` à `value`
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public void SetVertexValue(string name, float value)
        {
            // TODO : implémenter
            if (!nameToIndex.ContainsKey(name)) // vérification existence
            {
                throw new ArgumentException();
            }

            int index = nameToIndex[name]; // récupération index
            vertexValues[index] = value; // modification de la valeur
        }


        // Renvoie la liste des noms des voisins du sommet de nom `vertexName`
        // (si ce sommet n'a pas de voisins, la liste sera vide)
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public List<string> GetNeighbors(string vertexName)
        {
            List<string> neighborNames = new List<string>(); // liste résultat

            // TODO : implémenter
            if (!nameToIndex.ContainsKey(vertexName)) // vérifie existence sommet
            {
                throw new ArgumentException();
            }

            int i = nameToIndex[vertexName]; // indice du sommet

            int j = 0;
            while (j < adjacency.NbColumns) // parcours des colonnes
            {
                if (j != i) // on évite la diagonale (pas de boucle sur lui-même)
                {
                    float w = adjacency.GetValue(i, j); // poids de l'arc
                    if (w != noEdgeValue) // s'il existe un arc
                    {
                        neighborNames.Add(vertexNames[j]); // ajout du voisin
                    }
                }
                j++; // colonne suivante
            }

            return neighborNames; // retourne la liste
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
            if (!nameToIndex.ContainsKey(sourceName) || !nameToIndex.ContainsKey(destinationName)) // vérifie existence sommets
            {
                throw new ArgumentException();
            }

            int i = nameToIndex[sourceName]; // indice source
            int j = nameToIndex[destinationName]; // indice destination

            if (directed) // cas graphe orienté
            {
                if (adjacency.GetValue(i, j) != noEdgeValue) // arc déjà existant
                {
                    throw new ArgumentException();
                }

                adjacency.SetValue(i, j, weight); // ajout arc i -> j
            }
            else // cas non orienté
            {
                if (adjacency.GetValue(i, j) != noEdgeValue || adjacency.GetValue(j, i) != noEdgeValue)
                {
                    throw new ArgumentException();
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
            if (!nameToIndex.ContainsKey(sourceName) || !nameToIndex.ContainsKey(destinationName)) // vérifie existence sommets
            {
                throw new ArgumentException();
            }

            int i = nameToIndex[sourceName]; // indice source
            int j = nameToIndex[destinationName]; // indice destination

            if (directed) // cas graphe orienté
            {
                if (adjacency.GetValue(i, j) == noEdgeValue) // arc inexistant
                {
                    throw new ArgumentException();
                }

                adjacency.SetValue(i, j, noEdgeValue); // suppression
            }
            else  // cas non orienté
            {
                if (adjacency.GetValue(i, j) == noEdgeValue)
                {
                    throw new ArgumentException();
                }

                adjacency.SetValue(i, j, noEdgeValue); // suppression i->j
                adjacency.SetValue(j, i, noEdgeValue); // suppression j->i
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
            if (!nameToIndex.ContainsKey(sourceName) || !nameToIndex.ContainsKey(destinationName)) // vérifie existence sommets
            {
                throw new ArgumentException();
            }

            int i = nameToIndex[sourceName]; // indice source
            int j = nameToIndex[destinationName]; // indice destination

            float w = adjacency.GetValue(i, j); // récupération du poids
            if (w == noEdgeValue) // pas d'arc
            {
                throw new ArgumentException();
            }

            return w; // retourne poids
        }

        /* Affecte le poids l'arc allant du sommet nommé `sourceName` au sommet nommé `destinationName` à `weight` 
         * Si le graphe n'est pas orienté, affecte le même poids à l'arc inverse
         * Lève une ArgumentException si un des sommets n'a pas été trouvé dans le graphe (source et/ou destination)
         */
        public void SetEdgeWeight(string sourceName, string destinationName, float weight)
        {
            // TODO : implémenter
            if (!nameToIndex.ContainsKey(sourceName) || !nameToIndex.ContainsKey(destinationName)) // vérifie existence sommets
            {
                throw new ArgumentException();
            }

            int i = nameToIndex[sourceName]; // indice source
            int j = nameToIndex[destinationName]; // indice destination

            adjacency.SetValue(i, j, weight); // modifie poids

            if (!directed) // si non orienté
            {
                adjacency.SetValue(j, i, weight); // symétrie
            }
        }

        // TODO : ajouter toutes les méthodes que vous jugerez pertinentes 
        private void RebuildIndex()
        {
            nameToIndex.Clear(); // on vide le dictionnaire

            int k = 0;
            while (k < vertexNames.Count) // on reconstruit
            {
                nameToIndex.Add(vertexNames[k], k); // nouveau mapping nom -> index
                k++;
            }
        }

        // Retourne la liste des noms des sommets
        public List<string> GetVertexNames()
        {
            return new List<string>(vertexNames);
        }
    }


}
