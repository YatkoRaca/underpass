// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Ücretsizdir. Dilediğiniz gibi kullanabilir, resmi paketi paylaşabilir ve kodu inceleyebilirsiniz.
// Satılması, başkasının eseri gibi gösterilmesi, sahibinin adının ya da destek bağlantısının kaldırılması veya değiştirilmesi yasaktır. Koşullar: LICENSE
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using Microsoft.Win32;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
[assembly: AssemblyTitle("Underpass")]
[assembly: AssemblyProduct("Underpass")]
[assembly: AssemblyCompany("YatkoRaca")]
[assembly: AssemblyCopyright("Copyright © 2026-2027 YatkoRaca. May not be sold or redistributed in modified form.")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace Underpass
{
    static class Program
    {
        [STAThread]
        static void Main(string[] a)
        {
            AppDomain.CurrentDomain.UnhandledException += (g, e) => Coktu(e.ExceptionObject as Exception);
            if (!NetVar())
            {
                MessageBox.Show(Dil.M("netGerek") + "\n\nhttps://dotnet.microsoft.com/download/dotnet-framework/net48", "Underpass", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (Acilis.Yonetici()) { Acilis.Tut(); Calis(Array.IndexOf(a, Acilis.OturumArg) >= 0); return; }
            if (Array.IndexOf(a, Acilis.OturumArg) >= 0) return;
            if (Acilis.AcikOlaniGetir()) return;
            if (Array.IndexOf(a, Acilis.YukseltArg) >= 0) MessageBox.Show(Dil.M("yoneticiGerek"), "Underpass", MessageBoxButton.OK, MessageBoxImage.Warning);
            else Acilis.Yukselt();
        }

        static bool NetVar()
        {
            using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full"))
                return k != null && k.GetValue("Release") is int && (int)k.GetValue("Release") >= 528040;
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        static void Calis(bool sessiz)
        {
            bool ilk;
            using (var one = new EventWaitHandle(false, EventResetMode.AutoReset, Acilis.OneGetir, out ilk, Acilis.OneGetirIzni()))
            {
                if (!ilk) { if (!sessiz) one.Set(); return; }
                var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
                var p = new Pencere(Ayarlar.Oku(), a => a.Yaz());
                app.MainWindow = p.W; pencere = p;
                app.SessionEnding += delegate { p.Birak(); };
                app.DispatcherUnhandledException += (g, e) => { e.Handled = true; Coktu(e.Exception); };
                ThreadPool.RegisterWaitForSingleObject(one, delegate { app.Dispatcher.BeginInvoke(new Action(p.OneGetir)); }, null, Timeout.Infinite, false);
                app.Startup += delegate { p.Basla(sessiz); };
                app.Run();
                Gunluk.Kapat("Underpass closed");
            }
        }

        static Pencere pencere;
        static int coktu;

        static void Coktu(Exception e)
        {
            if (Interlocked.Exchange(ref coktu, 1) == 1)
            {
                if (pencere == null || !pencere.W.Dispatcher.CheckAccess()) Thread.Sleep(Timeout.Infinite);
                return;
            }
            Gunluk.Coktu(e);
            try { Topla(); } catch (Exception h) { Gunluk.Hata("closing", h); }
            string ayrinti = e == null ? "" : "\n\n" + Gunluk.Gizle(e.GetType().Name + ": " + e.Message + " @ " + ((e.StackTrace ?? "").Split('\n')[0]).Trim());
            MessageBox.Show(Dil.M("hataOldu") + ayrinti, "Underpass " + Assembly.GetExecutingAssembly().GetName().Version.ToString(3), MessageBoxButton.OK, MessageBoxImage.Error);
            Gunluk.Kapat("crash");
            Environment.Exit(1);
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        static void Topla()
        {
            if (pencere == null) return;
            var d = pencere.W.Dispatcher;
            Action topla = () => { pencere.Birak(); pencere.W.IsEnabled = false; };
            if (d.CheckAccess()) topla();
            else d.Invoke(topla, System.Windows.Threading.DispatcherPriority.Send, CancellationToken.None, TimeSpan.FromSeconds(10));
        }
    }
}
