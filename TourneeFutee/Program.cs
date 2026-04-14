using System;
using System.Collections.Generic;

namespace TourneeFutee
{
    internal class Program
    {
        static void Main(string[] args)
        {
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


            // TEST LITTLE (TSP)

            Console.WriteLine("\n=== TEST LITTLE (TSP) ===");

            Little solver = new Little(g);
            Tour t = solver.ComputeOptimalTour();

            Console.WriteLine("\nRésultat TSP :");
            t.Print();

            Console.WriteLine("\nNombre de segments : " + t.NbSegments);
            Console.WriteLine("Coût total : " + t.Cost);


            // TEST PERSISTANCE (BDD)

            Console.WriteLine("\n=== TEST PERSISTANCE ===");

            try
            {
                // adapte si besoin (mot de passe / nom DB)
                ServicePersistance service = new ServicePersistance(
                    "127.0.0.1",
                    "tourneefutee_test",
                    "root",
                    "X*tm&4Gp@nQhs&8pP^7E"
                );

                // Sauvegarde du graphe
                uint graphId = service.SaveGraph(g);
                Console.WriteLine("Graph sauvegardé avec ID : " + graphId);

                // Rechargement du graphe
                Graph loadedGraph = service.LoadGraph(graphId);
                Console.WriteLine("Graph rechargé avec " + loadedGraph.Order + " sommets");

                // Sauvegarde de la tournée
                uint tourId = service.SaveTour(graphId, t);
                Console.WriteLine("Tour sauvegardée avec ID : " + tourId);

                // Rechargement de la tournée
                Tour loadedTour = service.LoadTour(tourId);

                Console.WriteLine("\nTour rechargée :");
                loadedTour.Print();

                Console.WriteLine("Coût rechargé : " + loadedTour.Cost);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur persistance : " + ex.Message);
            }


            // TEST ERREUR

            Console.WriteLine("\n=== TEST ERREUR ===");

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