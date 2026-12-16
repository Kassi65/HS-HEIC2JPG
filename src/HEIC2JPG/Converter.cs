using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace HubeSoft.Heic2Jpg
{
    /// <summary>Wandelt einzelne HEIC/HEIF-Dateien mit dem mitgelieferten magick.exe in JPG um.</summary>
    internal sealed class Converter
    {
        public Converter(string magickPath)
        {
            MagickPath = magickPath;
        }

        public string MagickPath { get; }

        /// <summary>
        /// Wandelt <paramref name="source"/> nach <paramref name="target"/> um.
        /// Rückgabe: null bei Erfolg, sonst Fehlertext. Bei Abbruch: OperationCanceledException.
        /// </summary>
        public async Task<string> ConvertAsync(string source, string target, int quality, CancellationToken ct)
        {
            // Erst temporär schreiben, damit Abbrüche keine halben JPGs hinterlassen,
            // die beim nächsten Lauf fälschlich als „existiert bereits“ übersprungen würden.
            string tmp = target + ".part";

            var psi = new ProcessStartInfo
            {
                FileName = MagickPath,
                // [0]          nur das Hauptbild (HEICs können weitere Bilder enthalten → sonst -0/-1-Dateien)
                // -auto-orient Pixel richtig drehen; EXIF-Orientation wird passend auf 1 gesetzt
                // EXIF-, XMP- und ICC-Profile übernimmt ImageMagick automatisch.
                Arguments = $"\"{source}[0]\" -auto-orient -quality {quality} \"jpg:{tmp}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                StandardErrorEncoding = Encoding.UTF8,
                StandardOutputEncoding = Encoding.UTF8,
            };
            psi.EnvironmentVariables["MAGICK_HOME"] = Path.GetDirectoryName(MagickPath);

            int exitCode;
            string stderr;
            using (var p = new Process { StartInfo = psi, EnableRaisingEvents = true })
            {
                var exited = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                p.Exited += (s, e) => exited.TrySetResult(true);
                p.Start();
                Task<string> errTask = p.StandardError.ReadToEndAsync();
                Task<string> outTask = p.StandardOutput.ReadToEndAsync();

                using (ct.Register(() => { try { if (!p.HasExited) p.Kill(); } catch { /* bereits beendet */ } }))
                {
                    await exited.Task.ConfigureAwait(false);
                }
                p.WaitForExit();
                stderr = await errTask.ConfigureAwait(false);
                await outTask.ConfigureAwait(false);
                exitCode = p.ExitCode;
            }

            if (ct.IsCancellationRequested)
            {
                TryDelete(tmp);
                throw new OperationCanceledException(ct);
            }
            if (exitCode != 0 || !File.Exists(tmp))
            {
                TryDelete(tmp);
                string msg = Regex.Replace(stderr ?? "", @"\s+", " ").Trim();
                return msg.Length > 0 ? msg : Texte.F("Fehler_Exitcode", exitCode);
            }

            if (File.Exists(target)) File.Delete(target);
            File.Move(tmp, target);

            // Zeitstempel des Originals übernehmen (wichtig für die Sortierung in Fotoprogrammen)
            var orig = new FileInfo(source);
            File.SetCreationTime(target, orig.CreationTime);
            File.SetLastWriteTime(target, orig.LastWriteTime);
            return null;
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { /* egal */ }
        }
    }
}
