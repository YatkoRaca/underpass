// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Underpass
{
    /// <summary>Gerçek sürücü ve gerçek bağlantıyla deneme. Yönetici ister. Kullanım: CanliTest.exe sonuc.txt node.exe ping.js</summary>
    static class CanliTest
    {
        static readonly StringBuilder rapor = new StringBuilder();
        static void Yaz(string s) { rapor.AppendLine(s); Console.WriteLine(s); }
        static readonly string[] siteler = { "discord.com", "gateway.discord.gg", "cdn.discordapp.com", "updates.discord.com", "www.roblox.com" };

        static string Calistir(string exe, string arg)
        {
            var b = new ProcessStartInfo(exe, arg) { UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true };
            using (var p = Process.Start(b)) { string s = p.StandardOutput.ReadToEnd(); p.WaitForExit(); return s.Trim(); }
        }
        static bool Baglan(string exe, string site)
        {
            string s = Calistir(exe, "-s -o NUL -m 8 -w \"%{http_code} %{ssl_verify_result} %{exitcode}\" https://" + site + "/");
            return s.EndsWith(" 0 0") && !s.StartsWith("000"); // sertifika doğrulandı ve cevap geldi
        }
        static void Dene(string baslik, string exe, int tekrar)
        {
            var isler = siteler.Select(s => Task.Run(() => s + " " + Enumerable.Range(0, tekrar).Count(i => Baglan(exe, s)) + "/" + tekrar)).ToArray();
            Yaz(baslik + ": " + string.Join(", ", isler.Select(t => t.Result)));
        }
        static string Olc()
        {
            var l = new List<long>();
            using (var p = new Ping()) for (int i = 0; i < 40; i++) { var r = p.Send("1.1.1.1", 1000); if (r.Status == IPStatus.Success) l.Add(r.RoundtripTime); System.Threading.Thread.Sleep(50); }
            l.Sort();
            return l.Count == 0 ? "cevap yok" : "ortanca " + l[l.Count / 2] + " ms, ortalama " + l.Average().ToString("0.0") + " ms, kayip " + (40 - l.Count);
        }
        static string TlsSuresi(string exe)
        {
            var l = Enumerable.Range(0, 15).Select(i => double.Parse(Calistir(exe, "-s -o NUL -m 8 -w \"%{time_appconnect}\" https://example.com/"), System.Globalization.CultureInfo.InvariantCulture) * 1000).OrderBy(x => x).ToArray();
            return "ortanca " + l[7].ToString("0") + " ms";
        }

        /// <summary>Motoru açık tutar; dosyaya yazılan exe yollarını (| ile ayrılmış) listede açık sayar. "bitir" yazınca ya da 80 sn sonra kapanır.</summary>
        static int Kumanda(Motor motor, string klasor, string[] a)
        {
            string son = null, cevap = a[1] + ".cevap"; var sure = Stopwatch.StartNew();
            try
            {
                motor.Baslat(klasor);
                while (sure.Elapsed.TotalSeconds < 80)
                {
                    string s = null;
                    try { s = File.ReadAllText(a[1]).Trim(); } catch (IOException) { }
                    if (s == "bitir") break;
                    if (s != null && s != son)
                    {
                        son = s;
                        motor.ListeyiAyarla(s.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries).Select(Uygulama.ExedenYap));
                        File.WriteAllText(cevap, s);
                    }
                    System.Threading.Thread.Sleep(50);
                }
            }
            catch (Exception e) { File.WriteAllText(cevap, "HATA " + e); }
            finally { motor.Durdur(); File.WriteAllText(cevap, "bitti"); }
            return 0;
        }

        static int Main(string[] a)
        {
            string klasor = AppDomain.CurrentDomain.BaseDirectory;
            var motor = new Motor();
            if (a[0] == "kumanda") return Kumanda(motor, klasor, a);
            try
            {
                string curl = Path.Combine(Environment.SystemDirectory, "curl.exe"), disarida = Path.Combine(klasor, "disarida.exe");
                File.Copy(curl, disarida, true);
                var secili = Uygulama.ExedenYap(curl); var node = Uygulama.ExedenYap(a[1]);
                int olay = 0; var adlar = new HashSet<string>();
                motor.Kullanildi += u => { lock (adlar) { olay++; adlar.Add(u.Ad); } };
                motor.BeklenmedikDurdu += s => Yaz("BEKLENMEDIK: " + s);

                Yaz("ping kapali     : " + Olc());
                Yaz("TLS kapali      : " + TlsSuresi(disarida));
                string normal = "\"" + a[2] + "\" --normal";
                Yaz("buyuk paket kapali : " + Calistir(a[1], normal));
                motor.ListeyiAyarla(new[] { secili }); motor.Baslat(klasor);
                Yaz("buyuk paket acik, node listede degil : " + Calistir(a[1], normal));
                motor.Durdur();
                Dene("1 kapali  secili ", curl, 1);
                motor.ListeyiAyarla(new[] { secili, node }); motor.Baslat(klasor);
                Yaz("ping acik       : " + Olc());
                Yaz("TLS acik disari : " + TlsSuresi(disarida));
                Dene("2 acik    secili ", curl, 5);
                Yaz("3 acik    buyuk ClientHello (node): " + Calistir(a[1], "\"" + a[2] + "\""));
                Yaz("buyuk paket acik, node listede : " + Calistir(a[1], normal));
                Yaz("Discord kurulum adresi: " + Calistir(curl, "-sIL -o NUL -m 15 -w \"%{http_code} %{size_header} %{url_effective}\" \"https://discord.com/api/downloads/distributions/app/installers/latest?channel=stable&platform=win&arch=x64\""));
                int once = olay;
                Dene("4 acik    listede olmayan", disarida, 1);
                Yaz("  listede olmayan icin islem sayisi: " + (olay - once));
                motor.ListeyiAyarla(new Uygulama[0]);
                Dene("5 listeden silindi", curl, 1);
                motor.ListeyiAyarla(new[] { secili });
                Dene("6 geri eklendi    ", curl, 1);
                motor.Durdur();
                Dene("7 kapatildi secili", curl, 1);
                motor.Baslat(klasor); Dene("8 yeniden acildi  ", curl, 1); motor.Durdur();
                // IPv6: ilk deneme hatta kesilir; sonra IPv6 geri çevrilir, curl IPv4'e döner ve engel orada aşılır.
                motor.Baslat(klasor);
                string alti = "-s -o NUL -m 8 -w \"%{http_code} %{remote_ip} %{exitcode}\" --resolve \"discord.com:443:[2606:4700:4700::1111],162.159.135.232\" https://discord.com/";
                for (int i = 1; i < 5; i++) Yaz("9 IPv6 secili " + i + ": " + Calistir(curl, alti));
                Yaz("  listede olmayan: " + Calistir(disarida, alti)); motor.Durdur();
                Yaz("olaylar: " + string.Join(" ", adlar));
                Yaz("example.com kapaliyken: " + Baglan(curl, "example.com"));
            }
            catch (Exception e) { Yaz("HATA " + e); }
            finally { motor.Durdur(); Calistir("sc.exe", "stop WinDivert"); File.WriteAllText(a[0], rapor.ToString()); }
            return 0;
        }
    }
}
