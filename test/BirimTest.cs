// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace Underpass
{
    /// <summary>Yönetici izni ve ağ sürücüsü istemeyen testler. (Şifreli DNS testi internet ister.)</summary>
    static class BirimTest
    {
        static int hata;
        static void Esit(object beklenen, object gelen, string ad)
        {
            bool ok = Equals(beklenen, gelen);
            if (!ok) hata++;
            Console.WriteLine((ok ? "gecti  " : "KALDI  ") + ad + (ok ? "" : "  beklenen=" + beklenen + " gelen=" + gelen));
        }

        static byte[] Cevap(string ad, byte[] ip)
        {
            var m = new List<byte> { 0x12, 0x34, 0x81, 0x80, 0, 1, 0, 1, 0, 0, 0, 0 };
            foreach (string e in ad.Split('.')) { m.Add((byte)e.Length); m.AddRange(Encoding.ASCII.GetBytes(e)); }
            byte tur = (byte)(ip.Length == 4 ? 1 : 28);
            m.AddRange(new byte[] { 0, 0, tur, 0, 1, 0xC0, 0x0C, 0, tur, 0, 1, 0, 0, 0, 60, 0, (byte)ip.Length });
            m.AddRange(ip);
            return m.ToArray();
        }

        static byte[] Acilis(bool tls13)
        {
            var u = new List<byte> { 0, 0, 0, 10, 0, 8, 0, 0, 5 }; u.AddRange(Encoding.ASCII.GetBytes("a.com"));
            if (tls13) u.AddRange(new byte[] { 0, 43, 0, 5, 4, 3, 4, 3, 3 });
            var g = new List<byte> { 3, 3 }; g.AddRange(new byte[32]); g.AddRange(new byte[] { 0, 0, 2, 0x13, 1, 1, 0, 0, (byte)u.Count }); g.AddRange(u);
            var m = new List<byte> { 0x16, 3, 1, 0, (byte)(g.Count + 4), 1, 0, 0, (byte)g.Count }; m.AddRange(g);
            return m.ToArray();
        }

        static byte[] TcpPaketi(bool v6, byte[] veri, uint sira)
        {
            int ip = v6 ? 40 : 20;
            var p = new byte[ip + 20 + veri.Length];
            if (v6) { p[0] = 0x60; p[6] = 6; Paket.Yaz16(p, 4, 20 + veri.Length); }
            else { p[0] = 0x45; p[9] = 6; Paket.Yaz16(p, 2, p.Length); p[4] = p[5] = 0xFF; }
            Paket.Yaz16(p, ip, 50000); Paket.Yaz16(p, ip + 2, 443);
            for (int i = 0; i < 4; i++) p[ip + 4 + i] = (byte)(sira >> (24 - 8 * i));
            p[ip + 12] = 0x50; p[ip + 13] = 0x18;
            Buffer.BlockCopy(veri, 0, p, ip + 20, veri.Length);
            return p;
        }

        static void BolmeTesti(bool v6, int uzunluk, int beklenenAdet, uint sira)
        {
            var veri = new byte[uzunluk]; new Random(1).NextBytes(veri);
            byte[] p = TcpPaketi(v6, veri, sira);
            string ad = (v6 ? "v6 " : "v4 ") + uzunluk + ": ";
            int ip = Paket.IpBoyu(p, p.Length, 6), vb = Paket.TcpVeri(p, p.Length, ip);
            var parcalar = Paket.Bol(p, p.Length, ip, vb);
            var toplam = new List<byte>(); uint bekle = sira; bool sirali = true, boylar = true, psh = true;
            for (int i = 0; i < parcalar.Count; i++)
            {
                byte[] y = parcalar[i];
                uint s = ((uint)y[ip + 4] << 24) | ((uint)y[ip + 5] << 16) | ((uint)y[ip + 6] << 8) | y[ip + 7];
                sirali &= s == bekle; bekle = unchecked(bekle + (uint)(y.Length - vb));
                boylar &= v6 ? Paket.Oku16(y, 4) == y.Length - 40 : Paket.Oku16(y, 2) == y.Length;
                psh &= ((y[ip + 13] & 8) != 0) == (i == parcalar.Count - 1);
                for (int k = vb; k < y.Length; k++) toplam.Add(y[k]);
            }
            Esit(beklenenAdet, parcalar.Count, ad + "parca sayisi");
            Esit(1, parcalar[0].Length - vb, ad + "ilk parca 1 bayt");
            Esit(true, sirali && boylar && psh, ad + "sira no, boy, PSH");
            Esit(Convert.ToBase64String(veri), Convert.ToBase64String(toplam.ToArray()), ad + "birlesince ayni veri");
        }

        /// <summary>Motorun sürücüsüz kısmı: dokunulmadan geçen açılış hatta kesilince adres ve ad işaretlenir.</summary>
        static void KesilmeTesti(byte[] acilis)
        {
            const System.Reflection.BindingFlags G = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            foreach (bool v6 in new[] { false, true })
            {
                string ad = v6 ? "v6 " : "v4 "; int b = v6 ? 40 : 20, veri = b + 20;
                var m = new Motor(); byte[] p = TcpPaketi(v6, acilis, 1000), rst = Paket.Kapat(p, b, true, Paket.Oku32(p, b + 8), 6), gec = Paket.Kapat(p, b, true, Paket.Oku32(p, b + 8) + 300, 6);
                Esit(b + 20 + " True " + (v6 ? 20 : 40) + " True True 6", rst.Length + " " + (Paket.IpBoyu(rst, rst.Length, 6) == b) + " " + Paket.Oku16(rst, v6 ? 4 : 2) + " " + (Motor.Kimlik(p, b, true) == Motor.Kimlik(rst, b, false)) + " " + (Paket.Oku32(rst, b + 4) == Paket.Oku32(p, b + 8)) + " " + Paket.Oku32(rst, b + 8), ad + "kapatma paketi ayni baglantiya doner");
                Func<string, object[], object> cagir = (y, a) => typeof(Motor).GetMethod(y, G).Invoke(m, a);
                Func<bool> adi = () => (bool)cagir("AdiKesilmis", new object[] { TcpPaketi(false, acilis, 1), 40, 40 + acilis.Length });
                Func<string, int> say = f => (int)((dynamic)typeof(Motor).GetField(f, G).GetValue(m)).Count;
                cagir("CevapPaketi", new object[] { IntPtr.Zero, rst, rst.Length, null }); Esit("False 0", adi() + " " + say("kesilenAdlar"), ad + "bizim gondermedigimiz baglantinin kesilmesi sayilmaz");
                cagir("Dokunma", new object[] { p, p.Length, b, veri, new Uygulama() }); Esit(false, adi(), ad + "kesilmeyen acilis engelli sayilmaz");
                cagir("CevapPaketi", new object[] { IntPtr.Zero, gec, gec.Length, null }); Esit("False 0 0", adi() + " " + say("kesilen6") + " " + say("kesilenler"), ad + "sunucu cevap verdikten sonra kapanan engelli sayilmaz");
                cagir("Dokunma", new object[] { p, p.Length, b, veri, new Uygulama() });
                cagir("CevapPaketi", new object[] { IntPtr.Zero, rst, rst.Length, null }); Esit("1 " + (v6 ? "1 0" : "0 1") + " True", say("kesilenAdlar") + " " + say("kesilen6") + " " + say("kesilenler") + " " + adi(), ad + "kesilen acilisin adresi ve adi ogrenilir");
                int gorulen = 0; m.Goruldu += u => Interlocked.Increment(ref gorulen); typeof(Motor).GetField("calisiyor", G).SetValue(m, true);
                var uy = new Uygulama(); cagir("Dokunma", new object[] { p, p.Length, b, veri, uy }); cagir("CevapPaketi", new object[] { IntPtr.Zero, rst, rst.Length, null }); Thread.Sleep(2800); int kesik = gorulen;
                for (int i = 0; i < 3; i++) cagir("Dokunma", new object[] { p, p.Length, b, veri, uy }); Thread.Sleep(2800);
                Esit("0 1", kesik + " " + gorulen, ad + "calistigi yalnizca kesilmeyince ve bir kez bildirilir");
            }
        }

        /// <summary>Yalnız QUIC kullanan uygulama da görülür: UDP kapısının sahibi bulunur ve bir kez bildirilir.</summary>
        static void QuicTesti()
        {
            const System.Reflection.BindingFlags G = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            uint ben = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
            foreach (bool v6 in new[] { false, true })
                using (var s = new System.Net.Sockets.UdpClient(0, v6 ? System.Net.Sockets.AddressFamily.InterNetworkV6 : System.Net.Sockets.AddressFamily.InterNetwork))
                {
                    int kapi = ((IPEndPoint)s.Client.LocalEndPoint).Port, b = v6 ? 40 : 20; string ad = v6 ? "v6 " : "v4 ";
                    Esit(ben, Yerel.UdpSahibi(kapi, v6), ad + "UDP kapisinin sahibi bulunur");
                    var p = new byte[b + 8 + 1200]; p[0] = (byte)(v6 ? 0x60 : 0x45); p[v6 ? 6 : 9] = 17; p[b] = (byte)(kapi >> 8); p[b + 1] = (byte)kapi; p[b + 2] = 1; p[b + 3] = 0xBB; p[b + 8] = 0xC0;
                    if (!v6) { p[16] = 9; p[17] = 9; p[18] = 9; p[19] = 9; }
                    var m = new Motor(); int gorulen = 0; m.Goruldu += u => gorulen++; typeof(Motor).GetField("calisiyor", G).SetValue(m, true);
                    Func<bool> gonder = () => (bool)typeof(Motor).GetMethod("QuicPaketi", G).Invoke(m, new object[] { IntPtr.Zero, p, p.Length, null });
                    var liste = (System.Reflection.FieldInfo)typeof(Motor).GetField("uygulamalar", G);
                    Esit("False 0", gonder() + " " + gorulen, ad + "tikli olmayanin QUIC'i bildirilmez");
                    liste.SetValue(m, new[] { Uygulama.ExedenYap(System.Reflection.Assembly.GetExecutingAssembly().Location) });
                    Esit("False False 1", gonder() + " " + gonder() + " " + gorulen, ad + "QUIC ile baglanan gorulur, bir kez bildirilir, trafigi gecer");
                    if (v6) continue;
                    ((System.Collections.Generic.HashSet<uint>)typeof(Motor).GetField("adresler", G).GetValue(m)).Add(0x09090909); Esit(true, gonder(), "engelli siteye QUIC yine kapali");
                }
        }

        static int Main()
        {
            BolmeTesti(false, 517, 2, 100); BolmeTesti(true, 517, 2, 100);
            BolmeTesti(false, 1460, 3, 0xFFFFFFFF); // sıra numarası başa döner
            BolmeTesti(false, 1900, 3, 0xFFFFFFF0); // Brave'in büyük açılış paketi, ağ kartına toplu verilmiş
            Esit(-1, Paket.IpBoyu(new byte[10], 10, 6), "kisa paket reddedilir");
            Esit(-1, Paket.TcpVeri(new byte[40], 40, 20), "bozuk TCP basligi reddedilir");
            byte[] eski = Acilis(false), yeni = Acilis(true);
            Esit("a.com True a.com False", Paket.SiteAdi(eski, 0, eski.Length) + " " + Paket.EskiTls(eski, 0, eski.Length) + " " + Paket.SiteAdi(yeni, 0, yeni.Length) + " " + Paket.EskiTls(yeni, 0, yeni.Length), "TLS 1.2 ve 1.3 ayirt edilir");
            byte[] asil = TcpPaketi(false, eski, 1000), yem = Paket.Yem(asil, 20, 40, 10);
            Esit("www.w3.org 10 True True", Paket.SiteAdi(yem, 40, yem.Length) + " " + yem[8] + " " + (Paket.Oku16(yem, 2) == yem.Length) + " " + (Paket.Oku32(yem, 24) == Paket.Oku32(asil, 24)), "yem kisa omurlu, ayni baglantidan");
            Esit("19 12 1", Paket.Uzaklik(45) + " " + Paket.Uzaklik(116) + " " + Paket.Uzaklik(254), "uzaklik");
            Esit(false, Paket.EskiTls(yeni, 0, yeni.Length - 5), "yarim ClientHello eski sayilmaz");
            Esit(null, Paket.SiteAdi(new byte[60], 0, 60), "bozuk ClientHello cokertmez");

            KesilmeTesti(eski); QuicTesti();
            Func<string, IPAddress[]> ad4 = x => x.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(IPAddress.Parse).ToArray();
            Func<string, string, string, string> ortak = (x, y, z) => string.Join(" ", Dns.OrtakAdresler(ad4(x), ad4(y), ad4(z)));
            Esit("203.0.113.9 2a01::5", ortak("203.0.113.9 2a01::5", "2a01::5 203.0.113.9", "93.184.216.34"), "iki engelli sitenin ortak adresi engel sayfasidir");
            Esit("|||", ortak("162.159.128.233", "128.116.44.3", "93.184.216.34") + "|" + ortak("203.0.113.9", "203.0.113.9", "203.0.113.9") + "|" + Dns.EngelAdresleriniOgren(x => new IPAddress[0]) + "|" +
                string.Join("", new[] { "0.0.0.0", "127.0.0.1", "10.0.0.1", "192.168.1.1", "172.20.0.1", "169.254.1.1", "100.64.0.1", "::1", "fe80::1", "fd00::1" }.Select(x => ortak(x, x, "93.184.216.34"))), "gercek adres, giris sayfasi, baglantisizlik ve ev ici adres engel sayilmaz");
            byte[] baska = Cevap("discord.com", IPAddress.Parse("203.0.113.9").GetAddressBytes()); bool once = Dns.SahteMi(baska);
            Func<string, IPAddress[]> sahteSor = x => ad4(x == "example.com" ? "93.184.216.34" : "203.0.113.9");
            Esit("False True True False", once + " " + Dns.EngelAdresleriniOgren(sahteSor) + " " + Dns.SahteMi(baska) + " " + Dns.EngelAdresleriniOgren(sahteSor), "baska saglayicinin engel adresi ogrenilir");

            byte[] v4 = IPAddress.Parse("195.175.254.2").GetAddressBytes(), v6 = IPAddress.Parse("2a01:358:4014:a00::3").GetAddressBytes();
            Esit(true, Dns.SahteMi(Cevap("discord.com", v4)), "sahte IPv4 cevabi taninir");
            Esit(true, Dns.SahteMi(Cevap("discord.com", v6)), "sahte IPv6 cevabi taninir");
            Esit(false, Dns.SahteMi(Cevap("discord.com", new byte[] { 162, 159, 128, 233 })), "gercek cevaba dokunulmaz");
            byte[] tam = Cevap("discord.com", v4); bool coktu = false;
            var rnd = new Random(7);
            try
            {
                for (int n = 0; n <= tam.Length; n++) { var k = new byte[n]; Buffer.BlockCopy(tam, 0, k, 0, n); Dns.SahteMi(k); }
                for (int i = 0; i < 200000; i++) { var k = (byte[])tam.Clone(); for (int j = 0; j < 3; j++) k[rnd.Next(k.Length)] = (byte)rnd.Next(256); Dns.SahteMi(k); }
            }
            catch (Exception e) { coktu = true; Console.WriteLine(e); }
            Esit(false, coktu, "bozuk DNS cevaplari cokertmez (200 bin deneme)");

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            byte[] d = Dns.DogrusunuSor(tam);
            Esit(true, d != null && d[0] == 0x12 && d[1] == 0x34 && !Dns.SahteMi(d) && Paket.Oku16(d, 6) > 0, "sifreli DNS gercek adresi getirir (" + sw.ElapsedMilliseconds + " ms)");
            d = Dns.DogrusunuSor(Cevap("discord.com", v6));
            Esit(true, d != null && d[0] == 0x12 && Paket.Oku16(d, 6) == 0 && Dns.SoruAdi(d) == "discord.com", "IPv6 sorusu bos cevaplanir");
            Esit("discord.com", Dns.SoruAdi(Cevap("DisCord.com", v4)), "soru adi");
            byte[] kp = TcpPaketi(false, new byte[] { 1, 2, 3 }, 100); kp[12] = 10; kp[16] = 20;
            byte[] ks = Paket.Kapat(kp, 20, true, 7, 103);
            Esit("20 10 443 50000 7 103", ks[12] + " " + ks[16] + " " + Paket.Oku16(ks, 20) + " " + Paket.Oku16(ks, 22) + " " + Paket.Oku32(ks, 24) + " " + Paket.Oku32(ks, 28), "kapatma paketi programa doner");

            var disc = Ayarlar.Varsayilan().Uygulamalar[0]; string yerel = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Esit(true, disc.Kapsar(yerel + @"\discord\app-1.0.9\Discord.exe"), "Discord klasoru");
            Esit(false, disc.Kapsar(yerel + @"\DiscordSahte\x.exe"), "benzer adli klasor kapsanmaz");
            Esit(true, disc.Kapsar(@"D:\Inenler\DiscordSetup (1).exe"), "indirilen kurulum dosyasi");
            var sur = Uygulama.ExedenYap(@"C:\Oyun\app-1.0.9\oyun.exe");
            Esit(@"C:\Oyun\app-*\oyun.exe", sur.Yollar[0], "surumlu klasor * olur");
            Esit("True False False", sur.Kapsar(@"C:\Oyun\app-2.0\oyun.exe") + " " + sur.Kapsar(@"C:\Oyun\app-2.0\baska.exe") + " " + sur.Kapsar(@"C:\Oyun\app-2.0\alt\oyun.exe"), "guncelleme taninir, komsu programlar kapsanmaz");
            Esit(@"C:\Inenler\*\arac.exe", Uygulama.ExedenYap(@"C:\Inenler\1.2-arac\arac.exe").Yollar[0], "sayili klasor");
            Esit(true, Uygulama.GenisKlasor(yerel + "\\Programs") && Uygulama.GenisKlasor(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads"), "Programs ve Downloads reddedilir");
            Esit(@"C:\Oyun\oyun.exe", Uygulama.ExedenYap(@"C:\Oyun\oyun.exe").Yollar[0], "duz exe kendisi eklenir");
            Esit(true, Uygulama.GenisKlasor(@"C:\") && Uygulama.GenisKlasor(@"C:\Program Files") && Uygulama.GenisKlasor(@"C:\Users") && Uygulama.GenisKlasor(@"C:\Windows\System32"), "cok genis klasorler reddedilir");
            Esit(false, Uygulama.GenisKlasor(@"C:\Program Files\Oyun"), "normal klasor kabul edilir");
            Esit(true, Uygulama.GenisKlasor(@"C:\Program Files\WindowsApps"), "WindowsApps'in tamami reddedilir");
            var mag = Kesif.Magaza("WhatsApp", "5319275A.WhatsAppDesktop_cv1g1gvanyjgm!App", @"C:\Program Files\WindowsApps\5319275A.WhatsAppDesktop_2.2649.103.0_x64__cv1g1gvanyjgm").Uygulama;
            Esit(@"C:\Program Files\WindowsApps\5319275A.WhatsAppDesktop_*_cv1g1gvanyjgm\", mag.Yollar[0], "Store uygulamasi surumsuz saklanir");
            Esit(true, mag.Kapsar(@"C:\Program Files\WindowsApps\5319275A.WhatsAppDesktop_3.1.0.0_x64__cv1g1gvanyjgm\alt\WhatsApp.exe"), "Store guncellemesinden sonra da taninir");
            Esit(false, mag.Kapsar(@"C:\Program Files\WindowsApps\Baska_1.0.0.0_x64__cv1g1gvanyjgm\WhatsApp.exe") || mag.Kapsar(@"D:\C:\Program Files\WindowsApps\5319275A.WhatsAppDesktop_1_cv1g1gvanyjgm\a.exe"), "baska paket kapsanmaz");
            Esit(null, Kesif.Magaza("Hesap Makinesi", "Microsoft.WindowsCalculator_8wekyb3d8bbwe!App", @"C:\Program Files\WindowsApps\Microsoft.WindowsCalculator_11.0.0.0_x64__8wekyb3d8bbwe"), "Windows araclari listelenmez");
            foreach (string h in new[] { "https://nodejs.org/", "steam://rungameid/1", Environment.SystemDirectory + "\\cmd.exe", @"C:\yok\yok.exe", null }) Esit(null, Kesif.Masaustu("x", h), "liste disi: " + (h ?? "bos"));
            var kesifSuresi = System.Diagnostics.Stopwatch.StartNew(); var bl = new System.Collections.Generic.List<Bulunan>(); var th = new System.Threading.Thread(() => bl = Kesif.Tara()); th.SetApartmentState(System.Threading.ApartmentState.STA); th.Start(); th.Join();
            Console.WriteLine("       bulunan " + bl.Count + " uygulama, " + kesifSuresi.ElapsedMilliseconds + " ms"); foreach (var x in bl) Console.WriteLine("         " + x.Uygulama.Ad + "  ->  " + x.Uygulama.Yollar[0]);
            foreach (var u in Ayarlar.Varsayilan().Uygulamalar) Console.WriteLine("       liste: " + (u.Aktif ? "[x] " : "[ ] ") + u.Ad + "  " + u.Yollar[0]);

            var a = Ayarlar.Varsayilan(); a.Uygulamalar.Add(Uygulama.KlasordenYap(@"C:\Oyunlar\Şahin Ğ")); a.Acik = false;
            var b = Ayarlar.Coz(a.Metin());
            Esit("False " + a.Uygulamalar.Count + @" C:\Oyunlar\Şahin Ğ\", b.Acik + " " + b.Uygulamalar.Count + " " + b.Uygulamalar[b.Uygulamalar.Count - 1].Yollar[0], "ayar kaydet / oku");
            foreach (string bozuk in new[] { "{bozuk", "", null, "[]", "{}", "5" }) Esit(null, Ayarlar.Coz(bozuk), "bozuk ayar: " + (bozuk ?? "bos"));
            Esit(1, Ayarlar.Coz("{\"Uygulamalar\":[null,{\"Ad\":\"\"},{\"Ad\":\"x\",\"Yollar\":[\"C:\\\\*\\\\*\\\\*\\\\*a.exe\"]},{\"Ad\":\"y\",\"Yollar\":[\"C:\\\\y.exe\"]}]}").Uygulamalar.Count, "bozuk ve cok yildizli kayitlar atilir");
            var stm = Uygulama.ExedenYap(@"C:\Program Files (x86)\Steam\steam.exe");
            Esit(true, stm.Kapsar(@"C:\Program Files (x86)\Steam\bin\cef\cef.win64\steamwebhelper.exe") && !stm.Kapsar(@"C:\Program Files (x86)\Steam\steamapps\common\Oyun\oyun.exe"), "Steam'in tarayicisi kapsanir, oyunlari kapsanmaz");
            Esit(true, disc.Kapsar(@"C:\Users\baskasi\AppData\Local\Discord\app-1.0.1\Discord.exe"), "Discord baska hesapta da taninir");
            // DNS sorusu ve cevabı aynı kimliği verir; başka kapı, numara ya da sunucu vermez
            Func<byte, byte, byte, bool, byte[]> dnsp = (son, kapi, no, giden) => { var q = new byte[40]; q[0] = 0x45; q[9] = 17; int k = giden ? 16 : 12; q[k] = 8; q[k + 3] = son; q[giden ? 21 : 23] = kapi; q[giden ? 23 : 21] = 53; q[29] = no; return q; };
            string ks1 = Motor.SoruAnahtari(dnsp(1, 7, 9, true), 40, true);
            Esit(ks1, Motor.SoruAnahtari(dnsp(1, 7, 9, false), 40, false), "DNS cevabi sorusuyla eslesir");
            Esit(false, new[] { dnsp(2, 7, 9, false), dnsp(1, 8, 9, false), dnsp(1, 7, 8, false) }.Any(q => Motor.SoruAnahtari(q, 40, false) == ks1), "sorulmamis DNS cevabi eslesmez");
            // yardımcı exe: başlatan ve yer birlikte uymalı
            var tor = new[] { new Uygulama { Ad = "T", Yollar = { @"C:\X\T\t.exe" } }, new Uygulama { Ad = "Steam", Yollar = { @"C:\X\Steam\steam.exe" } }, new Uygulama { Ad = "Y", Yollar = { @"C:\Oyunlar\Yaris\Yaris.exe" } }, new Uygulama { Ad = "G", Yollar = { @"C:\GOG Galaxy\GalaxyClient.exe" } } };
            Func<string, string, bool> yard = (exe, bas) => Uygulama.Bul(tor, exe, () => bas) != null;
            Esit(true, yard(@"C:\X\T\helper\helper.exe", @"C:\X\T\t.exe"), "uygulamanin kendi yardimcisi kapsanir");
            Esit(false, yard(@"C:\X\T\helper\helper.exe", @"C:\Windows\explorer.exe") || yard(@"C:\X\baska.exe", @"C:\X\T\t.exe") || yard(@"C:\X\T\a\b\c\d\e.exe", @"C:\X\T\t.exe"), "baskasinin actigi, disaridaki ve derindeki exe kapsanmaz");
            Esit(false, yard(@"C:\X\Steam\steamapps\oyun.exe", @"C:\X\Steam\steam.exe") || yard(@"D:\Oyun\oyun.exe", @"C:\X\Steam\steam.exe") || yard(@"C:\t\a.exe", null), "Steam'in actigi oyun kapsanmaz");
            Esit("True False False False", yard(@"C:\Oyunlar\Yaris\Yaris\Binaries\Win64\Yaris-Win64-Shipping.exe", @"C:\Oyunlar\Yaris\Yaris.exe") + " " + yard(@"C:\Oyunlar\Yaris\a\b\c\d\x.exe", @"C:\Oyunlar\Yaris\Yaris.exe") + " " + yard(@"C:\GOG Galaxy\Games\Oyun\oyun.exe", @"C:\GOG Galaxy\GalaxyClient.exe") + " " + yard(@"C:\Oyunlar\Baska\baska.exe", @"C:\Oyunlar\Yaris\Yaris.exe"), "oyunun derindeki asil exe'si kapsanir, magazanin oyunlari kapsanmaz");
            string opk = Path.Combine(Path.GetTempPath(), "up-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(opk); File.WriteAllText(opk + "\\opera.exe", ""); File.WriteAllText(opk + "\\launcher.exe", "");
            Esit(opk + "\\opera.exe", Uygulama.ExedenYap(opk + "\\launcher.exe").Yollar[0], "Opera acicisi tarayicinin kendisine cevrilir"); Directory.Delete(opk, true);
            // Epic ve Denetim Masası
            var epc = Uygulama.ExedenYap(@"C:\Program Files (x86)\Epic Games\Launcher\Portal\Binaries\Win64\EpicGamesLauncher.exe");
            Esit(true, epc.Kapsar(@"C:\Program Files (x86)\Epic Games\Launcher\Engine\Binaries\Win64\EpicWebHelper.exe") && !epc.Kapsar(@"C:\Program Files (x86)\Epic Games\Oyun\oyun.exe"), "Epic'in yardimcisi kapsanir, oyunlari kapsanmaz");
            string kur = Path.Combine(Path.GetTempPath(), "up-" + Guid.NewGuid().ToString("N"), "Oyun"); Directory.CreateDirectory(kur + "\\Bin\\Win64"); File.WriteAllText(kur + "\\uninstall.exe", "");
            Esit(null, Kesif.Kurulu("Oyun", kur, null), "yalnizca kaldiricisi olan klasor uygulama sayilmaz"); File.WriteAllText(kur + "\\Bin\\Win64\\oyun.exe", "");
            var kb = Kesif.Kurulu("Oyun 1.2.3 (x64)", "\"" + kur + "\"", "\"" + kur + "\\Bin\\Win64\\oyun.exe\",0"); Esit("Oyun " + kur + "\\ False True", kb.Uygulama.Ad + " " + kb.Uygulama.Yollar[0] + " " + kb.Uygulama.Aktif + " " + (kb.Simge != null), "Denetim Masasi kaydi klasoruyle gelir, kapali baslar");
            Esit(@"Left 4 Dead 2", Kesif.Kurulu("Left 4 Dead 2", kur, "").Uygulama.Ad, "addaki sayi silinmez");
            File.WriteAllText(kur + "\\Bin\\Win64\\OyunInstaller.exe", "buyuk dosya"); Esit(kur + "\\Bin\\Win64\\oyun.exe", Kesif.Kurulu("Oyun", kur, "").Simge, "kaydinda simge olmayanin (Discord) logosu exe'sinden, kurucudan degil");
            int sorus = 0, gelen = 0; var bitti = new System.Threading.ManualResetEvent(false); Kesif.Baslat(x => { }, (ad, g) => { gelen++; bitti.Set(); }, () => ++sorus == 1 ? new[] { kur + "\\yok.exe" } : new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe") });
            bitti.WaitOne(20000); Esit("2 1", sorus + " " + gelen, "gelmeyen logo biraz sonra yeniden istenir");
            string dfl = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"); Esit("True True", (Kesif.ExeSimgesi(dfl, 64) != null) + " " + (Kesif.ExeSimgesi(kur + "\\uninstall.exe", 64) == null), "logo dogrudan exe'den de okunur, bozuk exe'de program dusmez");
            Esit(true, Kesif.Ayni(kb, new Bulunan { Uygulama = Uygulama.ExedenYap(kur + "\\Bin\\Win64\\oyun.exe"), Exe = kur + "\\Bin\\Win64\\oyun.exe" }), "ayni program iki kez listelenmez");
            foreach (string yr in new[] { "\\\\sunucu\\pay", "C:\\", @"C:\Program Files", @"C:\Windows\System32", "", null, "bozuk:|", @"C:\yok-" + "boyle" }) Esit(null, Kesif.Kurulu("X", yr, yr), "uygunsuz kurulum yeri atilir: " + yr);
            foreach (string an in new[] { "Microsoft Visual C++ 2022 Redistributable (x64)", "NVIDIA Grafik Sürücüsü 610", "Python 3.12", " ", null }) Esit(null, Kesif.Kurulu(an, kur, null), "uygulama olmayan atilir: " + an);
            Directory.Delete(Path.GetDirectoryName(kur), true);
            Esit("EpicGames-Sugar,EpicGames-a56b,EpicGames-Tek,Steam App 578080,,,", string.Join(",", new[] { "com.epicgames.launcher://apps/97:53:Sugar?action=launch&silent=true", "com.epicgames.launcher://apps/65%3Ab4%3Aa56b?action=launch", "com.epicgames.launcher://apps/Tek", "steam://rungameid/578080", "https://ornek.test/apps/x", @"com.epicgames.launcher://apps/a:..\\b", null }.Select(x => Kesif.KayitAdi(x))), "oyun kisayolu kurulum kaydina cevrilir");
            string ksy = Path.Combine(Path.GetTempPath(), "up-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(ksy); File.WriteAllText(ksy + "\\o.url", "[InternetShortcut]\r\nURL=steam://rungameid/1\r\n");
            Esit("steam://rungameid/1 True", Kesif.KisayolHedefi(ksy + "\\o.url") + " " + (Kesif.KisayolHedefi(ksy + "\\yok.lnk") == null), "kisayolun hedefi okunur");
            dynamic wsh = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")); dynamic lnk = wsh.CreateShortcut(ksy + "\\a.lnk"); lnk.TargetPath = Environment.SystemDirectory + "\\notepad.exe"; lnk.Save();
            Esit((Environment.SystemDirectory + "\\notepad.exe").ToLowerInvariant(), (Kesif.KisayolHedefi(ksy + "\\a.lnk") ?? "").ToLowerInvariant(), "exe kisayolunun hedefi okunur"); Directory.Delete(ksy, true);
            foreach (string mk in Directory.GetFiles(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)).Where(x => x.EndsWith(".url") || x.EndsWith(".lnk"))) { var mo = Kesif.MagazaOyunu(Kesif.KisayolHedefi(mk)); if (mo != null) Console.WriteLine("       masaustu kisayolu: " + Path.GetFileName(mk) + " -> " + mo.Uygulama.Yollar[0]); }
            // Windows 7 yolu: uygulama listesi klasörü yokmuş gibi yalnızca Başlat menüsü kısayolları
            var w7 = new System.Collections.Generic.Dictionary<string, Bulunan>(StringComparer.OrdinalIgnoreCase); Kesif.BaslatMenusu(w7);
            Console.WriteLine("       Windows 7 yolu: " + string.Join(", ", w7.Values.Select(x => x.Uygulama.Ad).OrderBy(x => x)));
            Esit(true, w7.Count > 3 && w7.Values.All(x => File.Exists(x.Simge) && x.Uygulama.Kapsar(x.Exe)), "Baslat menusu kisayollari okunur");
            // sertifikadaki adres (Windows 8.1 ve oncesi)
            byte[] san = { 0x30, 0x0F, 0x82, 0x01, 0x61, 0x87, 0x04, 1, 1, 1, 1, 0x87, 0x04, 1, 0, 0, 1 };
            Esit("True True False False", string.Join(" ", new[] { "1.1.1.1", "1.0.0.1", "1.1.1.2", "97.135.4.1" }.Select(x => Dns.AdresYazili(san, System.Net.IPAddress.Parse(x).GetAddressBytes()))), "sertifikada yazili adres");
            Esit(false, Enumerable.Range(0, san.Length).Any(n => Dns.AdresYazili(san.Take(n).ToArray(), new byte[] { 1, 0, 0, 1 })), "kesik sertifika bolumu kabul edilmez");
            Esit("True False False", Dns.SertifikaUygun(null, System.Net.Security.SslPolicyErrors.None, "1.1.1.1") + " " + Dns.SertifikaUygun(null, System.Net.Security.SslPolicyErrors.RemoteCertificateNameMismatch, "1.1.1.1") + " " + Dns.SertifikaUygun(null, System.Net.Security.SslPolicyErrors.RemoteCertificateChainErrors, "1.1.1.1"), "baska sertifika hatasi bagislanmaz");
            // diller
            foreach (string k in Dil.Anahtarlar) for (int i = 0; i < Dil.Kodlar.Length; i++) { Dil.Sec(Dil.Kodlar[i]); if (string.IsNullOrWhiteSpace(Dil.M(k)) || Dil.M(k, "x") != Dil.M(k).Replace("{0}", "x")) { hata++; Console.WriteLine("KALDI  metin " + k + " " + Dil.Kod); } }
            Esit("de en tr en fa vi", string.Join(" ", new[] { Dil.Sira(null, "de"), Dil.Sira(null, "ja"), Dil.Sira("tr", "de"), Dil.Sira("xx", "sv"), Dil.Sira(null, "fa"), Dil.Sira(null, "vi") }.Select(i => Dil.Kodlar[i])), "sistem dili gelir, bilinmeyende Ingilizce"); Dil.Sec("tr");
            // bagis adresleri
            var bg = Bagis.Coz("{\"Sayfa\":\"https://ornek.test/b\",\"Tutarlar\":{\"5\":\"https://ornek.test/pl_5\",\"10\":\"\",\"20\":\"http://ornek.test/x\"}}");
            Esit("https://ornek.test/pl_5 https://ornek.test/b https://ornek.test/b https://ornek.test/b", string.Join(" ", new[] { "5", "10", "20", "500" }.Select(bg.Adres)), "tutarin baglantisi, yoksa sayfa acilir");
            foreach (string kotu in new[] { "", "http://ornek.test", "file:///C:/x.exe", "calc.exe" }) Esit(false, Bagis.Coz("{\"Sayfa\":\"" + kotu + "\"}").Var, "https olmayan bagis adresi kullanilmaz: " + kotu);
            Esit("https://ornek.test/%22%20/x", Bagis.Coz("{\"Sayfa\":\"https://ornek.test/\\\" /x\"}").Sayfa, "adresteki tirnak komuta karisamaz");
            var ga = Ayarlar.Varsayilan(); ga.SonDestek = "2026-12-30"; Esit("2026-12-30", Ayarlar.Coz(ga.Metin()).SonDestek, "destek ekraninin gunu saklanir");
            Console.WriteLine(hata == 0 ? "TAMAM" : hata + " TEST KALDI");
            return hata;
        }
    }
}
