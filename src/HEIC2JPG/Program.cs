using System;
using System.IO;
using System.Windows.Forms;

namespace HubeSoft.Heic2Jpg
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string magick = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImageMagick", "magick.exe");
            if (!File.Exists(magick))
            {
                MessageBox.Show(
                    "ImageMagick wurde nicht gefunden:\n" + magick +
                    "\n\nDer Ordner \"ImageMagick\" muss neben " + AppInfo.Name + ".exe liegen.",
                    AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kommandozeilen-Argumente = Dateien/Ordner, die auf die exe gezogen wurden
            Application.Run(new MainForm(new Converter(magick), args));
        }
    }
}
