using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HubeSoft.Design;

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

        public static ThemeMode LoadTheme() =>
            Enum.TryParse(Get(ThemeKey), true, out ThemeMode mode) ? mode : ThemeMode.System;

        public static void SaveTheme(ThemeMode mode) => Set(ThemeKey, mode.ToString());

        private const string LanguageKey = "Sprache";

        /// <summary>„system“, „de“, „en“, „es“ oder „fr“.</summary>
        public static string LoadLanguage() => Get(LanguageKey) ?? Sprache.System;

        public static void SaveLanguage(string wahl) => Set(LanguageKey, wahl);

        // ------------------------------------------------------------------ ini lesen/schreiben

        private static List<KeyValuePair<string, string>> ReadAll()
        {
            var list = new List<KeyValuePair<string, string>>();
            try
            {
                if (!File.Exists(FilePath)) return list;
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    int eq = line.IndexOf('=');
                    if (eq > 0) list.Add(new KeyValuePair<string, string>(line.Substring(0, eq).Trim(), line.Substring(eq + 1).Trim()));
                }
            }
            catch { /* unlesbar → Standardwerte */ }
            return list;
        }

        public static string Get(string key) =>
            ReadAll().FirstOrDefault(kv => string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase)).Value;

        public static void Set(string key, string value)
        {
            try
            {
                var list = ReadAll().Where(kv => !string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase)).ToList();
                list.Add(new KeyValuePair<string, string>(key, value));
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllLines(FilePath, list.Select(kv => kv.Key + "=" + kv.Value));
            }
            catch { /* Einstellungen sind nicht kritisch */ }
        }
    }
}
