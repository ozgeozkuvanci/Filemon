using System;
using System.IO;
using Microsoft.Win32;
using Filemon.Core;

namespace Filemon.Shell
{
    /// <summary>
    /// Uygulamanın eski adı Kumkat'tı. Eski sürümden gelen kullanıcıların ayarlarını ve
    /// Windows'a eklenmiş girişlerini (başlangıç, Gönder, sağ tık) Filemon'a taşır.
    /// Her açılışta çağrılır; eski iz yoksa hiçbir şey yapmaz.
    /// </summary>
    internal static class LegacyMigration
    {
        private const string OldName = "Kumkat";
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string OldVerbKey = @"Software\Classes\*\shell\Kumkat";

        private static string OldSendToLink =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SendTo), "Kumkat ile dönüştür.lnk");

        /// <param name="reapply">Eskiden açık olan girişler Filemon için yeniden açılsın mı
        /// (kurulum ya da kaldırma sırasında false: onlar kendi seçimini uygular).</param>
        public static void Run(bool reapply)
        {
            MoveDataDir();

            bool startup = false, sendTo = false, contextMenu = false;
            Try("legacy-startup", () =>
            {
                using var k = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
                if (k?.GetValue(OldName) is string)
                {
                    k.DeleteValue(OldName, false);
                    startup = true;
                }
            });
            Try("legacy-sendto", () =>
            {
                if (File.Exists(OldSendToLink))
                {
                    File.Delete(OldSendToLink);
                    sendTo = true;
                }
            });
            Try("legacy-context", () =>
            {
                using (var k = Registry.CurrentUser.OpenSubKey(OldVerbKey))
                    contextMenu = k != null;
                if (contextMenu) Registry.CurrentUser.DeleteSubKeyTree(OldVerbKey, false);
            });

            if (!(startup || sendTo || contextMenu)) return;
            Log.Write($"Kumkat girişleri kaldırıldı (başlangıç={startup}, gönder={sendTo}, sağ tık={contextMenu})");
            if (!reapply) return;
            if (startup) Try("legacy-startup-new", () => Integration.SetStartup(true));
            if (sendTo) Try("legacy-sendto-new", () => Integration.SetSendTo(true));
            if (contextMenu) Try("legacy-context-new", () => Integration.SetContextMenu(true));
        }

        /// <summary>%AppData%\Kumkat → %AppData%\Filemon (yalnızca yeni klasör henüz yoksa).</summary>
        private static void MoveDataDir()
        {
            try
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string oldDir = Path.Combine(appData, OldName);
                string newDir = Path.Combine(appData, "Filemon");
                if (!Directory.Exists(oldDir) || Directory.Exists(newDir)) return;

                Directory.Move(oldDir, newDir);
                string oldLog = Path.Combine(newDir, "kumkat.log");
                string newLog = Path.Combine(newDir, "filemon.log");
                if (File.Exists(oldLog) && !File.Exists(newLog)) File.Move(oldLog, newLog);
                Log.Write("Ayarlar %AppData%\\Kumkat klasöründen taşındı");
            }
            catch (Exception ex)
            {
                // taşınamadıysa (ör. eski sürüm hâlâ açık) varsayılan ayarlarla devam et
                Log.Error("legacy-data", ex);
            }
        }

        private static void Try(string what, Action action)
        {
            try { action(); }
            catch (Exception ex) { Log.Error(what, ex); }
        }
    }
}
