using System;
using System.Drawing;
using System.Windows.Forms;

namespace SAV_App
{
    // Tableau de bord principal, affiché après connexion
    public class FormPrincipal : Form
    {
        private readonly Utilisateur utilisateurConnecte;
        private DataGridView grilleDemandes;
        private Button boutonNouvelleDemande;
        private Button boutonPlanifierIntervention;
        private Button boutonCloturer;
        private Label labelBienvenue;

        public FormPrincipal(Utilisateur utilisateur)
        {
            utilisateurConnecte = utilisateur;
            ConstruireInterface();
            ChargerDemandes();
        }

        private void ConstruireInterface()
        {
            this.Text = "SAV - Tableau de bord";
            this.Size = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterScreen;

            labelBienvenue = new Label
            {
                Text = $"Connecté(e) : {utilisateurConnecte.Nom}  ({utilisateurConnecte.Role})",
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            grilleDemandes = new DataGridView
            {
                Location = new Point(20, 50),
                Size = new Size(700, 300),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            boutonNouvelleDemande = new Button
            {
                Text = "Nouvelle demande",
                Location = new Point(20, 370),
                Width = 160
            };
            boutonNouvelleDemande.Click += BoutonNouvelleDemande_Click;

            boutonPlanifierIntervention = new Button
            {
                Text = "Planifier une intervention",
                Location = new Point(200, 370),
                Width = 180
            };
            boutonPlanifierIntervention.Click += BoutonPlanifierIntervention_Click;

            boutonCloturer = new Button
            {
                Text = "Clôturer la demande",
                Location = new Point(400, 370),
                Width = 160
            };
            boutonCloturer.Click += BoutonCloturer_Click;

            // Seul le responsable peut clôturer une demande (cf. diagramme de cas d'utilisation)
            boutonCloturer.Visible = utilisateurConnecte.Role == "Responsable";
            boutonNouvelleDemande.Visible = utilisateurConnecte.Role == "Agent";
            boutonPlanifierIntervention.Visible = utilisateurConnecte.Role == "Agent";

            this.Controls.Add(labelBienvenue);
            this.Controls.Add(grilleDemandes);
            this.Controls.Add(boutonNouvelleDemande);
            this.Controls.Add(boutonPlanifierIntervention);
            this.Controls.Add(boutonCloturer);
        }

        private void ChargerDemandes()
        {
            var demandes = Controleur.ObtenirDemandes();
            grilleDemandes.DataSource = demandes;

            if (grilleDemandes.Columns["ClientId"] != null) grilleDemandes.Columns["ClientId"].Visible = false;
            if (grilleDemandes.Columns["ProduitId"] != null) grilleDemandes.Columns["ProduitId"].Visible = false;
            if (grilleDemandes.Columns["UtilisateurId"] != null) grilleDemandes.Columns["UtilisateurId"].Visible = false;
        }

        private void BoutonNouvelleDemande_Click(object sender, EventArgs e)
        {
            var formNouvelleDemande = new FormNouvelleDemande(utilisateurConnecte);
            if (formNouvelleDemande.ShowDialog() == DialogResult.OK)
            {
                ChargerDemandes();
            }
        }

        private void BoutonPlanifierIntervention_Click(object sender, EventArgs e)
        {
            if (grilleDemandes.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez d'abord une demande dans la liste.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var demande = (DemandeSAV)grilleDemandes.CurrentRow.DataBoundItem;
            var formPlanification = new FormPlanifierIntervention(demande.Id);
            if (formPlanification.ShowDialog() == DialogResult.OK)
            {
                ChargerDemandes();
            }
        }

        private void BoutonCloturer_Click(object sender, EventArgs e)
        {
            if (grilleDemandes.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez d'abord une demande dans la liste.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var demande = (DemandeSAV)grilleDemandes.CurrentRow.DataBoundItem;
            Controleur.ClotureDemande(demande.Id);
            ChargerDemandes();
        }
    }
}
