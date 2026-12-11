using System;

namespace SAV_App
{
    // Correspond à la classe "Utilisateur" du diagramme de classes
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Login { get; set; }
        public string MotDePasse { get; set; }
        public string Role { get; set; } // "Agent" ou "Responsable"
    }

    // Correspond à la classe "Client"
    public class Client
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
    }

    // Correspond à la classe "Produit"
    public class Produit
    {
        public int Id { get; set; }
        public string Reference { get; set; }
        public string Designation { get; set; }
        public DateTime DateAchat { get; set; }
    }

    // Correspond à la classe "DemandeSAV"
    public class DemandeSAV
    {
        public int Id { get; set; }
        public DateTime DateCreation { get; set; }
        public string Description { get; set; }
        public string Statut { get; set; } // "En cours", "Planifiée", "Clôturée"
        public int ClientId { get; set; }
        public int ProduitId { get; set; }
        public int UtilisateurId { get; set; }

        // Champs pratiques pour l'affichage (jointures)
        public string ClientNom { get; set; }
        public string ProduitDesignation { get; set; }
    }

    // Correspond à la classe "Intervention"
    public class Intervention
    {
        public int Id { get; set; }
        public DateTime DateIntervention { get; set; }
        public string CompteRendu { get; set; }
        public int DemandeSAVId { get; set; }
    }
}
