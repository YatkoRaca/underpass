// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Underpass
{
    /// <summary>Windows ve WinDivert çağrıları.</summary>
    static class Yerel
    {
        public const int AdresBoyu = 80; // sizeof(WINDIVERT_ADDRESS)

        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern IntPtr WinDivertOpen(string filtre, int katman, short oncelik, ulong bayrak);
        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool WinDivertRecv(IntPtr h, byte[] paket, uint boy, out uint okunan, byte[] adres);
        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool WinDivertSend(IntPtr h, byte[] paket, uint boy, out uint giden, byte[] adres);
        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool WinDivertShutdown(IntPtr h, int nasil);
        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool WinDivertClose(IntPtr h);
        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool WinDivertHelperCalcChecksums(byte[] paket, uint boy, byte[] adres, ulong bayrak);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr LoadLibraryEx(string yol, IntPtr bos, uint bayrak);
        [DllImport("kernel32.dll")]
        static extern bool SetProcessWorkingSetSize(IntPtr islem, IntPtr enAz, IntPtr enCok);
        [DllImport("dnsapi.dll")]
        static extern bool DnsFlushResolverCache();
        [DllImport("iphlpapi.dll")]
        static extern uint GetExtendedTcpTable(IntPtr tablo, ref int boy, bool sirali, int aile, int sinif, uint ayrilmis);
        [DllImport("iphlpapi.dll")]
        static extern uint GetExtendedUdpTable(IntPtr tablo, ref int boy, bool sirali, int aile, int sinif, uint ayrilmis);
        [DllImport("iphlpapi.dll")]
        static extern uint SetTcpEntry(byte[] satir);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(uint erisim, bool miras, uint pid);
        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr h);
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern bool QueryFullProcessImageName(IntPtr h, uint bayrak, StringBuilder ad, ref int boy);
        [DllImport("ntdll.dll")]
        static extern int NtQueryInformationProcess(IntPtr h, int sinif, IntPtr[] bilgi, int boy, out int donen);

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr OpenSCManager(string makine, string veritabani, uint erisim);
        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr OpenService(IntPtr yonetici, string ad, uint erisim);
        [DllImport("advapi32.dll", SetLastError = true)]
        static extern bool ControlService(IntPtr servis, uint istek, int[] durum);
        [DllImport("advapi32.dll", SetLastError = true)]
        static extern bool QueryServiceStatus(IntPtr servis, int[] durum);
        [DllImport("advapi32.dll")]
        static extern bool CloseServiceHandle(IntPtr h);

        // Resmî WinDivert 2.2.2-A paketindeki x64 dosyalar.
        const string DllOzeti = "C1E060EE19444A259B2162F8AF0F3FE8C4428A1C6F694DCE20DE194AC8D7D9A2";
        const string SysOzeti = "8DA085332782708D8767BCACE5327A6EC7283C17CFB85E40B03CD2323A90DDC2";
        static readonly List<FileStream> kilitliDosyalar = new List<FileStream>();
        static bool yuklendi;

        /// <summary>Dosyaları doğrular ve program açık kaldıkça değiştirilemesinler diye kilitli tutar.</summary>
        public static void WinDivertYukle(string klasor)
        {
            if (yuklendi) return;
            Denetle(klasor);
            string dll = Path.Combine(asilKlasor, "WinDivert.dll");
            const uint LOAD_LIBRARY_SEARCH_SYSTEM32 = 0x800, LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR = 0x100; const int TANIMIYOR = 87;
            if (LoadLibraryEx(dll, IntPtr.Zero, LOAD_LIBRARY_SEARCH_SYSTEM32 | LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR) == IntPtr.Zero
                // Güncellemesi eksik Windows 7 bu bayrakları tanımaz. Dosya tam yoluyla ve özeti doğrulanmış olarak yüklenir.
                && (Marshal.GetLastWin32Error() != TANIMIYOR || LoadLibraryEx(dll, IntPtr.Zero, 0) == IntPtr.Zero))
                throw new MotorHatasi(Dil.M("dllYuklenemedi", Marshal.GetLastWin32Error()));
            yuklendi = true;
        }

        /// <summary>
        /// Sürücü dosyaları yerinde ve özgün mü? Değilse nedenini söyleyen hata verir. Program açılırken de bakılır: antivirüs sildiyse
        /// kullanıcı bunu anahtarı açmadan öğrenir, sağlamsa dosyalar program kapanana kadar tutulur ve arada silinemez.
        /// </summary>
        public static void Denetle(string klasor)
        {
            if (kilitliDosyalar.Count == 2) return;
            foreach (var f in kilitliDosyalar) f.Dispose();
            kilitliDosyalar.Clear();
            string dll = Path.Combine(klasor, "WinDivert.dll"), sys = Path.Combine(klasor, "WinDivert64.sys");
            // Zip açılmadan çift tıklanınca Windows yalnızca exe'yi geçici klasöre çıkarır.
            if (!File.Exists(dll) && !File.Exists(sys) && !File.Exists(Path.Combine(klasor, "LICENSE.txt")) && klasor.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase))
                throw new MotorHatasi(Dil.M("zipAcilmadi"));
            Dogrula(dll, DllOzeti);
            // Klasöre bağlantı üzerinden gelinmişse bağlantı sonradan başka yere çevrilebilir; sürücü, doğrulanan dosyanın gerçek yerinden yüklenir.
            asilKlasor = Path.GetDirectoryName(Gunluk.SonYol(kilitliDosyalar[0].SafeFileHandle) ?? dll);
            Dogrula(Path.Combine(asilKlasor, "WinDivert64.sys"), SysOzeti);
        }

        /// <summary>Doğrulanan dosyaların, bağlantılar çözüldükten sonraki yeri.</summary>
        internal static string asilKlasor;

        static void Dogrula(string yol, string beklenen)
        {
            string ad = Path.GetFileName(yol), ozet;
            FileStream f = null;
            try
            {
                f = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.Read);
                using (var sha = SHA256.Create()) ozet = BitConverter.ToString(sha.ComputeHash(f)).Replace("-", "");
            }
            catch (Exception e)
            {
                if (f != null) f.Dispose();
                if (!(e is IOException || e is UnauthorizedAccessException)) throw;
                Gunluk.Hata("file " + ad, e);
                if (e is FileNotFoundException) throw new MotorHatasi(Dil.M("dosyaYok", ad), true);
                int h = e.HResult & 0xFFFF; // 225, 226: dosyada virüs var diye açılmadı
                if (h == 225 || h == 226 || e is UnauthorizedAccessException) throw new MotorHatasi(Dil.M("dosyaEngelli", ad), true);
                throw new MotorHatasi(ad + ": " + e.Message);
            }
            if (ozet != beklenen) { f.Dispose(); throw new MotorHatasi(Dil.M("dosyaDegismis", ad)); }
            kilitliDosyalar.Add(f);
        }

        /// <summary>Günlük için: dosya özgün mü?</summary>
        public static bool DosyaSaglam(string yol)
        {
            try
            {
                using (var f = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) using (var sha = SHA256.Create())
                    return BitConverter.ToString(sha.ComputeHash(f)).Replace("-", "") == (yol.EndsWith(".sys", StringComparison.OrdinalIgnoreCase) ? SysOzeti : DllOzeti);
            }
            catch (Exception e) { if (e is IOException || e is UnauthorizedAccessException) return false; throw; }
        }

        [DllImport("kernel32.dll")] static extern ulong GetTickCount64();
        [DllImport("kernel32.dll")] static extern uint GetCurrentProcessId();
        /// <summary>Windows'un kaç milisaniyedir açık olduğu.</summary>
        public static ulong AcikKalma() { return GetTickCount64(); }
        public static uint BuIslem() { return GetCurrentProcessId(); }

        /// <summary>
        /// WinDivert, hatlar kapansa da bilgisayar kapanana kadar yüklü kalır; hile korumaları görebilir. Underpass'in
        /// yüklediği sürücüyü kaldırır, başka bir programın kendi klasöründen yüklediğine dokunmaz.
        /// </summary>
        public static void SurucuyuKaldir(string klasor)
        {
            if (!BizimSurucu(klasor)) return;
            const uint STOP = 1, SERVICE_QUERY_STATUS = 0x4, SERVICE_STOP = 0x20; const int STOPPED = 1;
            IntPtr yonetici = OpenSCManager(null, null, 1), servis = IntPtr.Zero;
            if (yonetici == IntPtr.Zero) return;
            try
            {
                servis = OpenService(yonetici, "WinDivert", SERVICE_QUERY_STATUS | SERVICE_STOP);
                if (servis == IntPtr.Zero) return;
                var durum = new int[7]; // SERVICE_STATUS
                ControlService(servis, STOP, durum);
                // Tam durmadan yeniden açılırsa sürücü yüklenemez.
                for (int i = 0; i < 60 && QueryServiceStatus(servis, durum) && durum[1] != STOPPED; i++) System.Threading.Thread.Sleep(50);
            }
            finally
            {
                if (servis != IntPtr.Zero) CloseServiceHandle(servis);
                CloseServiceHandle(yonetici);
            }
        }

        static bool BizimSurucu(string klasor)
        {
            try
            {
                using (var k = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\WinDivert"))
                {
                    string yol = k == null ? null : k.GetValue("ImagePath") as string;
                    if (yol == null) return false;
                    if (yol.StartsWith(@"\??\")) yol = yol.Substring(4);
                    string yeri = Path.GetDirectoryName(yol);
                    return yeri.Equals((asilKlasor ?? klasor).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)
                        || File.Exists(Path.Combine(yeri, "Underpass.exe")) || File.Exists(Path.Combine(yeri, "Gecit.exe")); // önceki sürümden kalan
                }
            }
            catch (Exception) { return false; }
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern uint RegisterWindowMessageW(string ad);
        [DllImport("user32.dll")] static extern bool ChangeWindowMessageFilter(uint mesaj, uint islem);

        /// <summary>Windows'la birlikte açılınca görev çubuğu henüz hazır olmayabilir; "hazırım" haberi yönetici izniyle çalışan programa da ulaşsın, simge o zaman konur.</summary>
        public static void GorevCubuguHaberiniAl() { ChangeWindowMessageFilter(RegisterWindowMessageW("TaskbarCreated"), 1); } // 1: MSGFLT_ADD

        public static void BellegiBirak() { SetProcessWorkingSetSize(new IntPtr(-1), new IntPtr(-1), new IntPtr(-1)); } // -1: bu işlem

        public static void DnsOnbelleginiTemizle()
        {
            try { DnsFlushResolverCache(); } catch (EntryPointNotFoundException) { }
        }

        /// <summary>Bu yerel port ve uzak adrese sahip TCP bağlantısının işlem numarası; bulunamazsa 0.</summary>
        public static uint TcpSahibi(int yerelPort, int uzakPort, byte[] uzakAdres)
        {
            bool ipv6 = uzakAdres.Length == 16;
            uint pid = TabloAra(yerelPort, uzakPort, uzakAdres, ipv6);
            return pid != 0 || ipv6 ? pid : TabloAra(yerelPort, uzakPort, uzakAdres, true); // çift yığınlı soketler
        }

        static uint TabloAra(int yerelPort, int uzakPort, byte[] adres, bool ipv6)
        {
            byte[] t = TcpTablosu(ipv6);
            int satir = ipv6 ? 56 : 24, yp = ipv6 ? 20 : 8, up = ipv6 ? 44 : 16, pp = ipv6 ? 52 : 20;
            int ua = (ipv6 ? 40 : 16) - adres.Length; // IPv4 adres, IPv6 tablosunda son 4 bayttadır
            for (int s = 4; s + satir <= t.Length; s += satir)
            {
                if (Paket.Oku16(t, s + yp) != yerelPort || Paket.Oku16(t, s + up) != uzakPort) continue;
                int k = 0;
                while (k < adres.Length && t[s + ua + k] == adres[k]) k++;
                uint pid = BitConverter.ToUInt32(t, s + pp);
                if (k == adres.Length && pid != 0) return pid; // 0: kapanmış bağlantının izi
            }
            return 0;
        }

        /// <summary>Uzak adresi ve kurulmuş olup olmadığı koşula uyan bağlantıların sahipleri.</summary>
        public static HashSet<uint> BaglantiSahipleri(Func<byte[], bool, bool> kosul)
        {
            var l = new HashSet<uint>();
            foreach (bool ipv6 in new[] { false, true })
            {
                byte[] t = TcpTablosu(ipv6), a = new byte[ipv6 ? 16 : 4];
                int satir = ipv6 ? 56 : 24;
                for (int s = 4; s + satir <= t.Length; s += satir)
                {
                    Buffer.BlockCopy(t, s + (ipv6 ? 24 : 12), a, 0, a.Length);
                    uint pid = BitConverter.ToUInt32(t, s + satir - 4);
                    if (pid != 0 && kosul(a, t[s + (ipv6 ? 48 : 0)] == 5)) l.Add(pid); // 5: MIB_TCP_STATE_ESTAB
                }
            }
            return l;
        }

        /// <summary>Uzak adresi ve sahibi koşula uyan açık IPv4 bağlantılarını keser.</summary>
        public static void BaglantilariKes(Func<uint, uint, bool> kosul)
        {
            byte[] t = TcpTablosu(false);
            for (int s = 4; s + 24 <= t.Length; s += 24)
            {
                uint pid = BitConverter.ToUInt32(t, s + 20);
                if (pid == 0 || !kosul(Paket.Oku32(t, s + 12), pid)) continue;
                var satir = new byte[20]; // MIB_TCPROW
                Buffer.BlockCopy(t, s, satir, 0, 20);
                satir[0] = 12; satir[1] = satir[2] = satir[3] = 0; // MIB_TCP_STATE_DELETE_TCB
                SetTcpEntry(satir);
            }
        }

        /// <summary>Satır sayısı (4 bayt) ve satırlar.</summary>
        internal static byte[] TcpTablosu(bool ipv6) { return Tablo(ipv6, false); }

        /// <summary>Bu yerel UDP kapısını kullanan işlem; bulunamazsa 0. UDP'de karşı taraf tabloda yazmaz.</summary>
        public static uint UdpSahibi(int kapi, bool ipv6)
        {
            byte[] t = Tablo(ipv6, true);
            int satir = ipv6 ? 28 : 12;
            for (int s = 4; s + satir <= t.Length; s += satir)
                if (Paket.Oku16(t, s + (ipv6 ? 20 : 4)) == kapi) return BitConverter.ToUInt32(t, s + (ipv6 ? 24 : 8));
            return ipv6 ? 0 : UdpSahibi(kapi, true); // çift yığınlı soketler
        }

        static byte[] Tablo(bool ipv6, bool udp)
        {
            const int BAGLANTILAR = 4, UDP_SAHIP = 1; // TCP_TABLE_OWNER_PID_CONNECTIONS, UDP_TABLE_OWNER_PID
            int boy = 32768;
            for (int deneme = 0; deneme < 5; deneme++)
            {
                IntPtr t = Marshal.AllocHGlobal(boy);
                try
                {
                    int aile = ipv6 ? 23 : 2;
                    uint r = udp ? GetExtendedUdpTable(t, ref boy, false, aile, UDP_SAHIP, 0) : GetExtendedTcpTable(t, ref boy, false, aile, BAGLANTILAR, 0);
                    if (r == 122) { boy += 4096; continue; } // tablo arada büyüdü
                    if (r != 0) break;
                    var sonuc = new byte[4 + Marshal.ReadInt32(t) * (udp ? (ipv6 ? 28 : 12) : ipv6 ? 56 : 24)];
                    Marshal.Copy(t, sonuc, 0, sonuc.Length);
                    return sonuc;
                }
                finally { Marshal.FreeHGlobal(t); }
            }
            return new byte[4];
        }

        /// <summary>İşlemi başlatan işlem; bilinmiyorsa 0.</summary>
        public static uint UstIslem(uint pid)
        {
            IntPtr h = pid > 4 ? OpenProcess(0x1000, false, pid) : IntPtr.Zero;
            if (h == IntPtr.Zero) return 0;
            try { var b = new IntPtr[6]; int d; return NtQueryInformationProcess(h, 0, b, IntPtr.Size * 6, out d) == 0 ? (uint)b[5].ToInt64() : 0; }
            finally { CloseHandle(h); }
        }

        /// <summary>İşlemin exe yolu. Gömülü WebView2 pencerelerinde, pencereyi açan asıl programın yolu.</summary>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern uint GetFinalPathNameByHandle(Microsoft.Win32.SafeHandles.SafeFileHandle h, StringBuilder ad, uint boy, uint bayrak);

        /// <summary>Dosya bu bilgisayardaki çalıştırılabilir bir programsa asıl yolu, değilse null (adı .exe olan yazı, DLL, ağdaki dosya).</summary>
        public static string ProgramYolu(string yol)
        {
            try
            {
                // Program yönetici izniyle çalışır; ağ adresine bağlanmasın diye dosya açılmadan önce bakılır.
                if (yol.Length < 4 || yol[1] != ':' || yol[2] != '\\' || !yol.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return null;
                using (var f = new System.IO.FileStream(yol, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite | System.IO.FileShare.Delete))
                using (var o = new System.IO.BinaryReader(f))
                {
                    if (f.Length < 256 || o.ReadUInt16() != 0x5A4D) return null; // MZ
                    f.Position = 60; uint bas = o.ReadUInt32();
                    if (bas > f.Length - 24) return null;
                    f.Position = bas; if (o.ReadUInt32() != 0x4550) return null; // PE
                    f.Position = bas + 6; int bolum = o.ReadUInt16(); f.Position = bas + 20; int ek = o.ReadUInt16(), tur = o.ReadUInt16();
                    if ((tur & 0x2002) != 2) return null; // çalıştırılabilir ve DLL değil
                    for (int i = 0; i < bolum; i++) // yarım inmiş dosyada son bölümler eksiktir
                    {
                        long yer = (long)bas + 24 + ek + i * 40 + 16;
                        if (yer + 8 > f.Length) return null;
                        f.Position = yer; long boy = o.ReadUInt32(), nerede = o.ReadUInt32();
                        if (boy > 0 && nerede + boy > f.Length) return null;
                    }
                    var ad = new StringBuilder(32768);
                    uint n = GetFinalPathNameByHandle(f.SafeFileHandle, ad, (uint)ad.Capacity, 0);
                    string asil = n == 0 || n >= ad.Capacity ? yol : ad.ToString();
                    if (asil.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase)) return null;
                    return asil.StartsWith(@"\\?\", StringComparison.Ordinal) ? asil.Substring(4) : asil;
                }
            }
            catch (System.IO.IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
            catch (ArgumentException) { return null; }
            catch (NotSupportedException) { return null; }
        }

        public static string IslemYolu(uint pid)
        {
            string yol = null;
            for (int i = 0; i < 5 && pid > 4; i++)
            {
                IntPtr h = OpenProcess(0x1000, false, pid); // PROCESS_QUERY_LIMITED_INFORMATION
                if (h == IntPtr.Zero) return yol;
                try
                {
                    var ad = new StringBuilder(520); int boy = ad.Capacity;
                    if (!QueryFullProcessImageName(h, 0, ad, ref boy))
                    {
                        ad = new StringBuilder(32768); boy = ad.Capacity; // çok uzun yol
                        if (!QueryFullProcessImageName(h, 0, ad, ref boy)) return yol;
                    }
                    yol = ad.ToString();
                    if (!yol.EndsWith("\\msedgewebview2.exe", StringComparison.OrdinalIgnoreCase)) return yol;
                    var b = new IntPtr[6]; int d;
                    if (NtQueryInformationProcess(h, 0, b, IntPtr.Size * 6, out d) != 0) return yol;
                    pid = (uint)b[5].ToInt64();
                }
                finally { CloseHandle(h); }
            }
            return yol;
        }
    }

    class MotorHatasi : Exception
    {
        public readonly bool Antivirus; // Windows Güvenliği'ni açan düğme de gösterilir
        public MotorHatasi(string m, bool antivirus = false) : base(m) { Antivirus = antivirus; }
    }
}
