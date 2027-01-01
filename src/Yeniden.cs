// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Underpass
{
    class Islem { public uint Pid, Ust; public string Yol; public DateTime An; }

    /// <summary>Underpass'ten önce açılıp engele takılmış uygulama ve kapatılıp açılacak asıl işlemi (açılamıyorsa null).</summary>
    class Takili
    {
        public Uygulama Uygulama; public Islem Kok;
        /// <summary>Engelsiz bir yere kurulmuş bağlantısı var: büsbütün takılı değil, bir iş yapıyor olabilir.</summary>
        public bool Canli;

        /// <summary>
        /// Kullanıcıya sorulmadan yeniden başlatılabilir mi? Discord açılış ekranında takılır, kaybolacak bir şey yoktur. Ötekiler ancak hiçbir
        /// yere bağlanamıyorsa; Roblox dışındakiler ayrıca yeni açılmışsa: uzun süredir açık olanda kaydedilmemiş iş olabilir.
        /// </summary>
        public bool Kendiliginden(DateTime simdi)
        {
            if (Uygulama.Hazir && Uygulama.Ad == "Discord") return true;
            if (Canli || Path.GetFileName(Kok.Yol).StartsWith("RobloxStudio", StringComparison.OrdinalIgnoreCase)) return false;
            return Uygulama.Hazir || simdi - Kok.An < TimeSpan.FromMinutes(10);
        }
    }

    /// <summary>
    /// Engele takılmış bir uygulamayı kapatıp yeniden açar. Uygulama kendi eski kimliğiyle açılır: Underpass'in yönetici izni ona geçmez.
    /// </summary>
    static class Yeniden
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct Kayit
        {
            public int Boy; public uint Kullanim, Pid; public UIntPtr Yigin; public uint Modul, IsParcacigi, Ust; public int Oncelik; public uint Bayrak;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string Ad;
        }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct Baslangic
        {
            public int Boy; public string Ayrilmis, Masaustu, Baslik; public int X, Y, En, Yukseklik, HarfX, HarfY, Renk, Bayrak; public short Goster, Ek; public IntPtr Ek2, Giris, Cikis, Hata;
        }
        [StructLayout(LayoutKind.Sequential)]
        struct Acilan { public IntPtr Islem, Is; public uint Pid, Tid; }
        delegate bool PencereBak(IntPtr h, IntPtr p);

        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr CreateToolhelp32Snapshot(uint bayrak, uint pid);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool Process32FirstW(IntPtr h, ref Kayit k);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool Process32NextW(IntPtr h, ref Kayit k);
        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr OpenProcess(uint erisim, bool miras, uint pid);
        [DllImport("kernel32.dll")] static extern bool GetProcessTimes(IntPtr h, out long acilis, out long cikis, out long cekirdek, out long kullanici);
        [DllImport("kernel32.dll", SetLastError = true)] static extern bool TerminateProcess(IntPtr h, uint kod);
        [DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr h, uint ms);
        [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
        [DllImport("advapi32.dll", SetLastError = true)] static extern bool OpenProcessToken(IntPtr h, uint erisim, out IntPtr kimlik);
        [DllImport("advapi32.dll", SetLastError = true)] static extern bool DuplicateTokenEx(IntPtr k, uint erisim, IntPtr ozellik, int duzey, int tur, out IntPtr yeni);
        [DllImport("advapi32.dll", SetLastError = true)] static extern bool GetTokenInformation(IntPtr k, int sinif, out int deger, int boy, out int donen);
        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern bool CreateProcessWithTokenW(IntPtr kimlik, uint profil, string yol, StringBuilder komut, uint bayrak, IntPtr ortam, string klasor, ref Baslangic b, out Acilan a);
        [DllImport("userenv.dll", SetLastError = true)] internal static extern bool CreateEnvironmentBlock(out IntPtr ortam, IntPtr kimlik, bool miras);
        [DllImport("userenv.dll")] static extern bool DestroyEnvironmentBlock(IntPtr ortam);
        [DllImport("user32.dll")] static extern bool EnumWindows(PencereBak b, IntPtr p);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, uint mesaj, IntPtr w, IntPtr l);

        const uint BILGI = 0x1000, BITIR = 0x1, BEKLE = 0x100000;
        static readonly IntPtr Gecersiz = new IntPtr(-1);
        // Tarayıcıda sayfayı yenilemek yeter; yeniden başlatmak gizli sekmeleri kaybettirir.
        const string Tarayicilar = @"\\(chrome|brave|msedge|firefox|opera|vivaldi|browser|chromium|zen|librewolf|waterfox|iexplore)\.exe$";

        static DateTime Acilis(uint pid)
        {
            IntPtr h = pid > 4 ? OpenProcess(BILGI, false, pid) : IntPtr.Zero;
            if (h == IntPtr.Zero) return DateTime.MaxValue;
            try { long a, c, k, u; return GetProcessTimes(h, out a, out c, out k, out u) && c == 0 ? DateTime.FromFileTimeUtc(a) : DateTime.MaxValue; }
            finally { CloseHandle(h); }
        }

        static Islem Al(uint pid)
        {
            var an = Acilis(pid); string yol = an == DateTime.MaxValue ? null : Yerel.IslemYolu(pid);
            return yol == null ? null : new Islem { Pid = pid, Ust = Yerel.UstIslem(pid), Yol = yol, An = an };
        }

        /// <summary>Numara başka bir programa geçmiş olabilir; açılış anı da tutmalı.</summary>
        public static bool Yasiyor(Islem i) { return Acilis(i.Pid) == i.An; }

        /// <summary>Uygulamanın en üstteki işlemi. Güvenle kapatılıp aynı şekilde açılamayacaksa null.</summary>
        public static Islem Kok(Uygulama u, uint pid)
        {
            Islem kok = null, ust = null;
            for (int i = 0; i < 8; i++)
            {
                var x = Al(pid);
                if (x == null || (kok != null && x.An > kok.An)) break; // başlatan kapanmış
                if (u.Kapsar(x.Yol)) kok = x;
                else if (kok != null || i > 0) { ust = x; break; }
                pid = x.Ust;
            }
            if (kok == null || Regex.IsMatch(kok.Yol, Tarayicilar, RegexOptions.IgnoreCase) || kok.Yol.IndexOf("\\WindowsApps\\", StringComparison.OrdinalIgnoreCase) >= 0) { Gunluk.Degisince("no main process " + u.Ad, kok == null ? "already closed" : "browser or Store app"); return null; }
            // Steam ya da Epic'in başlattığı oyun kendi başına aynı şekilde açılmaz.
            if (ust != null && !ust.Yol.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\", StringComparison.OrdinalIgnoreCase)) { Gunluk.Degisince("no main process " + u.Ad, "started by another program: " + Path.GetFileName(ust.Yol)); return null; }
            IntPtr k = Kimlik(kok);
            if (k == IntPtr.Zero) { Gunluk.Degisince("no main process " + u.Ad, "runs as administrator or its identity could not be read"); return null; }
            CloseHandle(k);
            return kok;
        }

        /// <summary>İşlemin kimliğinin kopyası. Yönetici olarak çalışıyorsa verilmez: exe'si herkesin yazabildiği bir yerde olabilir.</summary>
        internal static IntPtr Kimlik(Islem i)
        {
            const uint KOPYALA = 0x2, OKU = 0x8, ACABILEN = 0x18B; const int YUKSELTILMIS = 20; // TokenElevation
            IntPtr h = OpenProcess(BILGI, false, i.Pid), k = IntPtr.Zero, yeni;
            if (h == IntPtr.Zero) return IntPtr.Zero;
            try
            {
                int yuksek, d;
                if (!OpenProcessToken(h, KOPYALA | OKU, out k) || !GetTokenInformation(k, YUKSELTILMIS, out yuksek, 4, out d) || yuksek != 0) return IntPtr.Zero;
                return DuplicateTokenEx(k, ACABILEN, IntPtr.Zero, 2, 1, out yeni) ? yeni : IntPtr.Zero;
            }
            finally { if (k != IntPtr.Zero) CloseHandle(k); CloseHandle(h); }
        }

        /// <summary>Kök ve ondan türeyen, aynı uygulamaya ait işlemler. Uygulamadan açılmış tarayıcı gibi başka programlar sayılmaz.</summary>
        internal static List<Islem> Agac(Uygulama u, Islem kok)
        {
            var hepsi = new List<Kayit>();
            IntPtr h = CreateToolhelp32Snapshot(2, 0); // TH32CS_SNAPPROCESS
            if (h != Gecersiz)
            {
                var k = new Kayit { Boy = Marshal.SizeOf(typeof(Kayit)) };
                for (bool var = Process32FirstW(h, ref k); var; var = Process32NextW(h, ref k)) hepsi.Add(k);
                CloseHandle(h);
            }
            var agac = new List<Islem>();
            if (Yasiyor(kok)) agac.Add(kok);
            for (int i = 0; i < agac.Count; i++)
                foreach (var k in hepsi)
                {
                    if (k.Ust != agac[i].Pid || agac.Any(x => x.Pid == k.Pid)) continue;
                    var x2 = Al(k.Pid);
                    if (x2 != null && x2.An >= agac[i].An && u.Kapsar(x2.Yol)) agac.Add(x2);
                }
            return agac;
        }

        static List<IntPtr> Pencereler(List<Islem> agac)
        {
            var l = new List<IntPtr>();
            EnumWindows((w, p) => { uint pid; GetWindowThreadProcessId(w, out pid); if (IsWindowVisible(w) && agac.Any(x => x.Pid == pid)) l.Add(w); return true; }, IntPtr.Zero);
            return l;
        }

        /// <summary>Önce pencerelerine "kapan" der. Penceresi açık kalırsa (ör. "kaydedilsin mi?") zorla denmedikçe dokunmaz.</summary>
        internal static bool Kapat(Uygulama u, Islem kok, bool zorla)
        {
            foreach (var w in Pencereler(Agac(u, kok))) PostMessage(w, 0x0010, IntPtr.Zero, IntPtr.Zero); // WM_CLOSE
            for (int ms = 0; ms < (zorla ? 1500 : 6000); ms += 150)
            {
                Thread.Sleep(150);
                if (Agac(u, kok).Count == 0) break; // penceresini kapatan hâlâ dosya kaydediyor olabilir, süre dolana kadar beklenir
            }
            var kalan = Agac(u, kok);
            if (!zorla && Pencereler(kalan).Count > 0) return false;
            foreach (var i in kalan)
            {
                IntPtr h = OpenProcess(BITIR | BEKLE | BILGI, false, i.Pid);
                if (h == IntPtr.Zero) continue;
                long a, c, k, l;
                if (GetProcessTimes(h, out a, out c, out k, out l) && DateTime.FromFileTimeUtc(a) == i.An) { TerminateProcess(h, 0); WaitForSingleObject(h, 3000); }
                CloseHandle(h);
            }
            return !kalan.Any(Yasiyor);
        }

        public static bool Baslat(Uygulama u, Islem kok, bool zorla)
        {
            IntPtr kimlik = Yasiyor(kok) ? Kimlik(kok) : IntPtr.Zero; // kapanınca kimliği de gider
            if (kimlik == IntPtr.Zero) return false;
            IntPtr ortam = IntPtr.Zero;
            try
            {
                if (!CreateEnvironmentBlock(out ortam, kimlik, false)) { ortam = IntPtr.Zero; return false; } // uygulama kendi kullanıcısının klasörlerini görsün
                if (!Kapat(u, kok, zorla)) return false;
                var b = new Baslangic { Masaustu = "winsta0\\default" }; b.Boy = Marshal.SizeOf(b);
                Acilan a;
                if (!CreateProcessWithTokenW(kimlik, 0, kok.Yol, new StringBuilder("\"" + kok.Yol + "\""), 0x400, ortam, Path.GetDirectoryName(kok.Yol), ref b, out a)) return false;
                CloseHandle(a.Islem); CloseHandle(a.Is);
                return true;
            }
            finally { if (ortam != IntPtr.Zero) DestroyEnvironmentBlock(ortam); CloseHandle(kimlik); }
        }
    }
}
