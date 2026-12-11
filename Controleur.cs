using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace SAV_App
{
    // Fait le lien entre les formulaires (Interface) et la base SQLite,
    // reprend les méthodes des diagrammes de séquence détaillée : authentifier(), creerDemande(), cloturer()...
    public static class Controleur
    {
        // ---------- Authentification ----------
        // Reprend le diagramme de séquence "S'authentifier" (SELECT + verifierMotDePasse)
        public static Utilisateur Authentifier(string login, string motDePasse)
        {
            using (var connexion = new SqliteConnection(DatabaseHelper.ChaineConnexion))
            {
                connexion.Open();
                string sql = "SELECT * FROM Utilisateur WHERE Login = @login";
                using (var commande = new SqliteCommand(sql, connexion))
                {
                    commande.Parameters.AddWithValue("@login", login);
                    using (var lecteur = commande.ExecuteReader())
                    {
                        if (lecteur.Read())
                        {
                            string motDePasseStocke = lecteur["MotDePasse"].ToString();

                            // verifierMotDePasse()
                            if (motDePasseStocke == motDePasse)
                            {
                                return new Utilisateur
                                {
                                    Id = Convert.ToInt32(lecteur["Id"]),
                                    Nom = lecteur["Nom"].ToString(),
                                    Login = lecteur["Login"].ToString(),
                                    Role = lecteur["Role"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            return null; // identifiants invalides
        }

        // ---------- Clients et produits (pour remplir les listes déroulantes) ----------
        public static List<Client> ObtenirClients()
        {
            var liste = new List<Client>();
            using (var connexion = new SqliteConnection(DatabaseHelper.ChaineConnexion))
            {
                connexion.Open();
                using (var commande = new SqliteCommand("SELECT * FROM Client", connexion))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        liste.Add(new Client
                        {
                            Id = Convert.ToInt32(lecteur["Id"]),
                            Nom = lecteur["Nom"].ToString(),
                            Telephone = lecteur["Telephone"].ToString(),
                            Email = lecteur["Email"].ToString()
                        });
                    }
                }
            }
            return liste;
        }

        public static List<Produit> ObtenirProduits()
        {
            var liste = new List<Produit>();
            using (var connexion = new SqliteConnection(DatabaseHelper.ChaineConnexion))
            {
                connexion.Open();
                using (var commande = new SqliteCommand("SELECT * FROM Produit", connexion))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        liste.Add(new Produit
                        {
                            Id = Convert.ToInt32(lecteur["Id"]),
                            Reference = lecteur["Reference"].ToString(),
                            Designation = lecteur["Designation"].ToString()
                        });
                    }
                }
            }
            return liste;
        }

        // ---------- Demandes SAV ----------
        // Reprend le diagramme de séquence "Enregistrer une demande SAV" (validerDonnees + INSERT)
        public static bool CreerDemande(string description, int clientId, int produitId, int utilisateurId, out string erreur)
        {
            erreur = null;

            // validerDonnees()
            if (string.IsNullOrWhiteSpace(description))
            {
                erreur = "Merci de décrire le problème rencontré.";
                return false;
            }

            using (var connexion = new SqliteConnection(DatabaseHelper.ChaineConnexion))
            {
                connexion.Open();
                string sql = @"INSERT INTO DemandeSAV (DateCreation, Description, Statut, ClientId, ProduitId, UtilisateurId)
                                VALUES (@date, @description, @statut, @clientId, @produitId, @utilisateurId)";
                using (var commande = new SqliteCommand(sql, connexion))
                {
                    commande.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));
                    commande.Parameters.AddWithValue("@description", description);
                    commande.Parameters.AddWithValue("@statut", "En cours");
                    commande.Parameters.AddWithValue("@clientId", clientId);
                    commande.Parameters.AddWithValue("@produitId", produitId);
                    commande.Parameters.AddWithValue("@utilisateurId", utilisateurId);
                    commande.ExecuteNonQuery();
                }
            }
            return true;
        }

        public static List<DemandeSAV> ObtenirDemandes()
        {
            var liste = new List<DemandeSAV>();
            using (var connexion = new SqliteConnection(DatabaseHelper.ChaineConnexion))
            {
                connexion.Open();
                string sql = @"
                    SELECT d.*, c.Nom AS ClientNom, p.Designation AS ProduitDesignation
                    FROM DemandeSAV d
                    JOIN Client c ON d.ClientId = c.Id
                    JOIN Produit p ON d.ProduitId = p.Id
                    ORDER BY d.Id DESC";
                using (var commande = new SqliteCommand(sql, connexion))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        liste.Add(new DemandeSAV
                        {
                            Id = Convert.ToInt32(lecteur["Id"]),
                            DateCreation = Convert.ToDateTime(lecteur["DateCreation"]),
                            Description = lecteur["Description"].ToString(),
                            Statut = lecteur["Statut"].ToString(),
                            ClientNom = lecteur["ClientNom"].ToString(),
                            ProduitDesignation = lecteur["ProduitDesignation"].ToString()
                        });
                    }
                }
            }
            return liste;
        }

        // Reprend le diagramme de séquence "Planifier une intervention"
        public static void PlanifierIntervention(int demandeId, DateTime dateIntervention, string compteRendu)
        {
            using (var connexion = new SqliteConnection(DatabaseHelper.ChaineConnexion))
            {
                connexion.Open();

                using (var commande = new SqliteCommand(
                    "INSERT INTO Intervention (DateIntervention, CompteRendu, DemandeSAVId) VALUES (@date, @compteRendu, @demandeId)",
                    connexion))
                {
                    commande.Parameters.AddWithValue("@date", dateIntervention.ToString("yyyy-MM-dd"));
                    commande.Parameters.AddWithValue("@compteRendu", compteRendu ?? "");
                    commande.Parameters.AddWithValue("@demandeId", demandeId);
                    commande.ExecuteNonQuery();
                }

                using (var commande = new SqliteCommand(
                    "UPDATE DemandeSAV SET Statut = 'Planifiée' WHERE Id = @demandeId", connexion))
                {
                    commande.Parameters.AddWithValue("@demandeId", demandeId);
                    commande.ExecuteNonQuery();
                }
            }
        }

        // Reprend le diagramme de séquence "Clôturer une demande"
        public static void ClotureDemande(int demandeId)
        {
            using (var connexion = new SqliteConnection(DatabaseHelper.ChaineConnexion))
            {
                connexion.Open();
                using (var commande = new SqliteCommand(
                    "UPDATE DemandeSAV SET Statut = 'Clôturée' WHERE Id = @demandeId", connexion))
                {
                    commande.Parameters.AddWithValue("@demandeId", demandeId);
                    commande.ExecuteNonQuery();
                }
            }
        }
    }
}
