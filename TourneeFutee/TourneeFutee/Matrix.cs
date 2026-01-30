namespace TourneeFutee
{
    public class Matrix
    {
        // TODO : ajouter tous les attributs que vous jugerez pertinents 

        private float defaultValue;
        private List<List<float>> values;

        /* Crée une matrice de dimensions `nbRows` x `nbColums`.
         * Toutes les cases de cette matrice sont remplies avec `defaultValue`.
         * Lève une ArgumentOutOfRangeException si une des dimensions est négative
         */
        public Matrix(int nbRows = 0, int nbColumns = 0, float defaultValue = 0)
        {
            // TODO : implémenter
            if (nbRows < 0 || nbColumns < 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            this.defaultValue = defaultValue;
            values = new List<List<float>>();

            int i = 0;
            while (i < nbRows)
            {
                List<float> row = new List<float>();

                int j = 0;
                while (j < nbColumns)
                {
                    row.Add(defaultValue);
                    j++;
                }

                values.Add(row);
                i++;
            }
        }

        // Propriété : valeur par défaut utilisée pour remplir les nouvelles cases
        // Lecture seule
        public float DefaultValue
        {
            get { return defaultValue; } // TODO : implémenter
                                         // pas de set
        }

        // Propriété : nombre de lignes
        // Lecture seule
        public int NbRows
        {
            get { return values.Count; } // TODO : implémenter
                                         // pas de set
        }

        // Propriété : nombre de colonnes
        // Lecture seule
        public int NbColumns
        {
            get
            {
                if (values.Count == 0)
                {
                    return 0;
                }
                return values[0].Count;
            } // TODO : implémenter
              // pas de set
        }

        /* Insère une ligne à l'indice `i`. Décale les lignes suivantes vers le bas.
         * Toutes les cases de la nouvelle ligne contiennent DefaultValue.
         * Si `i` = NbRows, insère une ligne en fin de matrice
         * Lève une ArgumentOutOfRangeException si `i` est en dehors des indices valides
         */
        public void AddRow(int i)
        {
            // TODO : implémenter
            if (i < 0 || i > NbRows)
            {
                throw new ArgumentOutOfRangeException();
            }

            List<float> row = new List<float>();

            int j = 0;
            while (j < NbColumns)
            {
                row.Add(DefaultValue);
                j++;
            }

            values.Insert(i, row);
        }

        /* Insère une colonne à l'indice `j`. Décale les colonnes suivantes vers la droite.
         * Toutes les cases de la nouvelle ligne contiennent DefaultValue.
         * Si `j` = NbColums, insère une colonne en fin de matrice
         * Lève une ArgumentOutOfRangeException si `j` est en dehors des indices valides
         */
        public void AddColumn(int j)
        {
            // TODO : implémenter
            if (j < 0 || j > NbColumns)
            {
                throw new ArgumentOutOfRangeException();
            }

            int i = 0;
            while (i < NbRows)
            {
                values[i].Insert(j, DefaultValue);
                i++;
            }
        }

        // Supprime la ligne à l'indice `i`. Décale les lignes suivantes vers le haut.
        // Lève une ArgumentOutOfRangeException si `i` est en dehors des indices valides
        public void RemoveRow(int i)
        {
            // TODO : implémenter
            if (i < 0 || i >= NbRows)
            {
                throw new ArgumentOutOfRangeException();
            }

            values.RemoveAt(i);
        }

        // Supprime la colonne à l'indice `j`. Décale les colonnes suivantes vers la gauche.
        // Lève une ArgumentOutOfRangeException si `j` est en dehors des indices valides
        public void RemoveColumn(int j)
        {
            // TODO : implémenter
            if (j < 0 || j >= NbColumns)
            {
                throw new ArgumentOutOfRangeException();
            }

            int i = 0;
            while (i < NbRows)
            {
                values[i].RemoveAt(j);
                i++;
            }
        }

        // Renvoie la valeur à la ligne `i` et colonne `j`
        // Lève une ArgumentOutOfRangeException si `i` ou `j` est en dehors des indices valides
        public float GetValue(int i, int j)
        {
            // TODO : implémenter
            if (i < 0 || i >= NbRows || j < 0 || j >= NbColumns)
            {
                throw new ArgumentOutOfRangeException();
            }

            return values[i][j];
        }

        // Affecte la valeur à la ligne `i` et colonne `j` à `v`
        // Lève une ArgumentOutOfRangeException si `i` ou `j` est en dehors des indices valides
        public void SetValue(int i, int j, float v)
        {
            // TODO : implémenter
            if (i < 0 || i >= NbRows || j < 0 || j >= NbColumns)
            {
                throw new ArgumentOutOfRangeException();
            }

            values[i][j] = v;
        }

        // Affiche la matrice
        public void Print()
        {
            // TODO : implémenter
            int i = 0;
            while (i < NbRows)
            {
                int j = 0;
                while (j < NbColumns)
                {
                    Console.Write(values[i][j] + " ");
                    j++;
                }
                Console.WriteLine();
                i++;
            }
        }


        // TODO : ajouter toutes les méthodes que vous jugerez pertinentes 

    }


}
