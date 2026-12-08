using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Filemon.Core;

namespace Filemon
{
    public static class Program
    {
        private const string MutexName = @"Local\Filemon.Tray.Singleton";

        [STAThread]
        public static int Main(string[] args)
        {
            // Eski adı Kumkat'tı: ayarları ve Windows girişlerini taşı (kurulum/kaldırma kendi seçimini uygular)
            bool installerCall = args.Any(a => string.Equals(a, "--setup", StringComparison.OrdinalIgnoreCase)
                                            || string.Equals(a, "--cleanup", StringComparison.OrdinalIgnoreCase));
            Filemon.Shell.LegacyMigration.Run(reapply: !installerCall);

            // Kurulum / kaldırma programının çağırdığı komutlar: arayüz açmadan işini yap ve çık
            if (args.Contains("--cleanup", StringComparer.OrdinalIgnoreCase))
            {
                Filemon.Shell.Integration.RemoveAll();
                return 0;
            }
            int setupAt = Array.FindIndex(args, a => string.Equals(a, "--setup", StringComparison.OrdinalIgnoreCase));
            if (setupAt >= 0)
            {
                var opts = args.Skip(setupAt + 1).Select(a => a.ToLowerInvariant()).ToList();
                // kurulumda seçilen dil: "lang=ar" / "lang=tr" (yoksa Windows diline göre)
                string? lang = opts.FirstOrDefault(o => o.StartsWith("lang=", StringComparison.Ordinal))?.Substring(5);
                var s = Settings.Load();
                if (lang == Loc.Turkish || lang == Loc.Darija) s.Language = lang;
                s.StartupConfigured = true; // kurulumdaki "Windows açılınca başlat" seçimi geçerli
                s.Save();
                Filemon.Shell.Integration.ApplySetup(
                    startup: opts.Contains("startup"),
                    sendTo: opts.Contains("sendto"),
                    contextMenu: opts.Contains("ctxmenu"));
                return 0;
            }

            var files = args
                .Where(a => !a.StartsWith("--", StringComparison.Ordinal))
                .Select(a => { try { return Path.GetFullPath(a.Trim('"')); } catch { return ""; } })
                .Where(File.Exists)
                .ToList();

            using var mutex = new Mutex(true, MutexName, out bool isFirstInstance);
            if (!isFirstInstance)
            {
                // Tepside zaten çalışıyor: dosyaları ona ver ve çık (Gönder menüsü / sağ tık / ikinci çift tıklama)
                if (files.Count > 0) TrayApp.SendToRunningInstance(files);
                return 0;
            }

            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetUnhandledExceptionMode(System.Windows.Forms.UnhandledExceptionMode.CatchException);
            System.Windows.Forms.Application.ThreadException += (_, e) => Log.Error("winforms", e.Exception);

            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            app.DispatcherUnhandledException += OnUiException;
            AppDomain.CurrentDomain.UnhandledException += (_, e) => Log.Write($"Yakalanmamış hata: {e.ExceptionObject}");
            System.Threading.Tasks.TaskScheduler.UnobservedTaskException += (_, e) =>
            {
                Log.Error("task", e.Exception);
                e.SetObserved();
            };

            Log.Write($"Filemon başlıyor ({string.Join(" ", args)})");
            using var tray = new TrayApp();
            app.Startup += (_, __) =>
            {
                tray.Start();
                if (files.Count > 0) tray.EnqueueFromOutside(files);
            };
            return app.Run();
        }

        private static void OnUiException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            Log.Error("ui", e.Exception);
            e.Handled = true; // tepsi uygulaması tek bir hatada kapanmasın
        }
    }
}
