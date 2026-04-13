using System;
using MySql.Data.MySqlClient;

namespace TourneeFutee
{
    /// <summary>
    /// Service de persistance permettant de sauvegarder et charger
    /// des graphes et des tournées dans une base de données MySQL.
    /// </summary>
    public class ServicePersistance
    {
        // ─────────────────────────────────────────────────────────────────────
        // Attributs privés
        // ─────────────────────────────────────────────────────────────────────

        private readonly string _connectionString;

        // TODO : si vous avez besoin de maintenir une connexion ouverte,
        //        ajoutez un attribut MySqlConnection ici.

        // ─────────────────────────────────────────────────────────────────────
        // Constructeur
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Instancie un service de persistance et se connecte automatiquement
        /// à la base de données <paramref name="dbname"/> sur le serveur
        /// à l'adresse IP <paramref name="serverIp"/>.
        /// Les identifiants sont définis par <paramref name="user"/> (utilisateur)
        /// et <paramref name="pwd"/> (mot de passe).
        /// </summary>
        /// <param name="serverIp">Adresse IP du serveur MySQL.</param>
        /// <param name="dbname">Nom de la base de données.</param>
        /// <param name="user">Nom d'utilisateur.</param>
        /// <param name="pwd">Mot de passe.</param>
        /// <exception cref="Exception">Levée si la connexion échoue.</exception>
        public ServicePersistance(string serverIp, string dbname, string user, string pwd)
        {
            // TODO : initialiser et ouvrir la connexion à la base de données
            // Exemple :
            _connectionString = $"server={serverIp};database={dbname};uid={user};pwd={pwd};";

            // TODO : tester la connexion dès la construction
            //        (ouvrir puis fermer une connexion pour valider les paramètres)
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open(); // si ça échoue -> exception
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // Méthodes publiques
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sauvegarde le graphe <paramref name="g"/> en base de données
        /// (sommets et arcs inclus) et renvoie son identifiant.
        /// </summary>
        /// <param name="g">Le graphe à sauvegarder.</param>
        /// <returns>Identifiant du graphe en base de données (AUTO_INCREMENT).</returns>
        public uint SaveGraph(Graph g)
        {
            // TODO : implémenter la sauvegarde du graphe
            //
            // Ordre recommandé :
            //   1. INSERT dans la table Graphe -> récupérer l'id avec LAST_INSERT_ID()
            //   2. Pour chaque sommet de g : INSERT dans Sommet (valeur + graphe_id)
            //      -> conserver la correspondance sommet C# <-> id BdD
            //   3. Pour chaque arc de la matrice d'adjacence (poids != +inf) :
            //      INSERT dans Arc (sommet_source_id, sommet_dest_id, poids, graphe_id)
            //
            // Exemple pour récupérer l'id généré :
            //   uint id = Convert.ToUInt32(cmd.ExecuteScalar());

            using (MySqlConnection conn = OpenConnection())
            {
                // 1. Graphe
                string sql = "INSERT INTO Graphe(est_oriente, nb_sommets) VALUES (@o, @n); SELECT LAST_INSERT_ID();";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@o", g.Directed);
                cmd.Parameters.AddWithValue("@n", g.Order);

                uint graphId = Convert.ToUInt32(cmd.ExecuteScalar());

                // correspondance nom -> id
                Dictionary<string, uint> map = new Dictionary<string, uint>();

                // 2. Sommets
                List<string> names = g.GetVertexNames();

                for (int i = 0; i < names.Count; i++)
                {
                    string sqlSommet = "INSERT INTO Sommet(nom, valeur, graphe_id, indice) VALUES (@n, @v, @g, @i); SELECT LAST_INSERT_ID();";
                    MySqlCommand cmdSommet = new MySqlCommand(sqlSommet, conn);

                    cmdSommet.Parameters.AddWithValue("@n", names[i]);
                    cmdSommet.Parameters.AddWithValue("@v", g.GetVertexValue(names[i]));
                    cmdSommet.Parameters.AddWithValue("@g", graphId);
                    cmdSommet.Parameters.AddWithValue("@i", i);

                    uint idSommet = Convert.ToUInt32(cmdSommet.ExecuteScalar());
                    map.Add(names[i], idSommet);
                }

                // 3. Arcs
                for (int i = 0; i < names.Count; i++)
                {
                    for (int j = 0; j < names.Count; j++)
                    {
                        // éviter doublons si non orienté
                        if (!g.Directed && j <= i)
                        {
                            continue;
                        }

                        try
                        {
                            float w = g.GetEdgeWeight(names[i], names[j]);

                            string sqlArc = "INSERT INTO Arc(graphe_id, sommet_source, sommet_dest, poids) VALUES (@g, @s, @d, @p)";
                            MySqlCommand cmdArc = new MySqlCommand(sqlArc, conn);

                            cmdArc.Parameters.AddWithValue("@g", graphId);
                            cmdArc.Parameters.AddWithValue("@s", map[names[i]]);
                            cmdArc.Parameters.AddWithValue("@d", map[names[j]]);
                            cmdArc.Parameters.AddWithValue("@p", w);

                            cmdArc.ExecuteNonQuery();
                        }
                        catch
                        {
                            // pas d'arc
                        }
                    }
                }

                return graphId;
            }
        }

        /// <summary>
        /// Charge depuis la base de données le graphe identifié par <paramref name="id"/>
        /// et renvoie une instance de la classe <see cref="Graph"/>.
        /// </summary>
        /// <param name="id">Identifiant du graphe à charger.</param>
        /// <returns>Instance de <see cref="Graph"/> reconstituée.</returns>
        public Graph LoadGraph(uint id)
        {
            // TODO : implémenter le chargement du graphe
            //
            // Ordre recommandé :
            //   1. SELECT dans Graphe WHERE id = @id -> récupérer IsOriented, etc.
            //   2. SELECT dans Sommet WHERE graphe_id = @id -> reconstruire les sommets
            //      (respecter l'ordre d'insertion pour que les indices de la matrice
            //       correspondent à ceux sauvegardés)
            //   3. SELECT dans Arc WHERE graphe_id = @id -> reconstruire la matrice
            //      d'adjacence en utilisant les correspondances sommet_id <-> indice

            using (MySqlConnection conn = OpenConnection())
            {
                // 1. Graphe
                string sql = "SELECT est_oriente FROM Graphe WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                object res = cmd.ExecuteScalar();
                if (res == null)
                {
                    throw new Exception("Graphe introuvable");
                }

                bool oriented = Convert.ToBoolean(res);
                Graph g = new Graph(oriented);

                Dictionary<uint, string> map = new Dictionary<uint, string>();

                // 2. Sommets
                string sqlSommet = "SELECT id, nom, valeur FROM Sommet WHERE graphe_id = @id ORDER BY indice";
                MySqlCommand cmdSommet = new MySqlCommand(sqlSommet, conn);
                cmdSommet.Parameters.AddWithValue("@id", id);

                using (MySqlDataReader reader = cmdSommet.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        uint sid = Convert.ToUInt32(reader["id"]);
                        string name = reader["nom"].ToString();

                        float val = 0;
                        if (reader["valeur"] != DBNull.Value)
                        {
                            val = Convert.ToSingle(reader["valeur"]);
                        }

                        g.AddVertex(name, val);
                        map.Add(sid, name);
                    }
                }

                // 3. Arcs
                string sqlArc = "SELECT sommet_source, sommet_dest, poids FROM Arc WHERE graphe_id = @id";
                MySqlCommand cmdArc = new MySqlCommand(sqlArc, conn);
                cmdArc.Parameters.AddWithValue("@id", id);

                using (MySqlDataReader reader = cmdArc.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        uint s = Convert.ToUInt32(reader["sommet_source"]);
                        uint d = Convert.ToUInt32(reader["sommet_dest"]);
                        float w = Convert.ToSingle(reader["poids"]);

                        g.AddEdge(map[s], map[d], w);
                    }
                }

                return g;
            }
        }

