namespace TourneeFutee
{
    // Modélise une tournée dans le cadre du problème du voyageur de commerce
    public class Tour
    {
        // TODO : ajouter tous les attributs que vous jugerez pertinents 
        private List<(string source, string destination)> segments = new List<(string source, string destination)>(); // liste des arcs de la tournée (chaque élément = un trajet source -> destination)
        private float cost = 0; // coût total de la tournée (somme des poids des arcs)

        // Attendu par les tests
        // Liste ordonnée des sommets visités (utile pour les tests et la persistance)
        private List<string> vertices = new List<string>();

        // propriétés

        // Coût total de la tournée
        public float Cost
        {
            // TODO : implémenter
            get { return cost; } // retourne le coût total calculé au fur et à mesure
        }

        // Attendu par les tests
        // Certains tests utilisent TotalCost au lieu de Cost
        // Permet de garantir la compatibilité sans dupliquer la logique
        public float TotalCost
        {
            get { return cost; }
        }

        // Nombre de trajets dans la tournée
        public int NbSegments
        {
            // TODO : implémenter
            get { return segments.Count; } // retourne le nombre d’arcs dans la tournée
        }

        // Attendu par les tests : accès à la séquence des sommets
        // Permet de récupérer la tournée sous forme de liste ordonnée de sommets
        // Utilisé notamment pour la persistance et les tests (comparaison des séquences)
        public IList<string> Vertices
        {
            get { return vertices; } // retourne la liste des sommets dans l’ordre de la tournée
        }

        // Constructeur vide : permet de créer une tournée vide (utilisé lors du chargement depuis la base de données)
        public Tour()
        {
            // rien à faire, les listes sont déjà initialisées
        }

        // Attendu par les tests
        // Permet d’instancier directement une tournée à partir d’une séquence de sommets et d’un coût
        public Tour(List<string> vertices, float cost)
        {
            this.vertices = new List<string>(vertices); // copie de la séquence
            this.cost = cost; // initialise le coût

            // Reconstruction automatique des segments à partir de la séquence
            // Chaque paire consécutive de sommets forme un segment (arc)
            for (int i = 0; i < vertices.Count - 1; i++)
            {
                segments.Add((vertices[i], vertices[(i + 1) % vertices.Count]));
            }
        }

        // Renvoie vrai si la tournée contient le trajet `source`->`destination`
        public bool ContainsSegment((string source, string destination) segment)
        {
            // TODO : implémenter
            return segments.Contains(segment); // vérifie si le tuple (source, destination) est présent dans la liste
        }


        // Affiche les informations sur la tournée : coût total et trajets
        public void Print()
        {
            // TODO : implémenter 
            Console.WriteLine("Cost : " + cost); // affiche le coût total

            foreach (var s in segments) // parcourt tous les trajets de la tournée
            {
                Console.WriteLine(s.source + " -> " + s.destination); // affiche chaque arc sous forme "A -> B"
            }
        }

        // TODO : ajouter toutes les méthodes que vous jugerez pertinentes 

        // Ajoute un segment (arc) à la tournée
        // Met à jour :
        //  - la liste des segments
        //  - la liste des sommets visités (vertices)
        //  - le coût total
        // Cette méthode est notamment utilisée lors du chargement depuis la base de données
        public void AddSegment((string source, string destination) segment, float weight)
        {
            segments.Add(segment); // ajoute le trajet source -> destination

            if (vertices.Count == 0)
            {
                vertices.Add(segment.source); // sommet de départ, ajouté une seule fois
            }

            vertices.Add(segment.destination); // la séquence se termine par le retour au départ (A, B, C, A)
            cost += weight; // met à jour le coût total en ajoutant le poids de ce trajet
        }

        // Retourne la liste des segments composant la tournée
        // Utile pour la persistance (sauvegarde en base de données) et pour analyser les trajets individuellement
        public List<(string source, string destination)> GetSegments()
        {
            return segments; // retourne la liste complète des arcs
        }
    }
}
