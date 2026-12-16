using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

namespace HubeSoft.Heic2Jpg
{
    /// <summary>Programmangaben aus den Assembly-Attributen (gepflegt in HEIC2JPG.csproj).</summary>
    internal static class AppInfo
    {
        public const string Name = "HS-HEIC2JPG";

        /// <summary>Kurzbeschreibung in der aktiven Sprache (Über-Dialog).</summary>
        public static string Description => Texte.T("App_Beschreibung");

        public static string Version => Application.ProductVersion;   // InformationalVersion, z. B. "1.0.0"

        public static string Company => Application.CompanyName;

        public static string Copyright =>
            Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? "";

        public static string ImageMagickVersion(string magickPath)
        {
            try { return FileVersionInfo.GetVersionInfo(magickPath).ProductVersion ?? "?"; }
            catch { return "?"; }
        }
    }
}
