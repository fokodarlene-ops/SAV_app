using System;
using System.Drawing;
using System.Windows.Forms;

namespace SAV_App
{
    // Correspond au cas d'utilisation "Enregistrer une demande SAV"
    public class FormNouvelleDemande : Form
    {
        private readonly Utilisateur utilisateurConnecte;
        private ComboBox listeClients;
        private ComboBox listeProduits;
        private TextBox texteDescription;
        private Label labelErreur;

        public FormNouvelleDemande(Utilisateur utilisateur)
        {
            utilisateurConnecte = utilisateur;
            ConstruireInterface();
            ChargerListes();
        }

        private void ConstruireInterface()
        {
            this.Text = "Nouvelle demande SAV";
            this.Size = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var labelClient = new Label { Text = "Client :", Location = new Point(20, 20), AutoSize = true };
            listeClients = new ComboBox { Location = new Point(140, 17), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

            var labelProduit = new Label { Text = "Produit :", Location = new Point(20, 55), AutoSize = true };
            listeProduits = new ComboBox { Location = new Point(140, 52), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

            var labelDescription = new Label { Text = "Description du problème :", Location = new Point(20, 95), AutoSize = true };
            texteDescription = new TextBox
            {
                Location = new Point(20, 120),
                Width = 340,
                Height = 90,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            labelErreur = new Label
            {
                Text = "",
                ForeColor = Color.Red,
                Location = new Point(20, 220),
                Width = 340
            };

            var boutonEnregistrer = new Button { Text = "Enregistrer", Location = new Point(140, 245), Width = 120 };
            boutonEnregistrer.Click += BoutonEnregistrer_Click;

            this.Controls.Add(labelClient);
            this.Controls.Add(listeClients);
            this.Controls.Add(labelProduit);
            this.Controls.Add(listeProduits);
            this.Controls.Add(labelDescription);
            this.Controls.Add(texteDescription);
            this.Controls.Add(labelErreur);
            this.Controls.Add(boutonEnregistrer);
        }

        private void ChargerListes()
        {
            var clients = Controleur.ObtenirClients();
            listeClients.DataSource = clients;
            listeClients.DisplayMember = "Nom";
            listeClients.ValueMember = "Id";

            var produits = Controleur.ObtenirProduits();
            listeProduits.DataSource = produits;
            listeProduits.DisplayMember = "Designation";
            listeProduits.ValueMember = "Id";
        }

        private void BoutonEnregistrer_Click(object sender, EventArgs e)
        {
            if (listeClients.SelectedValue == null || listeProduits.SelectedValue == null)
            {
                labelErreur.Text = "Merci de choisir un client et un produit.";
                return;
            }

            // creerDemande(description, produitId) -> validerDonnees() -> INSERT
            bool succes = Controleur.CreerDemande(
                texteDescription.Text.Trim(),
                (int)listeClients.SelectedValue,
                (int)listeProduits.SelectedValue,
                utilisateurConnecte.Id,
                out string erreur);

            if (succes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                labelErreur.Text = erreur;
            }
        }
    }
}
