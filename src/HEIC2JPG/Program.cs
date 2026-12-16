using System;
using System.IO;
using System.Windows.Forms;
using HubeSoft.Design;

namespace HubeSoft.Heic2Jpg
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // gespeicherte Sprache bzw. Windows-Sprache; /lang:de|en|es|fr hat Vorrang
            args = Sprache.Start(args, Settings.LoadLanguage());

            string magick = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImageMagick", "magick.exe");
            if (!File.Exists(magick))
            {
                MessageBox.Show(Texte.F("Fehler_Magick", magick, AppInfo.Name),
                    AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kommandozeilen-Argumente = Dateien/Ordner, die auf die exe gezogen wurden
            Application.Run(new MainForm(new Converter(magick), args));
        }
    }
}
