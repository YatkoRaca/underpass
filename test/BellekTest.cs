// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Underpass
{
    /// <summary>Pencerenin belleğini ve işlemci süresini ölçer. Motor çalışmaz, yönetici izni istemez.</summary>
    static class BellekTest
    {
        static void Bekle(int ms)
        {
            var c = new System.Windows.Threading.DispatcherFrame(); var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) };
            t.Tick += delegate { t.Stop(); c.Continue = false; }; t.Start(); System.Windows.Threading.Dispatcher.PushFrame(c);
        }
        static void Yaz(string ne, int sureMs = 3000)
        {
            using (var p = Process.GetCurrentProcess())
            using (var s = new PerformanceCounter("Process", "Working Set - Private", p.ProcessName))
            {
                var once = p.TotalProcessorTime; var sure = Stopwatch.StartNew(); Bekle(sureMs); p.Refresh();
                Console.WriteLine("{0,-34} Gorev Yoneticisi {1,5:0.0} MB   toplam {2,4:0} MB   ayrilan {3,4:0} MB   .NET {4,4:0.0} MB   islemci %{5:0.0} (tek cekirdek)", ne, s.NextValue() / 1048576, p.WorkingSet64 / 1048576.0, p.PrivateMemorySize64 / 1048576.0, GC.GetTotalMemory(false) / 1048576.0, (p.TotalProcessorTime - once).TotalMilliseconds * 100 / sure.ElapsedMilliseconds);
            }
        }

        [STAThread]
        static void Main(string[] a)
        {
            var ay = Ayarlar.Varsayilan(); ay.Dil = "tr";
            var p = new Pencere(ay, x => { }, Bagis.Coz("{\"Sayfa\":\"https://ornek.test/\"}"));
            p.W.Show(); p.W.Activate();
            p.BulunanlariGoster(Kesif.Tara());
            foreach (Satir s in ((System.Windows.Controls.ItemsControl)p.W.FindName("BulunanListe")).Items) if (s.SimgeAdi != null) s.Simge = Kesif.SimgeAl(s.SimgeAdi, 64);
            p.DurumuGoster(true); Bekle(2500); Yaz("acik, onde: " + p.W.IsActive);
            p.KullanimGoster(ay.Uygulamalar[0].Kopya()); p.KullanimGoster(ay.Uygulamalar[1].Kopya()); Yaz("kapidan gecerken");
            Bekle(1000); ay.SonDestek = null; p.GunlukDestek(DateTime.Now); Yaz("destek ekrani acilirken"); Yaz("destek ekrani dururken", 7000); ((System.Windows.Controls.Button)p.W.FindName("BagisDevam")).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Bekle(1000);
            p.W.WindowState = WindowState.Minimized; Bekle(2500); Yaz("kucultulmus");
            p.W.WindowState = WindowState.Normal; Bekle(500); p.W.Hide(); Bekle(2500); Yaz("saatin yaninda"); Bekle(5000); Yaz("saatin yaninda, 15 sn ortalama", 15000);
            var ac = Stopwatch.StartNew(); p.W.Show(); p.W.Activate(); Bekle(1); Console.WriteLine("yeniden acilis " + ac.ElapsedMilliseconds + " ms"); Bekle(1500); Yaz("yeniden acik");
            Environment.Exit(0);
        }
    }
}
