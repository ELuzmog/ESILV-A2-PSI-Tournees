namespace TourneeFutee
{
    // Modélise une tournée dans le cadre du problème du voyageur de commerce
    public class Tour
    {
        // TODO : ajouter tous les attributs que vous jugerez pertinents 
        private List<(string source, string destination)> segments = new List<(string source, string destination)>(); // liste des arcs de la tournée (chaque élément = un trajet source -> destination)
        private float cost = 0; // coût total de la tournée (somme des poids des arcs)

        // propriétés

        // Coût total de la tournée
        public float Cost
        {
            // TODO : implémenter
            get { return cost; } // retourne le coût total calculé au fur et à mesure
        }

        // Nombre de trajets dans la tournée
        public int NbSegments
        {
            // TODO : implémenter
            get { return segments.Count; } // retourne le nombre d’arcs dans la tournée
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
        public void AddSegment((string source, string destination) segment, float weight)
        {
            segments.Add(segment); // ajoute un nouveau trajet à la tournée
            cost += weight; // met à jour le coût total en ajoutant le poids de ce trajet
        }

        public List<(string source, string destination)> GetSegments()
        {
            return segments; // retourne la liste complète des trajets
        }
    }
}
