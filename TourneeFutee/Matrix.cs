namespace TourneeFutee
{
    public class Matrix
    {
        // TODO : ajouter tous les attributs que vous jugerez pertinents 
        private List<List<float>> values;
        private float defaultValue;
        private int nbRows;
        private int nbColumns;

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

            this.nbRows = nbRows;
            this.nbColumns = nbColumns;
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
            get { return nbRows; } // TODO : implémenter
                                   // pas de set
        }

        // Propriété : nombre de colonnes
        // Lecture seule
        public int NbColumns
        {
            get { return nbColumns; } // TODO : implémenter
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
            if (i < 0 || i > nbRows)
            {
                throw new ArgumentOutOfRangeException();
            }

            List<float> newRow = new List<float>();

            int j = 0;
            while (j < nbColumns)
            {
                newRow.Add(defaultValue);
                j++;
            }

            values.Insert(i, newRow);
            nbRows++;
        }

        /* Insère une colonne à l'indice `j`. Décale les colonnes suivantes vers la droite.
         * Toutes les cases de la nouvelle ligne contiennent DefaultValue.
         * Si `j` = NbColums, insère une colonne en fin de matrice
         * Lève une ArgumentOutOfRangeException si `j` est en dehors des indices valides
         */
        public void AddColumn(int j)
        {
            // TODO : implémenter
            if (j < 0 || j > nbColumns)
            {
                throw new ArgumentOutOfRangeException();
            }

            int i = 0;
            while (i < nbRows)
            {
                values[i].Insert(j, defaultValue);
                i++;
            }

            nbColumns++;
        }

        // Supprime la ligne à l'indice `i`. Décale les lignes suivantes vers le haut.
        // Lève une ArgumentOutOfRangeException si `i` est en dehors des indices valides
        public void RemoveRow(int i)
        {
            // TODO : implémenter
            if (i < 0 || i >= nbRows)
            {
                throw new ArgumentOutOfRangeException();
            }

            values.RemoveAt(i);
            nbRows--;
        }

        // Supprime la colonne à l'indice `j`. Décale les colonnes suivantes vers la gauche.
        // Lève une ArgumentOutOfRangeException si `j` est en dehors des indices valides
        public void RemoveColumn(int j)
        {
            // TODO : implémenter
            if (j < 0 || j >= nbColumns)
            {
                throw new ArgumentOutOfRangeException();
            }

            int i = 0;
            while (i < nbRows)
            {
                values[i].RemoveAt(j);
                i++;
            }

            nbColumns--;
        }

        // Renvoie la valeur à la ligne `i` et colonne `j`
        // Lève une ArgumentOutOfRangeException si `i` ou `j` est en dehors des indices valides
        public float GetValue(int i, int j)
        {
            // TODO : implémenter
            if (i < 0 || i >= nbRows || j < 0 || j >= nbColumns)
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
            if (i < 0 || i >= nbRows || j < 0 || j >= nbColumns)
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
            while (i < nbRows)
            {
                int j = 0;
                while (j < nbColumns)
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
