using System;
using Microsoft.Data.Sqlite;
using System.IO;

namespace SAV_App
{
    // Classe utilitaire pour créer et ouvrir la base SQLite (correspond à la classe "Base SQLite" du diagramme de séquence)
    public static class DatabaseHelper
    {
        private static readonly string CheminBase = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sav.db");
        public static string ChaineConnexion => $"Data Source={CheminBase}";

        // Appelée une fois au démarrage de l'application (voir Program.cs)
        public static void Initialiser()
        {
            bool creerBase = !File.Exists(CheminBase);

            using (var connexion = new SqliteConnection(ChaineConnexion))
            {
                connexion.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Utilisateur (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nom TEXT NOT NULL,
                        Login TEXT NOT NULL UNIQUE,
                        MotDePasse TEXT NOT NULL,
                        Role TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Client (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nom TEXT NOT NULL,
                        Telephone TEXT,
                        Email TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Produit (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Reference TEXT NOT NULL,
                        Designation TEXT NOT NULL,
                        DateAchat TEXT
                    );

                    CREATE TABLE IF NOT EXISTS DemandeSAV (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        DateCreation TEXT NOT NULL,
                        Description TEXT NOT NULL,
                        Statut TEXT NOT NULL,
                        ClientId INTEGER NOT NULL,
                        ProduitId INTEGER NOT NULL,
                        UtilisateurId INTEGER NOT NULL,
                        FOREIGN KEY (ClientId) REFERENCES Client(Id),
                        FOREIGN KEY (ProduitId) REFERENCES Produit(Id),
                        FOREIGN KEY (UtilisateurId) REFERENCES Utilisateur(Id)
                    );

                    CREATE TABLE IF NOT EXISTS Intervention (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        DateIntervention TEXT NOT NULL,
                        CompteRendu TEXT,
                        DemandeSAVId INTEGER NOT NULL,
                        FOREIGN KEY (DemandeSAVId) REFERENCES DemandeSAV(Id)
                    );
                ";

                using (var commande = new SqliteCommand(sql, connexion))
                {
                    commande.ExecuteNonQuery();
                }

                if (creerBase)
                {
                    InsererDonneesDeDepart(connexion);
                }
            }
        }

        // Jeu de données minimal pour pouvoir tester l'application dès le premier lancement
        private static void InsererDonneesDeDepart(SqliteConnection connexion)
        {
            string sql = @"
                INSERT INTO Utilisateur (Nom, Login, MotDePasse, Role) VALUES
                    ('Darlene Foko', 'agent', '1234', 'Agent'),
                    ('Responsable SAV', 'responsable', '1234', 'Responsable');

                INSERT INTO Client (Nom, Telephone, Email) VALUES
                    ('Jean Dupont', '0601020304', 'jean.dupont@mail.com');

                INSERT INTO Produit (Reference, Designation, DateAchat) VALUES
                    ('REF-001', 'Ordinateur portable', '2026-01-15');
            ";

            using (var commande = new SqliteCommand(sql, connexion))
            {
                commande.ExecuteNonQuery();
            }
        }
    }
}