        /// <summary>
        /// Sauvegarde la tournée <paramref name="t"/> (effectuée dans le graphe
        /// identifié par <paramref name="graphId"/>) en base de données
        /// et renvoie son identifiant.
        /// </summary>
        /// <param name="graphId">Identifiant BdD du graphe dans lequel la tournée a été calculée.</param>
        /// <param name="t">La tournée à sauvegarder.</param>
        /// <returns>Identifiant de la tournée en base de données (AUTO_INCREMENT).</returns>
        public uint SaveTour(uint graphId, Tour t)
        {
            // TODO : implémenter la sauvegarde de la tournée
            //
            // Ordre recommandé :
            //   1. INSERT dans Tournee (cout_total, graphe_id) -> récupérer l'id
            //   2. Pour chaque sommet de la séquence (avec son numéro d'ordre) :
            //      INSERT dans EtapeTournee (tournee_id, numero_ordre, sommet_id)
            //
            // Attention : conserver l'ordre des étapes est essentiel pour
            //             pouvoir reconstruire la tournée fidèlement au chargement.

            using (MySqlConnection conn = OpenConnection())
            {
                // 1. Tournee
                string sql = "INSERT INTO Tournee(cout_total, graphe_id) VALUES (@c, @g); SELECT LAST_INSERT_ID();";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@c", t.Cost);
                cmd.Parameters.AddWithValue("@g", graphId);

                uint tourId = Convert.ToUInt32(cmd.ExecuteScalar());

                // map sommet
                Dictionary<string, uint> map = new Dictionary<string, uint>();

                string sqlSommet = "SELECT id, nom FROM Sommet WHERE graphe_id = @g";
                MySqlCommand cmdSommet = new MySqlCommand(sqlSommet, conn);
                cmdSommet.Parameters.AddWithValue("@g", graphId);

                using (MySqlDataReader reader = cmdSommet.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        map.Add(reader["nom"].ToString(), Convert.ToUInt32(reader["id"]));
                    }
                }

                // 2. Etapes
                List<(string source, string destination)> segments = t.GetSegments();

                for (int i = 0; i < segments.Count; i++)
                {
                    string name = segments[i].source;

                    string sqlEtape = "INSERT INTO EtapeTournee(tournee_id, numero_ordre, sommet_id) VALUES (@t, @o, @s)";
                    MySqlCommand cmdEtape = new MySqlCommand(sqlEtape, conn);

                    cmdEtape.Parameters.AddWithValue("@t", tourId);
                    cmdEtape.Parameters.AddWithValue("@o", i);
                    cmdEtape.Parameters.AddWithValue("@s", map[name]);

                    cmdEtape.ExecuteNonQuery();
                }

                return tourId;
            }
        }

        /// <summary>
        /// Charge depuis la base de données la tournée identifiée par <paramref name="id"/>
        /// et renvoie une instance de la classe <see cref="Tour"/>.
        /// </summary>
        /// <param name="id">Identifiant de la tournée à charger.</param>
        /// <returns>Instance de <see cref="Tour"/> reconstituée.</returns>
        public Tour LoadTour(uint id)
        {
            // TODO : implémenter le chargement de la tournée
            //
            // Ordre recommandé :
            //   1. SELECT dans Tournee WHERE id = @id -> récupérer cout_total et graphe_id
            //   2. SELECT dans EtapeTournee JOIN Sommet WHERE tournee_id = @id
            //      ORDER BY numero_ordre -> reconstruire la séquence ordonnée de sommets
            //   3. Construire et retourner l'instance Tour

            using (MySqlConnection conn = OpenConnection())
            {
                Tour t = new Tour();

                // 1. graphe_id
                string sql = "SELECT graphe_id FROM Tournee WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                uint graphId = Convert.ToUInt32(cmd.ExecuteScalar());

                // 2. ordre
                List<uint> ordre = new List<uint>();

                string sqlEtape = "SELECT sommet_id FROM EtapeTournee WHERE tournee_id = @id ORDER BY numero_ordre";
                MySqlCommand cmdEtape = new MySqlCommand(sqlEtape, conn);
                cmdEtape.Parameters.AddWithValue("@id", id);

                using (MySqlDataReader reader = cmdEtape.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ordre.Add(Convert.ToUInt32(reader["sommet_id"]));
                    }
                }

                // 3. noms
                Dictionary<uint, string> map = new Dictionary<uint, string>();

                string sqlSommet = "SELECT id, nom FROM Sommet WHERE graphe_id = @g";
                MySqlCommand cmdSommet = new MySqlCommand(sqlSommet, conn);
                cmdSommet.Parameters.AddWithValue("@g", graphId);

                using (MySqlDataReader reader = cmdSommet.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        map.Add(Convert.ToUInt32(reader["id"]), reader["nom"].ToString());
                    }
                }

                // reconstruction
                for (int i = 0; i < ordre.Count - 1; i++)
                {
                    string a = map[ordre[i]];
                    string b = map[ordre[i + 1]];

                    t.AddSegment((a, b), 0);
                }

                return t;
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // Méthodes utilitaires privées (à compléter selon vos besoins)
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Crée et retourne une nouvelle connexion MySQL ouverte.
        /// Encadrez toujours l'appel dans un bloc using pour garantir la fermeture.
        /// </summary>
        private MySqlConnection OpenConnection()
        {
            var conn = new MySqlConnection(_connectionString);
            conn.Open();
            return conn;
        }
    }
}
