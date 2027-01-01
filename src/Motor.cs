// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Underpass
{
    /// <summary>
    /// Sadece bağlantı açılışlarını (443'e giden TLS ve QUIC) ve gelen DNS cevaplarını eline alır.
    /// Oyun, ses ve indirme trafiği çekirdekte bu süzgeçlere takılmadan geçer. Tiki açık uygulamada da yalnızca
    /// engelli sitelerin açılışı değiştirilir; bazı sunucular bölünmüş açılışta takılıyor.
    ///
    /// Adresleri programlar yerine Windows sorduğu için sahte DNS cevabı herkes adına düzeltilir. Tiki kapalı
    /// uygulamanın bundan yararlanmaması için, düzeltilmiş siteye açtığı bağlantı burada kesilir; Underpass yokken
    /// engel sistemi ne yapıyorsa o olur. Site adları sadece bu karşılaştırma için bellekte durur, hiçbir yere
    /// yazılmaz ve gösterilmez.
    /// </summary>
    class Motor
    {
        const string TlsSuzgeci = "outbound and !loopback and ip and tcp.DstPort == 443 and tcp.PayloadLength > 5 " +
                                  "and tcp.Payload[0] == 0x16 and tcp.Payload[1] == 0x03 and tcp.Payload[5] == 0x01";
        const string DnsSuzgeci = "inbound and !loopback and udp.SrcPort == 53 and udp.PayloadLength > 12";
        // Giden soruların kopyası: cevap ancak bu bilgisayarın gerçekten sorduğu bir şeye aitse dikkate alınır.
        const string SoruSuzgeci = "outbound and !loopback and udp.DstPort == 53 and udp.PayloadLength > 12";
        const string QuicSuzgeci = "outbound and !loopback and ip and udp.DstPort == 443 and udp.PayloadLength >= 1200 and udp.Payload[0] >= 0xC0";
        // Tarayıcılar birçok siteye TCP yerine QUIC ile bağlanır; IPv6'da yalnızca kimin bağlandığına bakılır.
        const string Quic6Suzgeci = "outbound and !loopback and ipv6 and udp.DstPort == 443 and udp.PayloadLength >= 1200 and udp.Payload[0] >= 0xC0";
        // İki pakete yayılan açılışın ikinci yarısı. Yalnızca kopyası dinlenir, trafik beklemez.
        const string DevamSuzgeci = "outbound and !loopback and ip and tcp.DstPort == 443 and tcp.PayloadLength > 0 and tcp.PayloadLength < 1200 " +
                                    "and (tcp.Payload[0] < 0x14 or tcp.Payload[0] > 0x17 or tcp.Payload[1] != 0x03)";
        // Sunucunun bağlantıyı kabul etmesi (uzaklığı için) ve bağlantının kesilmesi. Bunun da yalnızca kopyası dinlenir.
        const string CevapSuzgeci = "inbound and !loopback and tcp.SrcPort == 443 and (tcp.Rst or (ip and tcp.Syn and tcp.Ack))";
        // 31.12.2026'da ölçüldü: engel IPv6'da da aynı. Açılışın kopyası dinlenir; kesilen adrese IPv6'dan yeni bağlantı kurulmaz.
        const string Tls6Suzgeci = "outbound and !loopback and ipv6 and tcp.DstPort == 443 and tcp.PayloadLength > 5 " +
                                   "and tcp.Payload[0] == 0x16 and tcp.Payload[1] == 0x03 and tcp.Payload[5] == 0x01";
        const string Kurma6Suzgeci = "outbound and !loopback and ipv6 and tcp.DstPort == 443 and tcp.Syn and !tcp.Ack";
        const ulong Dinle = 0x0001 | 0x0004; // SNIFF | RECV_ONLY
        const int EnCokDnsIsi = 32, EnCokKayit = 20000;
        // Yemin ömrü. 29.12.2026'da ölçüldü: engel sistemi 8. durakta, Discord ve Roblox sunucuları 19-20. durakta.
        const int YemOmru = 10;
        static readonly IntPtr Gecersiz = new IntPtr(-1);

        class Hat { public IntPtr H; public Thread Is; }
        class Dokunulmayan { public int An; public uint Onay; public string Ad; }
        class Yarim { public byte[] P; public byte[] Adres; public int Ip, Veri; public int An; }

        readonly object kilit = new object();
        readonly List<Hat> hatlar = new List<Hat>();
        IntPtr tls = Gecersiz, dns = Gecersiz;
        volatile bool calisiyor;
        string klasoru;
        volatile Uygulama[] uygulamalar = new Uygulama[0];
        int dnsIsleri;

        // Düzeltilen siteler ve gerçek adresleri; program kapanınca yok olur.
        readonly object siteKilidi = new object();
        readonly HashSet<string> siteler = new HashSet<string>();
        readonly HashSet<uint> adresler = new HashSet<uint>();
        // Adresi Underpass'e sormadan bulunmuş (ör. tarayıcının kendi şifreli DNS'i) ama hatta kesilen siteler.
        readonly HashSet<uint> kesilenler = new HashSet<uint>();
        // Aynı sitenin her sunucusunda bir kez daha kesilmemek için adları, IPv6 adresleri ve henüz sonucu belli olmayan açılışlar.
        readonly HashSet<string> kesilenAdlar = new HashSet<string>(), kesilen6 = new HashSet<string>();
        readonly Dictionary<string, Dokunulmayan> dokunulmayanlar = new Dictionary<string, Dokunulmayan>();
        volatile object oturumu;
        volatile HashSet<Uygulama> gorulenler = new HashSet<Uygulama>();
        readonly Dictionary<uint, int> uzakliklar = new Dictionary<uint, int>();        // engelli adres -> durak sayısı
        readonly Dictionary<string, int> sorular = new Dictionary<string, int>(); // sunucu, kapı, numara -> an
        readonly Dictionary<ulong, Yarim> ilkler = new Dictionary<ulong, Yarim>(), devamlar = new Dictionary<ulong, Yarim>();

        /// <summary>Uygulama engelli bir siteye buradan bağlandı. Nereye bağlandığı bildirilmez. Arka plan iş parçacığından gelir.</summary>
        public event Action<Uygulama> Kullanildi;
        /// <summary>Uygulamanın bağlantısı görüldü ve engele takılmadı; değiştirecek bir şey yoktu. Uygulama başına bir kez bildirilir.</summary>
        public event Action<Uygulama> Goruldu;
        public event Action<string> BeklenmedikDurdu;
        public bool Calisiyor { get { return calisiyor; } }

        /// <summary>Listeyi çalışırken değiştirir. Tiki kapanan uygulamanın engelli sitelere açık bağlantıları kesilir.</summary>
        public void ListeyiAyarla(IEnumerable<Uygulama> liste)
        {
            var aktif = new List<Uygulama>();
            foreach (var u in liste) if (u.Aktif) aktif.Add(u.Kopya());
            Uygulama[] eski = uygulamalar, yeni = aktif.ToArray();
            uygulamalar = yeni;
            Gunluk.Liste(aktif);
            gorulenler = new HashSet<Uygulama>();
            if (calisiyor) AcikBaglantilariKes(eski, yeni);
        }

        /// <summary>
        /// Listeden çıkan uygulamaların bağlantılarını keser. Hiç listede olmamış programlara dokunmaz: aynı adreste engelsiz siteler de
        /// durabilir ve onların engelli siteye bağlantısı zaten açılırken kesilir.
        /// </summary>
        void AcikBaglantilariKes(Uygulama[] eski, Uygulama[] yeni)
        {
            Yerel.BaglantilariKes((adres, pid) =>
            {
                if (!Engelli(adres)) return false;
                string yol = Yerel.IslemYolu(pid);
                return yol != null && Sahip(eski, yol, pid) != null && Sahip(yeni, yol, pid) == null;
            });
        }

        /// <summary>
        /// Tiki açık olup hâlâ engelin verdiği sahte adrese bağlanmaya çalışan uygulamalar. O adresi motor açılmadan önce öğrenmişlerdir;
        /// 31.12.2026'da ölçüldü: Discord aynı adresi yirmişer saniye bekleyerek tekrar tekrar deniyor.
        /// </summary>
        public List<Takili> Takililar()
        {
            var l = new List<Takili>(); var liste = uygulamalar;
            HashSet<uint> canli = Yerel.BaglantiSahipleri(Disarida);
            foreach (uint pid in Yerel.BaglantiSahipleri((a, kurulu) => Dns.EngelAdresi(a)))
            {
                string yol = Yerel.IslemYolu(pid);
                var u = yol == null ? null : Sahip(liste, yol, pid);
                if (u == null || l.Exists(x => x.Uygulama == u)) continue;
                var kok = Yeniden.Kok(u, pid);
                Gunluk.Degisince("STUCK " + u.Ad, Path.GetFileName(yol) + " keeps trying the block page, main process " + (kok == null ? "NOT FOUND" : Path.GetFileName(kok.Yol)));
                l.Add(new Takili { Uygulama = u, Kok = kok, Canli = kok != null && Yeniden.Agac(u, kok).Exists(x => canli.Contains(x.Pid)) });
            }
            return l;
        }

        /// <summary>
        /// İnternete bağlı duran uygulamalar. Underpass'ten önce açılmış tarayıcı eski bağlantılarını kullanır, dakikalarca yenisini açmayabilir;
        /// 31.12.2026'da ölçüldü: 93 açık bağlantısı olan Opera GX 35 saniyede bir tane bile açmadı. Engel sayfasını bekleyen sayılmaz.
        /// </summary>
        public List<Uygulama> Baglilar()
        {
            var liste = uygulamalar;
            Func<Func<byte[], bool, bool>, HashSet<Uygulama>> bul = kosul =>
            {
                var h = new HashSet<Uygulama>();
                foreach (uint pid in Yerel.BaglantiSahipleri(kosul)) { string yol = Yerel.IslemYolu(pid); var u = yol == null ? null : Sahip(liste, yol, pid); if (u != null) h.Add(u); }
                return h;
            };
            var bagli = bul(Disarida);
            bagli.ExceptWith(bul((a, kurulu) => Dns.EngelAdresi(a)));
            return new List<Uygulama>(bagli);
        }

        /// <summary>Kurulmuş, bilgisayarın kendisine ya da engel sayfasına gitmeyen bağlantı.</summary>
        static bool Disarida(byte[] a, bool kurulu)
        {
            var ip = new IPAddress(a);
            return kurulu && !Dns.EngelAdresi(a) && !IPAddress.IsLoopback(ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4() : ip);
        }

        static Uygulama Sahip(Uygulama[] liste, string yol, uint pid) { return Uygulama.Bul(liste, yol, () => Yerel.IslemYolu(Yerel.UstIslem(pid))); }

        public void Baslat(string klasor)
        {
            if (calisiyor) return;
            Yerel.WinDivertYukle(klasor);
            klasoru = klasor;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.DefaultConnectionLimit = 8;
            try
            {
                // Windows iki parçayı tek demette verebiliyor. TLS hattı önde olunca demeti ayırır,
                // arkadaki dinleyiciye parçalar tek tek gelir.
                tls = Ac(TlsSuzgeci, 100, 0); dns = Ac(DnsSuzgeci, 0, 0);
                Ac(QuicSuzgeci, 0, 0); Ac(Kurma6Suzgeci, 0, 0);
                Ac(DevamSuzgeci, 0, Dinle); Ac(CevapSuzgeci, 0, Dinle); Ac(SoruSuzgeci, 0, Dinle); Ac(Tls6Suzgeci, 0, Dinle); Ac(Quic6Suzgeci, 0, Dinle);
            }
            catch { Kapat(); throw; }
            calisiyor = true;
            Gunluk.MotorAcik = true; Gunluk.Yaz("ENGINE STARTED, " + hatlar.Count + " channels");
            gorulenler = new HashSet<Uygulama>();
            Isleyici[] isler = { TlsPaketi, DnsPaketi, QuicPaketi, Kurma6Paketi, DevamPaketi, CevapPaketi, SoruPaketi, Tls6Paketi, QuicPaketi };
            for (int i = 0; i < isler.Length; i++)
            {
                Hat hat = hatlar[i]; Isleyici isle = isler[i]; bool dinle = i >= 4;
                hat.Is = new Thread(() => Dongu(hat.H, isle, dinle)) { IsBackground = true, Priority = ThreadPriority.AboveNormal };
                hat.Is.Start();
            }
            Yerel.DnsOnbelleginiTemizle(); // önceden alınmış sahte adresler
            EngelOgren(oturumu = new object());
        }

        /// <summary>Windows'la birlikte açılınca internet henüz gelmemiş olabilir; cevap alınana dek beş dakika boyunca yeniden sorulur.</summary>
        async void EngelOgren(object oturum)
        {
            for (int i = 0; i < 30 && calisiyor && oturum == oturumu; i++)
            {
                bool? yeni = null;
                try { yeni = await Task.Run(() => Dns.EngelAdresleriniOgren(Dns.WindowsaSor)).ConfigureAwait(false); } catch (Exception) { }
                // Bu sorular önbelleğe henüz tanınmayan sahte adresi koymuş olabilir.
                Gunluk.Yaz("looking for the block page address: " + (yeni == null ? "no internet, will retry" : yeni == true ? "NEW ADDRESS LEARNED" : "nothing new"));
                if (yeni == true && calisiyor) Yerel.DnsOnbelleginiTemizle();
                if (yeni != null) return;
                await Task.Delay(10000).ConfigureAwait(false);
            }
        }

        public void Durdur()
        {
            if (!calisiyor) return;
            calisiyor = false;
            Gunluk.MotorAcik = false; Gunluk.Yaz("ENGINE STOPPED");
            const int GELEN = 1;
            foreach (var h in hatlar) Yerel.WinDivertShutdown(h.H, GELEN); // kuyruktaki paketler işlenir, sonra döngü biter
            foreach (var h in hatlar) h.Is.Join(3000);
            Kapat();
            AcikBaglantilariKes(uygulamalar, new Uygulama[0]);
            Yerel.DnsOnbelleginiTemizle(); // düzeltilmiş adresler de kalmasın
            lock (siteKilidi)
            {
                siteler.Clear(); adresler.Clear(); kesilenler.Clear(); kesilen6.Clear(); kesilenAdlar.Clear(); dokunulmayanlar.Clear(); uzakliklar.Clear();
                ilkler.Clear(); devamlar.Clear(); sorular.Clear();
            }
        }

        void Kapat()
        {
            lock (kilit)
            {
                foreach (var h in hatlar) Yerel.WinDivertClose(h.H);
                hatlar.Clear();
                tls = dns = Gecersiz;
            }
            Yerel.SurucuyuKaldir(klasoru);
        }

        IntPtr Ac(string suzgec, short oncelik, ulong bayrak)
        {
            IntPtr h = Yerel.WinDivertOpen(suzgec, 0, oncelik, bayrak);
            if (h != Gecersiz) { hatlar.Add(new Hat { H = h }); return h; }
            int e = Marshal.GetLastWin32Error();
            Gunluk.Yaz("DRIVER COULD NOT START, error " + e);
            switch (e)
            {
                case 2: throw new MotorHatasi(Dil.M("dosyaYok", "WinDivert64.sys"), true);
                case 5: case 225: case 226: // program zaten yönetici; 5, izin değil engel demektir
                    throw new MotorHatasi(Dil.M("dosyaEngelli", "WinDivert64.sys"), true);
                case 654: throw new MotorHatasi(Dil.M("surucuBaska"));
                case 1753: throw new MotorHatasi(Dil.M("hizmetKapali"));
                case 577: if (Environment.OSVersion.Version.Major < 10) throw new MotorHatasi(Dil.M("surucuEski")); goto case 1275;
                case 1275: throw new MotorHatasi(Dil.M("surucuEngel", e));
                default: throw new MotorHatasi(Dil.M("surucuAcilamadi", e));
            }
        }

        delegate bool Isleyici(IntPtr h, byte[] paket, int boy, byte[] adres);

        void Dongu(IntPtr h, Isleyici isle, bool dinle)
        {
            var paket = new byte[65575];
            var adres = new byte[Yerel.AdresBoyu];
            while (true)
            {
                uint n, g;
                if (!Yerel.WinDivertRecv(h, paket, (uint)paket.Length, out n, adres))
                {
                    int e = Marshal.GetLastWin32Error();
                    if (e == 122) continue; // sığmayan tek paket
                    Gunluk.Degisince("driver reading", "ended, error " + e + (calisiyor ? ", UNEXPECTED" : ", normal when the engine stops"));
                    if (calisiyor && BeklenmedikDurdu != null) BeklenmedikDurdu(Dil.M("surucuDurdu", e));
                    return;
                }
                bool halledildi = false;
                try { halledildi = isle(h, paket, (int)n, adres); }
                catch (Exception e) { Gunluk.Hata("packet/" + isle.Method.Name, e); } // ne olursa olsun paket aşağıda olduğu gibi yoluna devam eder
                if (!halledildi && !dinle) Yerel.WinDivertSend(h, paket, n, out g, adres);
            }
        }

        bool TlsPaketi(IntPtr h, byte[] p, int boy, byte[] adres)
        {
            int ip = Paket.IpBoyu(p, boy, 6), veri = Paket.TcpVeri(p, boy, ip);
            if (veri < 0) return false;
            var uzak = new byte[4];
            Buffer.BlockCopy(p, 16, uzak, 0, 4);
            uint pid = Yerel.TcpSahibi(Paket.Oku16(p, ip), Paket.Oku16(p, ip + 2), uzak);
            string yol = pid == 0 ? null : Yerel.IslemYolu(pid);
            if (yol == null) { Gunluk.Acilis(p, boy, ip, veri, pid, null, null, "left alone"); return false; }
            Uygulama u = Sahip(uygulamalar, yol, pid);
            if (u == null && Gunluk.SiteDeneniyor && pid == Gunluk.Ben) u = Gunluk.Deneme; // günlüğün kendi denemesi de engeli aynı yoldan aşar
            if (u == null)
            {
                bool kesildi = TikiKapali(p, boy, adres, ip, veri);
                Gunluk.Acilis(p, boy, ip, veri, pid, yol, null, kesildi ? "blocked site, closed because the app is not selected" : "left alone");
                return kesildi;
            }
            if (!Engelli(Paket.Oku32(p, 16)) && !AdiKesilmis(p, veri, boy)) { Gunluk.Acilis(p, boy, ip, veri, pid, yol, u, "not known as blocked, left alone"); Dokunma(p, boy, ip, veri, u); return false; }

            // TLS 1.2'de engel sistemi adı sunucunun şifresiz sertifikasından da okuyor. Önden giden yem onu yanıltır.
            if (Paket.EskiTls(p, veri, boy)) YemGonder(h, p, adres, ip, veri);
            var parcalar = Paket.Bol(p, boy, ip, veri);
            Gunluk.Acilis(p, boy, ip, veri, pid, yol, u, "BLOCKED, split into " + parcalar.Count);
            foreach (byte[] parca in parcalar) Yerel.WinDivertHelperCalcChecksums(parca, (uint)parca.Length, adres, 0);
            for (int i = 0; i < parcalar.Count; i++)
            {
                uint g;
                // İlk parça gitmediyse özgün paket gönderilir; sonrakini kaybedersek TCP kendisi yineler.
                if (!Yerel.WinDivertSend(h, parcalar[i], (uint)parcalar[i].Length, out g, adres) && i == 0) return false;
            }
            var olay = Kullanildi;
            if (olay != null) try { olay(u); } catch (Exception) { }
            return true;
        }

        /// <summary>Sitenin başka bir sunucusunda bağlantı kesilmişse bu adres de engelli sayılır.</summary>
        bool AdiKesilmis(byte[] p, int veri, int boy)
        {
            string ad = Paket.SiteAdi(p, veri, boy);
            if (ad == null) return false;
            lock (siteKilidi)
            {
                if (!kesilenAdlar.Contains(ad.ToLowerInvariant())) return false;
                if (kesilenler.Count > EnCokKayit) kesilenler.Clear();
                kesilenler.Add(Paket.Oku32(p, 16));
                return true;
            }
        }

        /// <summary>Olduğu gibi geçen açılışı hatırlar: hatta kesilirse site engellidir, kesilmezse uygulamanın çalıştığı bildirilir.</summary>
        void Dokunma(byte[] p, int boy, int ip, int veri, Uygulama u)
        {
            string k = Kimlik(p, ip, true), ad = Paket.SiteAdi(p, veri, boy);
            var d = new Dokunulmayan { An = Environment.TickCount, Onay = Paket.Oku32(p, ip + 8), Ad = ad == null ? null : ad.ToLowerInvariant() };
            lock (siteKilidi)
            {
                if (dokunulmayanlar.Count > 1024) dokunulmayanlar.Clear();
                dokunulmayanlar[k] = d;
            }
            var g = gorulenler;
            lock (g) if (g.Contains(u)) return;
            Task.Delay(2500).ContinueWith(t =>
            {
                Dokunulmayan x;
                lock (siteKilidi) if (!dokunulmayanlar.TryGetValue(k, out x) || x != d) return;
                lock (g) if (g != gorulenler || !calisiyor || !g.Add(u)) return;
                var olay = Goruldu;
                if (olay != null) try { olay(u); } catch (Exception) { }
            });
        }

        bool Tls6Paketi(IntPtr h, byte[] p, int boy, byte[] adres)
        {
            int ip = Paket.IpBoyu(p, boy, 6), veri = Paket.TcpVeri(p, boy, ip);
            if (veri < 0) return true;
            var u = Sahip6(p, ip);
            Gunluk.Acilis(p, boy, ip, veri, 0, u == null ? "another program" : u.Ad, u, "IPv6, left alone");
            if (u != null) Dokunma(p, boy, ip, veri, u);
            return true;
        }

        /// <summary>
        /// Kesildiği görülmüş IPv6 adresine bağlantı "kabul edilmedi" diye geri çevrilir; program IPv4'e döner ve engel orada aşılır.
        /// Böylece engelli siteler tek yoldan gider, tik kapanınca bağlantıları kesilebilir.
        /// </summary>
        bool Kurma6Paketi(IntPtr h, byte[] p, int boy, byte[] adres)
        {
            int ip = Paket.IpBoyu(p, boy, 6);
            if (Paket.TcpVeri(p, boy, ip) < 0) return false;
            lock (siteKilidi) if (!kesilen6.Contains(BitConverter.ToString(p, 24, 16))) return false;
            if (Sahip6(p, ip) == null) return false;
            Gunluk.Yaz("IPv6 turned back, the app should switch to IPv4");
            uint g;
            var gelen = (byte[])adres.Clone(); gelen[10] = (byte)(gelen[10] & ~0x02); // Outbound
            byte[] ret = Paket.Kapat(p, ip, true, 0, unchecked(Paket.Oku32(p, ip + 4) + 1));
            Yerel.WinDivertHelperCalcChecksums(ret, (uint)ret.Length, gelen, 0);
            return Yerel.WinDivertSend(h, ret, (uint)ret.Length, out g, gelen);
        }

        Uygulama Sahip6(byte[] p, int ip)
        {
            var uzak = new byte[16];
            Buffer.BlockCopy(p, 24, uzak, 0, 16);
            uint pid = Yerel.TcpSahibi(Paket.Oku16(p, ip), Paket.Oku16(p, ip + 2), uzak);
            string yol = pid == 0 ? null : Yerel.IslemYolu(pid);
            return yol == null ? null : Sahip(uygulamalar, yol, pid);
        }

        /// <summary>Bağlantının kimliği: karşı adres ve bizim kapımız; IPv4 ve IPv6 için.</summary>
        internal static string Kimlik(byte[] p, int ip, bool giden)
        {
            bool v6 = p[0] >> 4 == 6;
            return BitConverter.ToString(p, v6 ? (giden ? 24 : 8) : (giden ? 16 : 12), v6 ? 16 : 4) + "/" + Paket.Oku16(p, giden ? ip : ip + 2);
        }

        void YemGonder(IntPtr h, byte[] p, byte[] adres, int ip, int veri)
        {
            int uzaklik, omur = YemOmru; uint g;
            lock (siteKilidi) if (uzakliklar.TryGetValue(Paket.Oku32(p, 16), out uzaklik)) omur = Math.Min(omur, uzaklik - 2);
            if (omur < 3) return; // sunucu çok yakın: yem ona ulaşır ve bağlantıyı bozar
            byte[] yem = Paket.Yem(p, ip, veri, omur);
            var a = (byte[])adres.Clone();
            Yerel.WinDivertHelperCalcChecksums(yem, (uint)yem.Length, a, 0);
            Yerel.WinDivertSend(h, yem, (uint)yem.Length, out g, a);
        }

        /// <summary>Sunucunun uzaklığını öğrenir; dokunulmamış bir açılış hatta kesildiyse adresi sonraki deneme için işaretler.</summary>
        bool CevapPaketi(IntPtr h, byte[] p, int boy, byte[] adres)
        {
            int ip = Paket.IpBoyu(p, boy, 6);
            if (ip < 0 || boy < ip + 20) return true;
            bool v6 = p[0] >> 4 == 6;
            uint uzak = v6 ? 0 : Paket.Oku32(p, 12);
            lock (siteKilidi)
            {
                if ((p[ip + 13] & 0x04) == 0)
                {
                    if (!adresler.Contains(uzak) && !kesilenler.Contains(uzak)) return true;
                    if (uzakliklar.Count > EnCokKayit) uzakliklar.Clear();
                    uzakliklar[uzak] = Paket.Uzaklik(p[8]);
                    return true;
                }
                Dokunulmayan d; string k = Kimlik(p, ip, false);
                if (!dokunulmayanlar.TryGetValue(k, out d)) { Gunluk.Kesilme(p, ip, "was already split or not watched"); return true; }
                dokunulmayanlar.Remove(k);
                if (unchecked(Environment.TickCount - d.An) > 2000) return true;
                // Sunucu cevap verdikten sonra kapanan sıradan bağlantı engel değildir: engel, sunucudan tek bayt gelmeden keser.
                if (Paket.Oku32(p, ip + 4) != d.Onay) { Gunluk.Kesilme(p, ip, "the server had answered, not counted as a block"); return true; }
                Gunluk.Kesilme(p, ip, "LEARNED AS BLOCKED, the next attempt will be split");
                if (kesilenler.Count > EnCokKayit) kesilenler.Clear();
                if (kesilen6.Count > EnCokKayit) kesilen6.Clear();
                if (kesilenAdlar.Count > EnCokKayit) kesilenAdlar.Clear();
                if (d.Ad != null) kesilenAdlar.Add(d.Ad);
                if (v6) kesilen6.Add(BitConverter.ToString(p, 8, 16)); else kesilenler.Add(uzak);
            }
            return true;
        }

        /// <summary>Tiki kapalı bir uygulamanın açılış paketi. Düzeltilmiş bir siteye gidiyorsa kesilir, yoksa dokunulmaz.</summary>
        bool TikiKapali(byte[] p, int boy, byte[] adres, int ip, int veri)
        {
            if (!AdresVar(Paket.Oku32(p, 16))) return false;
            string ad = Paket.SiteAdi(p, veri, boy);
            if (ad != null)
            {
                // Aynı adreste engelsiz siteler de olabilir; karar adrese değil ada göre.
                if (!SiteVar(ad)) return false;
                Kes(p, ip, adres, (uint)(boy - veri), 0);
                return true;
            }
            Eslestir(p, boy, adres, ip, veri, ilkler, devamlar); // ad ikinci pakette
            return false;
        }

        bool DevamPaketi(IntPtr h, byte[] p, int boy, byte[] adres)
        {
            int ip = Paket.IpBoyu(p, boy, 6), veri = Paket.TcpVeri(p, boy, ip);
            if (veri >= 0 && AdresVar(Paket.Oku32(p, 16))) Eslestir(p, boy, adres, ip, veri, devamlar, ilkler);
            return true;
        }

        /// <summary>Açılışın iki yarısı hangi sırayla gelirse gelsin birleştirir; site düzeltilmişlerdense bağlantıyı keser.</summary>
        void Eslestir(byte[] p, int boy, byte[] adres, int ip, int veri, Dictionary<ulong, Yarim> benim, Dictionary<ulong, Yarim> oteki)
        {
            var y = new Yarim { P = new byte[boy], Adres = (byte[])adres.Clone(), Ip = ip, Veri = veri, An = Environment.TickCount };
            Buffer.BlockCopy(p, 0, y.P, 0, boy);
            ulong anahtar = Anahtar(p, 16, ip);
            Yarim diger;
            lock (siteKilidi)
            {
                if (!oteki.TryGetValue(anahtar, out diger)) { Eskit(benim, y.An); benim[anahtar] = y; return; }
                oteki.Remove(anahtar);
            }
            Yarim ilk = benim == ilkler ? y : diger, son = benim == ilkler ? diger : y;
            int n1 = ilk.P.Length - ilk.Veri, n2 = son.P.Length - son.Veri;
            if (unchecked(Paket.Oku32(ilk.P, ilk.Ip + 4) + (uint)n1) != Paket.Oku32(son.P, son.Ip + 4)) return;
            var tam = new byte[n1 + n2];
            Buffer.BlockCopy(ilk.P, ilk.Veri, tam, 0, n1);
            Buffer.BlockCopy(son.P, son.Veri, tam, n1, n2);
            string ad = Paket.SiteAdi(tam, 0, tam.Length);
            if (ad != null && SiteVar(ad)) Kes(son.P, son.Ip, son.Adres, (uint)n2, (uint)n2);
        }

        static void Eskit(Dictionary<ulong, Yarim> d, int simdi)
        {
            var eski = new List<ulong>();
            foreach (var k in d) if (unchecked(simdi - k.Value.An) > 3000) eski.Add(k.Key);
            foreach (ulong k in eski) d.Remove(k);
            if (d.Count > 256) d.Clear();
        }

        /// <summary>Bağlantıyı iki uçta da kapatır. Program, engel sisteminin kestiği bağlantıyla aynı hatayı görür.</summary>
        void Kes(byte[] p, int ip, byte[] adres, uint boy, uint sunucuyaUlasan)
        {
            uint sira = Paket.Oku32(p, ip + 4), onay = Paket.Oku32(p, ip + 8), g;
            var giden = (byte[])adres.Clone(); giden[10] = (byte)(giden[10] & ~0x01);  // Sniffed
            var gelen = (byte[])giden.Clone(); gelen[10] = (byte)(gelen[10] & ~0x02);  // Outbound
            byte[] programa = Paket.Kapat(p, ip, true, onay, unchecked(sira + boy));
            byte[] sunucuya = Paket.Kapat(p, ip, false, unchecked(sira + sunucuyaUlasan), onay);
            Yerel.WinDivertHelperCalcChecksums(programa, 40, gelen, 0);
            Yerel.WinDivertHelperCalcChecksums(sunucuya, 40, giden, 0);
            lock (kilit)
            {
                if (tls == Gecersiz) return;
                Yerel.WinDivertSend(tls, programa, 40, out g, gelen);
                Yerel.WinDivertSend(tls, sunucuya, 40, out g, giden);
            }
        }

        void Gorundu(Uygulama u)
        {
            var g = gorulenler;
            lock (g) if (!calisiyor || !g.Add(u)) return;
            var olay = Goruldu;
            if (olay != null) try { olay(u); } catch (Exception) { }
        }

        /// <summary>Düzeltilmiş sitelere QUIC kapalıdır; tarayıcı kendiliğinden TCP'ye döner ve tik orada uygulanır.</summary>
        bool QuicPaketi(IntPtr h, byte[] p, int boy, byte[] adres)
        {
            int ip = Paket.IpBoyu(p, boy, 17);
            if (ip < 0 || boy < ip + 8) return false;
            bool v6 = p[0] >> 4 == 6, kapat = !v6 && AdresVar(Paket.Oku32(p, 16));
            uint pid = Yerel.UdpSahibi(Paket.Oku16(p, ip), v6);
            string yol = pid == 0 ? null : Yerel.IslemYolu(pid);
            var u = yol == null ? null : Sahip(uygulamalar, yol, pid);
            Gunluk.Quic(v6, yol, u, kapat);
            if (u != null && !kapat) Gorundu(u);
            return kapat;
        }

        /// <summary>Bağlantının kimliği: karşı adres ve bizim kapı numaramız.</summary>
        static ulong Anahtar(byte[] p, int uzak, int kapi) { return ((ulong)Paket.Oku32(p, uzak) << 16) | (uint)Paket.Oku16(p, kapi); }

        bool Engelli(uint a) { lock (siteKilidi) return adresler.Contains(a) || kesilenler.Contains(a); }
        bool AdresVar(uint a) { lock (siteKilidi) return adresler.Contains(a); }
        bool SiteVar(string ad) { lock (siteKilidi) return siteler.Contains(ad.ToLowerInvariant()); }

        void SiteyiEkle(byte[] cevap)
        {
            string ad = Dns.SoruAdi(cevap);
            lock (siteKilidi)
            {
                if (siteler.Count > EnCokKayit || adresler.Count > EnCokKayit) { siteler.Clear(); adresler.Clear(); }
                siteler.Add(ad);
                foreach (byte[] a in Dns.Adresler(cevap)) if (a.Length == 4) adresler.Add(Paket.Oku32(a, 0));
            }
        }

        bool SoruPaketi(IntPtr h, byte[] p, int boy, byte[] adres)
        {
            string k = SoruAnahtari(p, boy, true);
            if (k == null) return true;
            lock (siteKilidi)
            {
                if (sorular.Count > 4096) sorular.Clear();
                sorular[k] = Environment.TickCount;
            }
            return true;
        }

        bool Soruldu(string k)
        {
            int an;
            lock (siteKilidi) return sorular.TryGetValue(k, out an) && unchecked(Environment.TickCount - an) < 10000;
        }

        /// <summary>Soruyu cevabıyla eşleştiren kimlik: DNS sunucusu, bizim kapımız ve soru numarası.</summary>
        internal static string SoruAnahtari(byte[] p, int boy, bool giden)
        {
            int ip = Paket.IpBoyu(p, boy, 17);
            if (ip < 0 || boy < ip + 10) return null;
            bool v6 = p[0] >> 4 == 6;
            int sunucu = v6 ? (giden ? 24 : 8) : (giden ? 16 : 12);
            return BitConverter.ToString(p, sunucu, v6 ? 16 : 4) + BitConverter.ToString(p, ip + (giden ? 0 : 2), 2) + BitConverter.ToString(p, ip + 8, 2);
        }

        bool DnsPaketi(IntPtr h, byte[] p, int boy, byte[] adres)
        {
            if (uygulamalar.Length == 0) return false;
            int ip = Paket.IpBoyu(p, boy, 17);
            if (ip < 0 || boy < ip + 8) return false;
            var mesaj = new byte[boy - ip - 8];
            Buffer.BlockCopy(p, ip + 8, mesaj, 0, mesaj.Length);
            if (!Dns.SahteMi(mesaj)) { Gunluk.Say("DNS answers: clean"); return false; }
            if (Interlocked.Increment(ref dnsIsleri) > EnCokDnsIsi) { Interlocked.Decrement(ref dnsIsleri); return false; }

            var paket = new byte[boy]; Buffer.BlockCopy(p, 0, paket, 0, boy);
            var a = (byte[])adres.Clone();
            ThreadPool.QueueUserWorkItem(delegate
            {
                byte[] giden = paket;
                try
                {
                    // Sorunun kopyası bir an geç işlenebilir. Hiç sorulmamışsa cevap olduğu gibi geçer, Windows zaten atar.
                    string k = SoruAnahtari(paket, paket.Length, false);
                    for (int i = 0; i < 10 && !Soruldu(k); i++) Thread.Sleep(5);
                    byte[] dogru = Soruldu(k) ? Dns.DogrusunuSor(mesaj) : null;
                    Gunluk.Say("DNS answers: FORGED, " + (dogru == null ? "COULD NOT CORRECT" : "corrected"));
                    if (dogru != null)
                    {
                        SiteyiEkle(dogru); // cevap programa ulaşmadan önce
                        giden = Paket.UdpDegistir(paket, ip, dogru);
                        Yerel.WinDivertHelperCalcChecksums(giden, (uint)giden.Length, a, 0);
                    }
                }
                catch (Exception) { giden = paket; }
                finally { Interlocked.Decrement(ref dnsIsleri); }
                lock (kilit)
                {
                    uint g;
                    if (dns == h) Yerel.WinDivertSend(h, giden, (uint)giden.Length, out g, a);
                }
            });
            return true;
        }
    }
}
