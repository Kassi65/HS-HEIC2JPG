using System;
using System.IO;
using System.Linq;

namespace HubeSoft.Heic2Jpg
{
    /// <summary>
    /// Benutzereinstellungen in %APPDATA%\HubeSoft\HS-HEIC2JPG\einstellungen.ini
    /// (nicht neben der exe, da dort evtl. keine Schreibrechte bestehen).
    /// </summary>
    internal static class Settings
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "HubeSoft", AppInfo.Name, "einstellungen.ini");

        private const string ThemeKey = "Darstellung";

        public static ThemeMode LoadTheme()
        {
            try
            {
                if (!File.Exists(FilePath)) return ThemeMode.System;
                string line = File.ReadAllLines(FilePath)
                    .FirstOrDefault(l => l.StartsWith(ThemeKey + "=", StringComparison.OrdinalIgnoreCase));
                if (line != null && Enum.TryParse(line.Substring(ThemeKey.Length + 1).Trim(), true, out ThemeMode mode))
                    return mode;
            }
            catch { /* unlesbar → Standard */ }
            return ThemeMode.System;
        }

        public static void SaveTheme(ThemeMode mode)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllText(FilePath, $"{ThemeKey}={mode}\r\n");
            }
            catch { /* Einstellung ist nicht kritisch */ }
        }
    }
}
