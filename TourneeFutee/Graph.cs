namespace TourneeFutee
{
    public class Graph
    {

        // TODO : ajouter tous les attributs que vous jugerez pertinents 
        private bool directed;
        private float noEdgeValue;

        private Matrix adjacency;
        private List<string> vertexNames;
        private List<float> vertexValues;
        private Dictionary<string, int> nameToIndex;

        // --- Construction du graphe ---

        // Contruit un graphe (`directed`=true => orienté)
        // La valeur `noEdgeValue` est le poids modélisant l'absence d'un arc (0 par défaut)
        public Graph(bool directed, float noEdgeValue = 0)
        {
            // TODO : implémenter
            this.directed = directed;
            this.noEdgeValue = noEdgeValue;

            vertexNames = new List<string>();
            vertexValues = new List<float>();
            nameToIndex = new Dictionary<string, int>();

            adjacency = new Matrix(0, 0, noEdgeValue);
        }


        // --- Propriétés ---

        // Propriété : ordre du graphe
        // Lecture seule
        public int Order
        {
            get { return vertexNames.Count; }    // TODO : implémenter
                                                 // pas de set
        }

        // Propriété : graphe orienté ou non
        // Lecture seule
        public bool Directed
        {
            get { return directed; }    // TODO : implémenter
                                        // pas de set
        }


        // --- Gestion des sommets ---

        // Ajoute le sommet de nom `name` et de valeur `value` (0 par défaut) dans le graphe
        // Lève une ArgumentException s'il existe déjà un sommet avec le même nom dans le graphe
        public void AddVertex(string name, float value = 0)
        {
            // TODO : implémenter
            if (nameToIndex.ContainsKey(name))
            {
                throw new ArgumentException();
            }

            int newIndex = vertexNames.Count;

            vertexNames.Add(name);
            vertexValues.Add(value);
            nameToIndex.Add(name, newIndex);

            adjacency.AddRow(adjacency.NbRows);
            adjacency.AddColumn(adjacency.NbColumns);
        }


        // Supprime le sommet de nom `name` du graphe (et tous les arcs associés)
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public void RemoveVertex(string name)
        {
            // TODO : implémenter
            if (!nameToIndex.ContainsKey(name))
            {
                throw new ArgumentException();
            }

            int index = nameToIndex[name];

            adjacency.RemoveRow(index);
            adjacency.RemoveColumn(index);

            vertexNames.RemoveAt(index);
            vertexValues.RemoveAt(index);

            RebuildIndex();
        }

        // Renvoie la valeur du sommet de nom `name`
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public float GetVertexValue(string name)
        {
            // TODO : implémenter
            if (!nameToIndex.ContainsKey(name))
            {
                throw new ArgumentException();
            }

            int index = nameToIndex[name];
            return vertexValues[index];
        }

        // Affecte la valeur du sommet de nom `name` à `value`
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public void SetVertexValue(string name, float value)
        {
            // TODO : implémenter
            if (!nameToIndex.ContainsKey(name))
            {
                throw new ArgumentException();
            }

            int index = nameToIndex[name];
            vertexValues[index] = value;
        }


        // Renvoie la liste des noms des voisins du sommet de nom `vertexName`
        // (si ce sommet n'a pas de voisins, la liste sera vide)
        // Lève une ArgumentException si le sommet n'a pas été trouvé dans le graphe
        public List<string> GetNeighbors(string vertexName)
        {
            List<string> neighborNames = new List<string>();

            // TODO : implémenter
            if (!nameToIndex.ContainsKey(vertexName))
            {
                throw new ArgumentException();
            }

            int i = nameToIndex[vertexName];

            int j = 0;
            while (j < adjacency.NbColumns)
            {
                if (j != i)
                {
                    float w = adjacency.GetValue(i, j);
                    if (w != noEdgeValue)
                    {
                        neighborNames.Add(vertexNames[j]);
                    }
                }
                j++;
            }

            return neighborNames;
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
                throw new ArgumentException();
            }

            int i = nameToIndex[sourceName];
            int j = nameToIndex[destinationName];

            if (directed)
            {
                if (adjacency.GetValue(i, j) != noEdgeValue)
                {
                    throw new ArgumentException();
                }

                adjacency.SetValue(i, j, weight);
            }
            else
            {
                if (adjacency.GetValue(i, j) != noEdgeValue || adjacency.GetValue(j, i) != noEdgeValue)
                {
                    throw new ArgumentException();
                }

                adjacency.SetValue(i, j, weight);
                adjacency.SetValue(j, i, weight);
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

            int i = nameToIndex[sourceName];
            int j = nameToIndex[destinationName];

            if (directed)
            {
                if (adjacency.GetValue(i, j) == noEdgeValue)
                {
                    throw new ArgumentException();
                }

                adjacency.SetValue(i, j, noEdgeValue);
            }
            else
            {
                if (adjacency.GetValue(i, j) == noEdgeValue)
                {
                    throw new ArgumentException();
                }

                adjacency.SetValue(i, j, noEdgeValue);
                adjacency.SetValue(j, i, noEdgeValue);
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

            float w = adjacency.GetValue(i, j);
            if (w == noEdgeValue)
            {
                throw new ArgumentException();
            }

            return w;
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

            adjacency.SetValue(i, j, weight);

            if (!directed)
            {
                adjacency.SetValue(j, i, weight);
            }
        }

        // TODO : ajouter toutes les méthodes que vous jugerez pertinentes 
        private void RebuildIndex()
        {
            nameToIndex.Clear();

            int k = 0;
            while (k < vertexNames.Count)
            {
                nameToIndex.Add(vertexNames[k], k);
                k++;
            }
        }
    }


}
