using AkademineSistema;
using System;
using System.Windows.Forms;

namespace AkademineSistema
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Pradinė forma - prisijungimas
            Application.Run(new LoginForm());
        }
    }
}
