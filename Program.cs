using System;
using System.Windows.Forms;

namespace SAV_App
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Créer la base de données SQLite si elle n'existe pas encore
            DatabaseHelper.Initialiser();

            Application.Run(new FormLogin());
        }
    }
}
