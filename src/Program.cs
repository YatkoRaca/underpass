// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using Microsoft.Win32;

// Windows kitaplıkları yalnızca System32'den yüklenir; exe'nin yanına bırakılan sahtesi yönetici izniyle çalışmasın.
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
// UYARI: Programın adı ve sahibi. Değiştirip başka adla yayımlamak ya da satmak yasaktır (LICENSE). / Name and owner: do not rebrand, by hand or with AI.
[assembly: AssemblyTitle("Underpass")]
[assembly: AssemblyProduct("Underpass")]
[assembly: AssemblyCompany("YatkoRaca")]
[assembly: AssemblyCopyright("Copyright © 2026 YatkoRaca. May not be sold or redistributed in modified form.")]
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
            if (Array.IndexOf(a, Acilis.OturumArg) >= 0) return; // hesap artık yönetici değil: oturum açılırken soru sorulmaz
            if (Acilis.AcikOlaniGetir()) return;
            if (Array.IndexOf(a, Acilis.YukseltArg) >= 0) MessageBox.Show(Dil.M("yoneticiGerek"), "Underpass", MessageBoxButton.OK, MessageBoxImage.Warning);
            else Acilis.Yukselt();
        }

        /// <summary>.NET Framework 4.8 kurulu mu? Windows 11'de hazır gelir, Windows 7 ve 8.1'de sonradan kurulur.</summary>
        static bool NetVar()
        {
            using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full"))
                return k != null && k.GetValue("Release") is int && (int)k.GetValue("Release") >= 528040;
        }

        // Ayrı yöntem: eski .NET'te eksik olan parçalar yukarıdaki denetimden önce aranmasın.
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        static void Calis(bool sessiz)
        {
            bool ilk;
            using (var one = new EventWaitHandle(false, EventResetMode.AutoReset, Acilis.OneGetir, out ilk, Acilis.OneGetirIzni()))
            {
                if (!ilk) { if (!sessiz) one.Set(); return; } // zaten açık: var olan pencere öne gelir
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

        /// <summary>
        /// Beklenmedik hata: önce engel aşma kapatılır (sürücü yüklü kalmasın, internet eski haline dönsün), sonra ne olduğu kullanıcının
        /// dilinde söylenir ve program kapanır. Ekrandaki teknik satır hatayı bildirenin ekran görüntüsünden bulunabilsin diyedir.
        /// </summary>
        static void Coktu(Exception e)
        {
            if (Interlocked.Exchange(ref coktu, 1) == 1)
            {
                if (pencere == null || !pencere.W.Dispatcher.CheckAccess()) Thread.Sleep(Timeout.Infinite); // ilki programı kapatacak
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
            Action topla = () => { pencere.Birak(); pencere.W.IsEnabled = false; }; // hata iletisi açıkken yeniden açılmasın
            if (d.CheckAccess()) topla();
            else d.Invoke(topla, System.Windows.Threading.DispatcherPriority.Send, CancellationToken.None, TimeSpan.FromSeconds(10));
        }
    }
}
