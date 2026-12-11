using System;
using System.Drawing;
using System.Windows.Forms;

namespace SAV_App
{
    // Correspond au cas d'utilisation "Planifier une intervention"
    public class FormPlanifierIntervention : Form
    {
        private readonly int demandeId;
        private DateTimePicker selecteurDate;
        private TextBox texteCompteRendu;

        public FormPlanifierIntervention(int demandeId)
        {
            this.demandeId = demandeId;
            ConstruireInterface();
        }

        private void ConstruireInterface()
        {
            this.Text = "Planifier une intervention";
            this.Size = new Size(380, 260);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var labelDate = new Label { Text = "Date de l'intervention :", Location = new Point(20, 20), AutoSize = true };
            selecteurDate = new DateTimePicker { Location = new Point(20, 45), Width = 300, Format = DateTimePickerFormat.Short };

            var labelCompteRendu = new Label { Text = "Note / compte-rendu :", Location = new Point(20, 85), AutoSize = true };
            texteCompteRendu = new TextBox
            {
                Location = new Point(20, 110),
                Width = 300,
                Height = 70,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            var boutonEnregistrer = new Button { Text = "Enregistrer", Location = new Point(110, 190), Width = 120 };
            boutonEnregistrer.Click += BoutonEnregistrer_Click;

            this.Controls.Add(labelDate);
            this.Controls.Add(selecteurDate);
            this.Controls.Add(labelCompteRendu);
            this.Controls.Add(texteCompteRendu);
            this.Controls.Add(boutonEnregistrer);
        }

        private void BoutonEnregistrer_Click(object sender, EventArgs e)
        {
            Controleur.PlanifierIntervention(demandeId, selecteurDate.Value, texteCompteRendu.Text.Trim());
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
