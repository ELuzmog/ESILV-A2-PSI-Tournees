namespace TourneeFutee
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO : faire vos propres tests ici

            Console.WriteLine("=== TEST GRAPH ===");

            // Création d’un graphe non orienté
            Graph g = new Graph(false);

            // Ajout des sommets
            g.AddVertex("A");
            g.AddVertex("B");
            g.AddVertex("C");
            g.AddVertex("D");

            // Ajout des arcs (graphe complet)
            g.AddEdge("A", "B", 10);
            g.AddEdge("A", "C", 15);
            g.AddEdge("A", "D", 20);

            g.AddEdge("B", "C", 35);
            g.AddEdge("B", "D", 25);

            g.AddEdge("C", "D", 30);

            // Test voisins
            Console.WriteLine("\nVoisins de A :");
            var voisins = g.GetNeighbors("A");
            foreach (var v in voisins)
            {
                Console.WriteLine(v);
            }

            Console.WriteLine("\n=== TEST LITTLE (TSP) ===");

            // Création du solveur Little
            Little solver = new Little(g);

            // Calcul de la tournée optimale
            Tour t = solver.ComputeOptimalTour();

            Console.WriteLine("\nRésultat TSP :");
            t.Print();

            Console.WriteLine("\nNombre de segments : " + t.NbSegments);
            Console.WriteLine("Coût total : " + t.Cost);

            Console.WriteLine("\n=== TEST ERREUR ===");

            // Test erreur (arc inexistant)
            try
            {
                g.GetEdgeWeight("A", "E");
            }
            catch (Exception)
            {
                Console.WriteLine("Erreur détectée (sommet inexistant)");
            }

            Console.WriteLine("\n=== FIN DES TESTS ===");
        }
    }
}
