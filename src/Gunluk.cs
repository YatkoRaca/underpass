// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace Underpass
{
    /// <summary>
    /// Ayarlar'dan açılan sorun günlüğü. Kapalıyken hiçbir şey yazılmaz ve denenmez. Dosya İngilizcedir ve üstüne eklenerek büyür.
    /// Site adları ve adresleri günlüğe girmez; her site "site 1, site 2" diye sıra numarasıyla ve engelli olup olmadığıyla geçer.
    /// Windows kullanıcı adı ve bilgisayarın dışarıdan görünen adresi de yazılmaz: dosya herkese açık bir sayfaya konabilir.
    /// </summary>
    static class Gunluk
    {
        public const string DosyaAdi = "Underpass-log.txt";
        const int EnCok = 10 * 1024 * 1024, Kalan = 5 * 1024 * 1024; // dolunca en eski yarısı atılır
        class Bag { public int No, An; }

        static readonly object kilit = new object(); // dosya ve oturum
        static readonly ConcurrentQueue<string> kuyruk = new ConcurrentQueue<string>();
        static readonly AutoResetEvent uyar = new AutoResetEvent(false);
        static readonly Dictionary<string, string> sonlar = new Dictionary<string, string>();
        static readonly Dictionary<string, int> sayac = new Dictionary<string, int>(), siteler = new Dictionary<string, int>();
        static readonly Dictionary<string, Bag> baglar = new Dictionary<string, Bag>();
        static volatile List<Uygulama> uygulamalar = new List<Uygulama>();
        static FileStream dosya;
        static volatile object oturum; // null: günlük kapalı
        const string Tarayici = @"^(chrome|brave|msedge|firefox|opera|vivaldi|browser|chromium)\.exe$";
        const string Araya = "(?i)goodbye|zapret|winws|windivert|vpn|wireguard|wintun|warp|tap0|adguard|proxy|avast|avg|aswt|kaspersky|^avp|klif|ekrn|eset|epfw|bitdefender|bdservice|mcafee|mfe|norton|symantec|nortonsvc|avira|sophos|panda|malwarebytes|mbam|drweb|360|comodo|gdata|fsecure|f-secure|netfilter|nfsdk|proxifier|opera";

        const string WindowsKendi = "(?i)^(WarpJITSvc|WinHttpAutoProxySvc|ndproxy|nsiproxy|RasAgileVpn|rhproxy|WindowsTrustedRTProxy)=";

        public static bool Acik { get { return oturum != null; } }
        /// <summary>Yazılan dosya; henüz açılmadıysa null.</summary>
        public static string Yol { get; private set; }
        public static volatile bool MotorAcik;

        // ---- Programın çağırdıkları. Günlük kapalıyken hemen dönerler. ----

        public static void Yaz(string s)
        {
            if (oturum == null) return;
            kuyruk.Enqueue(DateTime.Now.ToString("HH:mm:ss.fff ", System.Globalization.CultureInfo.InvariantCulture) + Gizle(s)); uyar.Set();
        }

        /// <summary>Kullanıcı klasörünün adı yazılmaz, satır tek satır kalır.</summary>
        internal static string Gizle(string s)
        {
            s = Regex.Replace(s, @"(?i)([\\/]Users[\\/])[^\\/""]+", "$1*").Replace("\r", " ").Replace("\n", " ");
            foreach (string ad in new[] { Environment.UserName, Environment.MachineName })
                if (ad.Length > 2) s = Regex.Replace(s, @"(?i)(?<![\p{L}\p{N}])" + Regex.Escape(ad) + @"(?![\p{L}\p{N}])", "*");
            return s;
        }

        /// <summary>Aynı anahtar için metin değişmedikçe yinelenmez.</summary>
        public static void Degisince(string anahtar, string s)
        {
            if (oturum == null) return;
            string eski;
            lock (sonlar) { if (sonlar.TryGetValue(anahtar, out eski) && eski == s) return; sonlar[anahtar] = s; }
            Yaz(anahtar + ": " + s);
        }

        public static void Say(string ad)
        {
            if (oturum == null) return;
            lock (sayac) { int n; sayac.TryGetValue(ad, out n); sayac[ad] = n + 1; }
        }

        public static void Hata(string yer, Exception e)
        {
            if (oturum == null) return;
            Degisince("ERROR " + yer, e.GetType().Name + " 0x" + e.HResult.ToString("X8") + ": " + e.Message + " @ " + ((e.StackTrace ?? "").Split('\n')[0]).Trim());
        }

        public static void Liste(IEnumerable<Uygulama> liste)
        {
            var l = liste.Select(x => x.Kopya()).ToList(); uygulamalar = l; // günlük sonradan açılınca da bilinsin
            if (oturum != null) ListeYaz();
        }

        static void ListeYaz()
        {
            Degisince("selected apps", string.Join("; ", uygulamalar.Where(x => x.Aktif).Select(x => x.Ad + " [" + string.Join(" | ", x.Yollar) + "]")));
        }

        /// <summary>Bir programın açtığı güvenli bağlantı.</summary>
        public static void Acilis(byte[] p, int boy, int ip, int veri, uint pid, string yol, Uygulama u, string sonuc)
        {
            if (oturum == null) return;
            string ad = Paket.SiteAdi(p, veri, boy), adres = Motor.Kimlik(p, ip, true); int no;
            string kim = ad ?? adres.Substring(0, adres.IndexOf('/'));
            lock (siteler)
            {
                if (siteler.Count > 20000) siteler.Clear();
                if (!siteler.TryGetValue(kim, out no)) siteler[kim] = no = siteler.Count + 1;
                if (baglar.Count > 4096) baglar.Clear();
                baglar[adres] = new Bag { No = no, An = Environment.TickCount };
            }
            string exe = yol == null ? "OWNER NOT FOUND (pid " + pid + ")" : yol.Substring(yol.LastIndexOf('\\') + 1); // uygulama adı da olabilir, dosya adında geçmeyen harf taşıyabilir
            Say("connections: " + exe + (u == null ? "" : " (selected: " + u.Ad + ")") + " -> " + sonuc);
            if (u != null || yol == null || Izlenen(exe)) Yaz("CONNECTION " + exe + (u == null ? " (not selected)" : " (selected: " + u.Ad + ")") + " IPv" + (p[0] >> 4) + " site " + no + (ad == null ? " (name not in this packet)" : "") + ", " + (boy - veri) + " bytes" + (Paket.EskiTls(p, veri, boy) ? ", TLS 1.2" : "") + " -> " + sonuc);
        }

        /// <summary>UDP üzerinden açılan bağlantı. Siteye dair hiçbir şey yazılmaz.</summary>
        public static void Quic(bool v6, string yol, Uygulama u, bool kapat)
        {
            if (oturum == null) return;
            string s = (yol == null ? "OWNER NOT FOUND" : Path.GetFileName(yol)) + (u == null ? " (not selected)" : " (selected: " + u.Ad + ")") + " IPv" + (v6 ? 6 : 4) + " -> " + (kapat ? "blocked site, QUIC closed so the app falls back to TCP" : "passed");
            Say("QUIC: " + s); if (u != null) Yaz("QUIC " + s);
        }

        public static void Kesilme(byte[] p, int ip, string sonuc)
        {
            if (oturum == null) return;
            Bag b; lock (siteler) if (!baglar.TryGetValue(Motor.Kimlik(p, ip, false), out b)) return;
            int ms = unchecked(Environment.TickCount - b.An);
            if (ms < 10000) Yaz("RESET site " + b.No + " IPv" + (p[0] >> 4) + " after " + ms + " ms, distance " + Paket.Uzaklik(p[p[0] >> 4 == 6 ? 7 : 8]) + " hops -> " + sonuc);
        }

        // ---- Açma, kapama ----

        /// <summary>Günlüğü açar. Dosya varsa sonuna eklenir. Hiçbir yere yazılamıyorsa hata verir.</summary>
        public static void Ac()
        {
            lock (kilit)
            {
                if (oturum != null) return;
                // Önce programın klasörü: masaüstü, yönetici şifresini başkası girdiyse o kişinin masaüstüdür.
                Exception son = null;
                foreach (string k in new[] { AppDomain.CurrentDomain.BaseDirectory, Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) })
                    try { string y = Path.Combine(k, DosyaAdi); dosya = DosyaAc(y); Yol = y; break; }
                    catch (Exception e) { if (!(e is IOException || e is UnauthorizedAccessException || e is Win32Hatasi || e is ArgumentException)) throw; son = e; }
                if (dosya == null) throw new IOException(son.Message, son);
                lock (sonlar) sonlar.Clear();
                lock (sayac) sayac.Clear();
                lock (siteler) { siteler.Clear(); baglar.Clear(); }
                string cop; while (kuyruk.TryDequeue(out cop)) { }
                var bu = new object(); oturum = bu;
                new Thread(() => { while (oturum == bu) { uyar.WaitOne(1000); Bosalt(); } }) { IsBackground = true }.Start();
                Yaz("======== Underpass " + typeof(Gunluk).Assembly.GetName().Version.ToString(3) + ", log opened " + DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + ", UTC" + DateTimeOffset.Now.ToString("zzz", System.Globalization.CultureInfo.InvariantCulture) + " ========");
                Yaz("This file never contains the sites you visit, passwords or the Windows user name. It does contain app names. The only addresses in it are the ones Underpass tests itself.");
                new Thread(() => Izle(bu)) { IsBackground = true, Priority = ThreadPriority.BelowNormal }.Start();
            }
        }

        /// <summary>Günlüğü kapatır. Dosya olduğu yerde kalır.</summary>
        public static void Kapat(string neden)
        {
            lock (kilit)
            {
                if (oturum == null) return;
                lock (sayac) foreach (var s in sayac.OrderBy(x => x.Key)) Yaz("TOTAL " + s.Key + " = " + s.Value);
                Yaz("======== log closed: " + neden + " ========");
                oturum = null; uyar.Set();
                Bosalt();
                try { dosya.Dispose(); } catch (IOException) { }
                dosya = null;
            }
        }

        /// <summary>Program beklenmedik biçimde kapanırken son satırlar da dosyaya insin.</summary>
        public static void Coktu(Exception e) { Yaz("CRASH " + e); Bosalt(); }

        static void Bosalt()
        {
            lock (kilit)
            {
                if (dosya == null) return;
                try
                {
                    string s; var b = new StringBuilder();
                    while (kuyruk.TryDequeue(out s)) b.Append(s).Append("\r\n");
                    if (b.Length == 0) return;
                    byte[] v = Encoding.UTF8.GetBytes(b.ToString());
                    dosya.Write(v, 0, v.Length); dosya.Flush();
                    if (dosya.Length > EnCok) Kirp(dosya, Kalan);
                }
                catch (Exception e) { if (!(e is IOException || e is UnauthorizedAccessException)) throw; } // disk dolmuş olabilir; program etkilenmez
            }
        }

        /// <summary>Dosyanın yalnızca son kısmını bırakır, ilk satırı yarım kalmaz.</summary>
        internal static void Kirp(FileStream f, int kalan)
        {
            var v = new byte[kalan]; f.Position = f.Length - kalan;
            int n = 0, o; while (n < kalan && (o = f.Read(v, n, kalan - n)) > 0) n += o;
            int bas = Array.IndexOf(v, (byte)'\n', 0, n) + 1;
            f.SetLength(0); f.Write(v, bas, n - bas); f.Flush();
        }

        class Win32Hatasi : System.ComponentModel.Win32Exception { public Win32Hatasi(int e) : base(e) { } }

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern SafeFileHandle CreateFileW(string ad, uint erisim, uint paylasim, IntPtr guvenlik, uint nasil, uint bayrak, IntPtr sablon);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GetFileInformationByHandle(SafeFileHandle h, [Out] uint[] bilgi);
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern uint GetFinalPathNameByHandleW(SafeFileHandle h, StringBuilder ad, uint boy, uint bayrak);

        /// <summary>
        /// Program yönetici izniyle yazar, klasör ise kullanıcınındır. İzinsiz bir program bu adla korumalı bir dosyaya bağlantı koyup oraya
        /// yazdıramasın: bağlantı izlenmez, birden çok adı olan ya da başka yere çıkan dosya açılmaz.
        /// </summary>
        internal static FileStream DosyaAc(string yol)
        {
            yol = Path.GetFullPath(yol);
            const uint OKU_YAZ = 0xC0000000, OKUMA_PAYLAS = 1, HEP_AC = 4, BAGLANTIYI_IZLEME = 0x00200000, OLAGAN = 0x80;
            var h = CreateFileW(yol, OKU_YAZ, OKUMA_PAYLAS, IntPtr.Zero, HEP_AC, BAGLANTIYI_IZLEME | OLAGAN, IntPtr.Zero);
            if (h.IsInvalid) throw new Win32Hatasi(Marshal.GetLastWin32Error());
            try
            {
                var b = new uint[13];
                if (!GetFileInformationByHandle(h, b)) throw new Win32Hatasi(Marshal.GetLastWin32Error());
                string asil = SonYol(h);
                const uint BAGLANTI_YA_DA_KLASOR = 0x400 | 0x10;
                if ((b[0] & BAGLANTI_YA_DA_KLASOR) != 0 || b[10] != 1 || asil == null || !AyniYol(asil, yol)) throw new IOException(yol);
                var f = new FileStream(h, FileAccess.ReadWrite, 4096, false);
                f.Seek(0, SeekOrigin.End);
                return f;
            }
            catch { h.Dispose(); throw; }
        }

        /// <summary>Açık dosyanın bağlantılar çözülmüş gerçek yolu; dosya sistemi söyleyemiyorsa null.</summary>
        internal static string SonYol(SafeFileHandle h)
        {
            var ad = new StringBuilder(1024); uint n = GetFinalPathNameByHandleW(h, ad, 1024, 0);
            if (n == 0 || n >= 1024) return null;
            string s = ad.ToString();
            return s.StartsWith(@"\\?\UNC\") ? @"\\" + s.Substring(8) : s.StartsWith(@"\\?\") ? s.Substring(4) : s;
        }

        /// <summary>Kısa yazılmış (PROGRA~1) yol açılmış haliyle karşılaştırılır.</summary>
        static bool AyniYol(string asil, string yol)
        {
            var uzun = new StringBuilder(1024);
            string y = GetLongPathNameW(yol, uzun, 1024) > 0 ? uzun.ToString() : yol;
            return asil.Equals(y, StringComparison.OrdinalIgnoreCase);
        }
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern uint GetLongPathNameW(string kisa, StringBuilder uzun, uint boy);

        // ---- Kendi gözlemleri ----

        static void Izle(object bu)
        {
            Dene("system", Sistem); Dene("protection", Koruma); Dene("network", Ag); Dene("list", ListeYaz);
            Dene("test", Sinama);
            bool denendi = false; int acikTur = 0;
            for (int i = 0; oturum == bu; i++)
            {
                Dene("status", Durum); Dene("files", Dosyalar);
                if (i % 30 == 0) Dene("usage", Kullanim); // on dakikada bir
                acikTur = MotorAcik ? acikTur + 1 : 0;
                if (acikTur == 3 && !denendi) { denendi = true; Dene("test", Sinama); Dene("site test", SiteleriDene); }
                for (int s = 0; s < 20 && oturum == bu; s++) Thread.Sleep(1000);
            }
        }

        static void Dene(string ad, Action a) { try { a(); } catch (Exception e) { Hata("log/" + ad, e); } }
        static bool Izlenen(string exe) { return Regex.IsMatch(exe, Tarayici, RegexOptions.IgnoreCase) || Regex.IsMatch(exe, Araya); }
        static object Kayit(RegistryKey kok, string yol, string ad) { using (var k = kok.OpenSubKey(yol)) return k == null ? null : k.GetValue(ad); }

        static IEnumerable<string> Wmi(string alan, string sorgu, Func<System.Management.ManagementBaseObject, string> al)
        {
            var l = new List<string>();
            try { using (var a = new System.Management.ManagementObjectSearcher(alan, sorgu)) using (var c = a.Get()) foreach (var o in c) l.Add(al(o)); }
            catch (Exception e) { l.Add("could not read: " + e.Message); }
            return l;
        }

        static void Sistem()
        {
            const string NT = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion", AYAR = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
            var lm = Registry.LocalMachine;
            int yapi; string ad = "" + Kayit(lm, NT, "ProductName"); // Windows 11 de burada kendine 10 der
            if (int.TryParse("" + Kayit(lm, NT, "CurrentBuild"), out yapi) && yapi >= 22000) ad = ad.Replace("Windows 10", "Windows 11");
            Yaz("Windows: " + ad + " " + Kayit(lm, NT, "DisplayVersion") + ", build " + Kayit(lm, NT, "CurrentBuild") + "." + Kayit(lm, NT, "UBR") + ", .NET " + Kayit(lm, @"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full", "Release") + ", language " + System.Globalization.CultureInfo.InstalledUICulture.Name + ", processors " + Environment.ProcessorCount + ", up " + (int)(Yerel.AcikKalma() / 60000) + " min");
            Yaz("program: " + System.Reflection.Assembly.GetExecutingAssembly().Location + ", running copies " + Process.GetProcessesByName("Underpass").Length + ", interface language " + Dil.Kod + ", engine " + (MotorAcik ? "on" : "off"));
            object sunucu = Kayit(Registry.CurrentUser, AYAR, "ProxyServer");
            Yaz("proxy: enabled=" + (Kayit(Registry.CurrentUser, AYAR, "ProxyEnable") ?? 0) + ", address=" + (sunucu == null ? "none" : Regex.IsMatch("" + sunucu, @"127\.0\.0\.1|localhost") ? "this computer" : "another computer") + ", automatic script=" + (Kayit(Registry.CurrentUser, AYAR, "AutoConfigURL") == null ? "no" : "yes"));
        }

        /// <summary>Sürücüyü engelleyebilecek her şey: antivirüsler, Defender'ın bizim dosyalarla ilgili kararları, çekirdek korumaları, benzer araçlar.</summary>
        static void Koruma()
        {
            Yaz("antivirus: " + string.Join(", ", Wmi(@"root\SecurityCenter2", "SELECT displayName, productState FROM AntiVirusProduct", o => o["displayName"] + " (" + Convert.ToInt64(o["productState"]).ToString("X") + ")")));
            Yaz("firewall: " + string.Join(", ", Wmi(@"root\SecurityCenter2", "SELECT displayName FROM FirewallProduct", o => "" + o["displayName"])));
            var bizim = Wmi(@"root\Microsoft\Windows\Defender", "SELECT ThreatID, Resources, InitialDetectionTime, ActionSuccess FROM MSFT_MpThreatDetection", o =>
            {
                var r = (o["Resources"] as string[] ?? new string[0]).Where(x => Regex.IsMatch(x, "(?i)^(container)?file:.*(windivert|underpass)")).Select(x => x.Split('|')[0]).ToArray(); // indirme adresi ve komut satırı kayıtları yazılmaz
                return r.Length == 0 ? null : "threat " + o["ThreatID"] + " at " + o["InitialDetectionTime"] + ", acted " + o["ActionSuccess"] + ": " + string.Join(" | ", r);
            }).Where(x => x != null).ToList();
            Yaz("Windows Defender actions on Underpass files: " + (bizim.Count == 0 ? "none" : string.Join("; ", bizim)));
            var lm = Registry.LocalMachine;
            Yaz("kernel protection: memory integrity=" + (Kayit(lm, @"SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Enabled") ?? "not set") + ", vulnerable driver blocklist=" + (Kayit(lm, @"SYSTEM\CurrentControlSet\Control\CI\Config", "VulnerableDriverBlocklistEnable") ?? "not set") + ", secure boot=" + (Kayit(lm, @"SYSTEM\CurrentControlSet\Control\SecureBoot\State", "UEFISecureBootEnabled") ?? "not set"));
            Yaz("Base Filtering Engine: " + string.Join(", ", Wmi(@"root\cimv2", "SELECT State, StartMode FROM Win32_Service WHERE Name='BFE'", o => o["State"] + ", " + o["StartMode"])));
            Yaz("services that could interfere: " + string.Join(", ", new[] { "Win32_Service", "Win32_SystemDriver" }.SelectMany(t => Wmi(@"root\cimv2", "SELECT Name, State FROM " + t, o => ("" + o["Name"]).Split('$')[0] + "=" + o["State"])).Where(x => Regex.IsMatch(x, Araya) && !Regex.IsMatch(x, WindowsKendi))));
            Yaz("WinDivert driver registered at: " + (Kayit(lm, @"SYSTEM\CurrentControlSet\Services\WinDivert", "ImagePath") ?? "not registered"));
        }

        static void Dosyalar()
        {
            string k = AppDomain.CurrentDomain.BaseDirectory;
            foreach (string ad in new[] { "WinDivert.dll", "WinDivert64.sys" })
            {
                var f = new FileInfo(Path.Combine(k, ad));
                Degisince("FILE " + ad, f.Exists ? f.Length + " bytes, " + (Yerel.DosyaSaglam(f.FullName) ? "original" : "ALTERED OR UNREADABLE") : "MISSING");
            }
        }

        static void Kullanim()
        {
            using (var p = Process.GetCurrentProcess()) Yaz("usage: memory " + p.WorkingSet64 / 1048576 + " MB, private " + p.PrivateMemorySize64 / 1048576 + " MB, processor time " + (int)p.TotalProcessorTime.TotalSeconds + " s, handles " + p.HandleCount);
        }

        static void Ag()
        {
            foreach (var n in NetworkInterface.GetAllNetworkInterfaces().Where(x => x.OperationalStatus == OperationalStatus.Up && x.NetworkInterfaceType != NetworkInterfaceType.Loopback))
            {
                var o = n.GetIPProperties(); var gecit = o.GatewayAddresses.Select(g => g.Address).ToList();
                Yaz("network adapter: " + (n.NetworkInterfaceType == NetworkInterfaceType.Ppp ? "dial-up or VPN" : n.Description) + " (" + n.NetworkInterfaceType + "), IPv4 gateway " + gecit.Any(a => a.AddressFamily == AddressFamily.InterNetwork) + ", IPv6 gateway " + gecit.Any(a => a.AddressFamily == AddressFamily.InterNetworkV6) +
                    ", DNS " + string.Join(" ", o.DnsAddresses.Select(a => a.AddressFamily == AddressFamily.InterNetwork ? "" + a : a.IsIPv6LinkLocal ? "IPv6 local" : "IPv6")));
            }
        }

        /// <summary>Engelin bu internette nasıl çalıştığı. Yalnızca programın kendi sorduğu üç bilinen ad kullanılır.</summary>
        static void Sinama()
        {
            string ne = "TEST (engine " + (MotorAcik ? "on" : "off") + ") ";
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // motor daha açılmamış olabilir
            foreach (string ad in new[] { "discord.com", "www.roblox.com", "example.com" })
            {
                var a = Dns.WindowsaSor(ad);
                Yaz(ne + "DNS " + ad + ": " + (a.Length == 0 ? "no answer" : string.Join(" ", a.Select(x => x + (Dns.EngelAdresi(x.GetAddressBytes()) ? " (BLOCK PAGE)" : "")))));
                var m = new List<byte> { 1, 2, 0x81, 0x80, 0, 1, 0, 0, 0, 0, 0, 0 };
                foreach (string b in ad.Split('.')) { m.Add((byte)b.Length); m.AddRange(Encoding.ASCII.GetBytes(b)); }
                m.AddRange(new byte[] { 0, 0, 1, 0, 1 });
                var c = Dns.DogrusunuSor(m.ToArray());
                Yaz(ne + "encrypted DNS " + ad + ": " + (c == null ? "NO ANSWER" : string.Join(" ", Dns.Adresler(c).Select(x => new IPAddress(x)))));
                foreach (string adres in new[] { "1.1.1.1", "2606:4700:4700::1111" }) Yaz(ne + "block on the line " + ad + (adres[1] == '.' ? " IPv4: " : " IPv6: ") + Tls(adres, ad));
            }
        }

        static void SiteleriDene()
        {
            foreach (string s in new[] { "https://discord.com/", "https://www.roblox.com/" }) for (int i = 1; i <= 2; i++) Dene("site test", () => Yaz("TEST through Underpass " + s + " (" + i + "): " + Site(s)));
        }

        internal static volatile bool SiteDeneniyor;
        internal static readonly uint Ben = Yerel.BuIslem();
        internal static readonly Uygulama Deneme = new Uygulama { Ad = "log test", Aktif = true };

        /// <summary>
        /// Engeli motorun kendisiyle aşıp sitenin cevabını yazar. Bağlantı kesiliyorsa sorun engelde, site hata kodu döndürüyorsa sitededir;
        /// tarayıcıda ikisi de "site açılmıyor" diye görünür.
        /// </summary>
        static string Site(string adres)
        {
            var sure = Stopwatch.StartNew(); SiteDeneniyor = true;
            try
            {
                var i = (HttpWebRequest)WebRequest.Create(adres);
                i.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Safari/537.36";
                i.Accept = "text/html"; i.KeepAlive = false; i.Proxy = null; i.Timeout = i.ReadWriteTimeout = 10000;
                HttpWebResponse c;
                try { c = (HttpWebResponse)i.GetResponse(); } catch (WebException e) { c = e.Response as HttpWebResponse; if (c == null) return "DID NOT OPEN: " + e.Status + ", " + sure.ElapsedMilliseconds + " ms"; }
                using (c) using (var o = new StreamReader(c.GetResponseStream(), Encoding.UTF8))
                {
                    string g = o.ReadToEnd(); DateTime saat;
                    // Bilgisayarın saati yanlışsa bütün güvenli bağlantılar hata verir.
                    string fark = DateTime.TryParse(c.Headers["Date"], System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AdjustToUniversal, out saat) ? ", computer clock off by " + (int)Math.Round((DateTime.UtcNow - saat).TotalMinutes) + " min" : "";
                    return ((int)c.StatusCode < 400 ? "OPENED" : "REACHED, BUT THE SITE RETURNED AN ERROR") + ", code " + (int)c.StatusCode + ", " + g.Length + " characters, " + sure.ElapsedMilliseconds + " ms, server " + c.Server + fark;
                }
            }
            finally { SiteDeneniyor = false; }
        }

        static string Tls(string adres, string ad)
        {
            var sure = Stopwatch.StartNew(); string asama = "could not connect";
            try
            {
                var ip = IPAddress.Parse(adres);
                using (var t = new TcpClient(ip.AddressFamily))
                {
                    if (!t.ConnectAsync(ip, 443).Wait(5000)) return "could not connect (timeout)";
                    asama = "connected, then CUT during the handshake"; t.ReceiveTimeout = t.SendTimeout = 5000;
                    using (var s = new SslStream(t.GetStream(), false, (g, x, z, h) => true)) { s.AuthenticateAsClient(ad, null, SslProtocols.Tls12, false); return "PASSED, " + sure.ElapsedMilliseconds + " ms"; }
                }
            }
            catch (Exception e) { while (e.InnerException != null) e = e.InnerException; var k = e as SocketException; return asama + ": " + (k != null ? "" + k.SocketErrorCode : e.GetType().Name) + ", " + sure.ElapsedMilliseconds + " ms"; }
        }

        class Ozet { public int Web, Baska, Yerel, Bekleyen, Engel; public HashSet<string> Araci = new HashSet<string>(); }

        /// <summary>Tikli uygulamalar ve tarayıcılar çalışıyor mu, internete kendileri mi çıkıyor, yoksa bağlantı bu bilgisayardaki başka bir programa mı gidiyor?</summary>
        static void Durum()
        {
            var satirlar = new List<Tuple<byte[], int, int, bool, uint>>(); // uzak adres, yerel kapı, uzak kapı, bekliyor, işlem
            foreach (bool v6 in new[] { false, true })
            {
                byte[] t = Yerel.TcpTablosu(v6); int boy = v6 ? 56 : 24;
                for (int s = 4; s + boy <= t.Length; s += boy)
                {
                    var a = new byte[v6 ? 16 : 4]; Buffer.BlockCopy(t, s + (v6 ? 24 : 12), a, 0, a.Length);
                    satirlar.Add(Tuple.Create(a, Paket.Oku16(t, s + (v6 ? 20 : 8)), Paket.Oku16(t, s + (v6 ? 44 : 16)), t[s + (v6 ? 48 : 0)] == 3, BitConverter.ToUInt32(t, s + boy - 4)));
                }
            }
            var yollar = new Dictionary<uint, string>();
            Func<uint, string> yol = pid => { string y; if (!yollar.TryGetValue(pid, out y)) yollar[pid] = y = Yerel.IslemYolu(pid); return y; };
            Func<uint, string> exe = pid => yol(pid) == null ? "pid " + pid : Path.GetFileName(yol(pid));
            var oz = new SortedDictionary<string, Ozet>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in satirlar.Where(x => x.Item5 > 4))
            {
                Ozet o; string e = exe(r.Item5); if (!oz.TryGetValue(e, out o)) oz[e] = o = new Ozet();
                var ip = new IPAddress(r.Item1); if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
                if (IPAddress.IsLoopback(ip)) { o.Yerel++; foreach (var k in satirlar) if (k.Item2 == r.Item3 && k.Item3 == r.Item2 && k.Item5 != r.Item5 && k.Item5 != 0) o.Araci.Add(exe(k.Item5)); }
                else if (r.Item3 == 443) o.Web++; else o.Baska++;
                if (r.Item4) o.Bekleyen++;
                if (Dns.EngelAdresi(r.Item1)) o.Engel++;
            }
            Func<Ozet, string> metin = o => "web " + o.Web + ", other " + o.Baska + ", inside this computer " + o.Yerel + (o.Araci.Count > 0 ? " (" + string.Join(", ", o.Araci) + ")" : "") + ", waiting " + o.Bekleyen + (o.Engel > 0 ? ", TO THE BLOCK PAGE " + o.Engel : "");
            var calisan = new List<string>();
            foreach (var p in Process.GetProcesses()) using (p) { string y = p.Id > 4 ? yol((uint)p.Id) : null; if (y != null) calisan.Add(y); }
            foreach (var g in calisan.Select(y => new { y, u = Uygulama.Bul(uygulamalar.ToArray(), y) }).Where(x => (x.u != null && x.u.Aktif) || Regex.IsMatch(Path.GetFileName(x.y), Tarayici, RegexOptions.IgnoreCase)).GroupBy(x => x.y, StringComparer.OrdinalIgnoreCase))
            {
                var u = g.First().u; Ozet o; string e = Path.GetFileName(g.Key);
                Degisince("RUNNING " + g.Key, g.Count() + " processes, " + (u == null ? "not selected" : "selected: " + u.Ad) + "; " + (oz.TryGetValue(e, out o) ? metin(o) : "no connections"));
            }
            foreach (var x in oz.Where(x => x.Value.Yerel > 0 && Izlenen(x.Key) || Regex.IsMatch(x.Key, Araya))) Degisince("PROGRAM IN BETWEEN " + x.Key, metin(x.Value));
            Degisince("programs using the internet", string.Join(", ", oz.Where(x => x.Value.Web > 0).Select(x => x.Key)));
        }
    }
}
