namespace TourneeFutee
{
    public class Matrix
    {
        // TODO : ajouter tous les attributs que vous jugerez pertinents 
        private List<List<float>> values; // structure principale : liste de listes = matrice dynamique
        private float defaultValue; // valeur utilisée pour initialiser les nouvelles cases
        private int nbRows; // nombre de lignes de la matrice
        private int nbColumns; // nombre de colonnes de la matrice

        /* Crée une matrice de dimensions `nbRows` x `nbColums`.
         * Toutes les cases de cette matrice sont remplies avec `defaultValue`.
         * Lève une ArgumentOutOfRangeException si une des dimensions est négative
         */
        public Matrix(int nbRows = 0, int nbColumns = 0, float defaultValue = 0)
        {
            // TODO : implémenter
            if (nbRows < 0 || nbColumns < 0) // vérifie que les dimensions sont valides
            {
                throw new ArgumentOutOfRangeException(); // erreur si dimension négative
            }

            this.nbRows = nbRows; // initialise le nombre de lignes
            this.nbColumns = nbColumns; // initialise le nombre de colonnes
            this.defaultValue = defaultValue; // stocke la valeur par défaut

            values = new List<List<float>>(); // création de la matrice vide

            int i = 0;
            while (i < nbRows) // pour chaque ligne
            {
                List<float> row = new List<float>(); // création d’une nouvelle ligne

                int j = 0;
                while (j < nbColumns) // pour chaque colonne
                {
                    row.Add(defaultValue); // remplissage avec la valeur par défaut
                    j++;
                }

                values.Add(row); // ajout de la ligne à la matrice
                i++;
            }
        }

        // Propriété : valeur par défaut utilisée pour remplir les nouvelles cases
        // Lecture seule
        public float DefaultValue
        {
            // TODO : implémenter
            get { return defaultValue; } // retourne la valeur par défaut
                                         // pas de set
        }

        // Propriété : nombre de lignes
        // Lecture seule
        public int NbRows
        {
            // TODO : implémenter
            get { return nbRows; } // retourne le nombre de lignes
                                   // pas de set
        }

        // Propriété : nombre de colonnes
        // Lecture seule
        public int NbColumns
        {
            // TODO : implémenter
            get { return nbColumns; } // retourne le nombre de colonnes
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
            if (i < 0 || i > nbRows) // vérifie que l’indice est valide
            {
                throw new ArgumentOutOfRangeException();
            }

            List<float> newRow = new List<float>(); // création d’une nouvelle ligne

            int j = 0;
            while (j < nbColumns) // remplissage de la ligne
            {
                newRow.Add(defaultValue); // chaque case prend la valeur par défaut
                j++;
            }

            values.Insert(i, newRow); // insertion de la ligne à l’indice i
            nbRows++; // mise à jour du nombre de lignes
        }

        /* Insère une colonne à l'indice `j`. Décale les colonnes suivantes vers la droite.
         * Toutes les cases de la nouvelle COLONNE contiennent DefaultValue.
         * Si `j` = NbColums, insère une colonne en fin de matrice
         * Lève une ArgumentOutOfRangeException si `j` est en dehors des indices valides
         */
        public void AddColumn(int j)
        {
            // TODO : implémenter
            if (j < 0 || j > nbColumns) // vérifie validité indice
            {
                throw new ArgumentOutOfRangeException();
            }

            int i = 0;
            while (i < nbRows) // pour chaque ligne
            {
                values[i].Insert(j, defaultValue); // insertion d’une case dans chaque ligne
                i++;
            }

            nbColumns++; // mise à jour du nombre de colonnes
        }

        // Supprime la ligne à l'indice `i`. Décale les lignes suivantes vers le haut.
        // Lève une ArgumentOutOfRangeException si `i` est en dehors des indices valides
        public void RemoveRow(int i)
        {
            // TODO : implémenter
            if (i < 0 || i >= nbRows) // vérifie validité indice
            {
                throw new ArgumentOutOfRangeException();
            }

            values.RemoveAt(i); // suppression de la ligne
            nbRows--; // mise à jour
        }

        // Supprime la colonne à l'indice `j`. Décale les colonnes suivantes vers la gauche.
        // Lève une ArgumentOutOfRangeException si `j` est en dehors des indices valides
        public void RemoveColumn(int j)
        {
            // TODO : implémenter
            if (j < 0 || j >= nbColumns) // vérifie validité indice
            {
                throw new ArgumentOutOfRangeException();
            }

            int i = 0;
            while (i < nbRows) // pour chaque ligne
            {
                values[i].RemoveAt(j); // suppression de la colonne
                i++;
            }

            nbColumns--; // mise à jour
        }

        // Renvoie la valeur à la ligne `i` et colonne `j`
        // Lève une ArgumentOutOfRangeException si `i` ou `j` est en dehors des indices valides
        public float GetValue(int i, int j)
        {
            // TODO : implémenter
            if (i < 0 || i >= nbRows || j < 0 || j >= nbColumns) // vérifie bornes
            {
                throw new ArgumentOutOfRangeException();
            }

            return values[i][j]; // accès direct (O(1))
        }

        // Affecte la valeur à la ligne `i` et colonne `j` à `v`
        // Lève une ArgumentOutOfRangeException si `i` ou `j` est en dehors des indices valides
        public void SetValue(int i, int j, float v)
        {
            // TODO : implémenter
            if (i < 0 || i >= nbRows || j < 0 || j >= nbColumns) // vérifie bornes
            {
                throw new ArgumentOutOfRangeException();
            }

            values[i][j] = v; // modification directe
        }

        // Affiche la matrice
        public void Print()
        {
            // TODO : implémenter
            int i = 0;
            while (i < nbRows) // parcours des lignes
            {
                int j = 0;
                while (j < nbColumns) // parcours des colonnes
                {
                    Console.Write(values[i][j] + " "); // affichage valeur
                    j++;
                }
                Console.WriteLine(); // retour ligne
                i++;
            }
        }


        // TODO : ajouter toutes les méthodes que vous jugerez pertinentes 

    }


}
