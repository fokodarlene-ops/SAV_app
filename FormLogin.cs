using System;
using System.Drawing;
using System.Windows.Forms;

namespace SAV_App
{
    // Correspond au cas d'utilisation "S'authentifier"
    public class FormLogin : Form
    {
        private TextBox texteLogin;
        private TextBox texteMotDePasse;
        private Label labelErreur;
        private Button boutonConnexion;

        public FormLogin()
        {
            ConstruireInterface();
        }

        private void ConstruireInterface()
        {
            this.Text = "SAV - Connexion";
            this.Size = new Size(360, 260);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var labelTitre = new Label
            {
                Text = "Service Après-Vente",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(60, 20)
            };

            var labelLogin = new Label { Text = "Identifiant :", Location = new Point(30, 80), AutoSize = true };
            texteLogin = new TextBox { Location = new Point(140, 77), Width = 160 };

            var labelMotDePasse = new Label { Text = "Mot de passe :", Location = new Point(30, 115), AutoSize = true };
            texteMotDePasse = new TextBox { Location = new Point(140, 112), Width = 160, PasswordChar = '*' };

            boutonConnexion = new Button { Text = "Se connecter", Location = new Point(140, 150), Width = 160 };
            boutonConnexion.Click += BoutonConnexion_Click;

            labelErreur = new Label
            {
                Text = "",
                ForeColor = Color.Red,
                Location = new Point(30, 185),
                Width = 300,
                AutoSize = false
            };

            this.Controls.Add(labelTitre);
            this.Controls.Add(labelLogin);
            this.Controls.Add(texteLogin);
            this.Controls.Add(labelMotDePasse);
            this.Controls.Add(texteMotDePasse);
            this.Controls.Add(boutonConnexion);
            this.Controls.Add(labelErreur);

            this.AcceptButton = boutonConnexion;
        }

        private void BoutonConnexion_Click(object sender, EventArgs e)
        {
            // authentifier(login, motDePasse)
            var utilisateur = Controleur.Authentifier(texteLogin.Text.Trim(), texteMotDePasse.Text);

            if (utilisateur != null)
            {
                var formPrincipal = new FormPrincipal(utilisateur);
                formPrincipal.Show();
                this.Hide();
                formPrincipal.FormClosed += (s, args) => this.Close();
            }
            else
            {
                labelErreur.Text = "Identifiant ou mot de passe incorrect.";
            }
        }
    }
}
