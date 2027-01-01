// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Ücretsizdir. Dilediğiniz gibi kullanabilir, resmi paketi paylaşabilir ve kodu inceleyebilirsiniz.
// Satılması, başkasının eseri gibi gösterilmesi, sahibinin adının ya da destek bağlantısının kaldırılması veya değiştirilmesi yasaktır. Koşullar: LICENSE
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace Underpass
{
    class Uygulama
    {
        public string Ad { get; set; }
        public bool Aktif { get; set; }
        public bool Hazir { get; set; }
        public List<string> Yollar { get; set; }
        public List<string> Dosyalar { get; set; }

        public Uygulama() { Yollar = new List<string>(); Dosyalar = new List<string>(); }

        public Uygulama Kopya()
        {
            return new Uygulama { Ad = Ad, Aktif = Aktif, Hazir = Hazir, Yollar = new List<string>(Yollar), Dosyalar = new List<string>(Dosyalar) };
        }

        public bool Kapsar(string exe)
        {
            foreach (string y in Yollar)
                if (y.IndexOf('*') >= 0 ? Uyar(exe, y, y.EndsWith("\\")) : y.EndsWith("\\") ? exe.StartsWith(y, StringComparison.OrdinalIgnoreCase) : exe.Equals(y, StringComparison.OrdinalIgnoreCase)) return true;
            string ad = exe.Substring(exe.LastIndexOf('\\') + 1);
            foreach (string d in Dosyalar)
                if (Uyar(ad, d, false)) return true;
            return false;
        }

        static bool Uyar(string metin, string kalip, bool basi)
        {
            return Regex.IsMatch(metin, "^" + Regex.Escape(kalip).Replace("\\*", "[^\\\\]*") + (basi ? "" : "$"), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        public static Uygulama Bul(Uygulama[] liste, string exe)
        {
            foreach (var u in liste) if (u.Kapsar(exe)) return u;
            return null;
        }

        public static Uygulama Bul(Uygulama[] liste, string exe, Func<string> baslatan)
        {
            var u = Bul(liste, exe);
            if (u != null || liste.Length == 0) return u;
            string ust = baslatan();
            return ust != null && Yaninda(exe, ust) ? Bul(liste, ust) : null;
        }

        internal static bool Yaninda(string exe, string ust)
        {
            string klasor = ust.Substring(0, ust.LastIndexOf('\\') + 1);
            return klasor.Length > 3 && exe.StartsWith(klasor, StringComparison.OrdinalIgnoreCase) && exe.Substring(klasor.Length).Split('\\').Length <= 4
                && !Regex.IsMatch(exe.Substring(klasor.Length - 1), @"\\(steamapps|games)\\", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        public static Uygulama ExedenYap(string exe)
        {
            exe = Path.GetFullPath(exe);
            string opera = Path.Combine(Path.GetDirectoryName(exe), "opera.exe");
            if (Path.GetFileName(exe).Equals("launcher.exe", StringComparison.OrdinalIgnoreCase) && File.Exists(opera)) exe = opera;
            var u = new Uygulama { Ad = Path.GetFileNameWithoutExtension(exe), Aktif = true };
            string klasor = Path.GetDirectoryName(exe), ust = Path.GetDirectoryName(klasor);
            if ((Path.GetFileName(exe).Equals("Update.exe", StringComparison.OrdinalIgnoreCase) || File.Exists(Path.Combine(klasor, "Update.exe"))) &&
                Directory.Exists(klasor) && Directory.GetDirectories(klasor, "app-*").Length > 0 && !GenisKlasor(klasor)) return KlasordenYap(klasor);
            string sabit = Regex.Match(Path.GetFileName(klasor), @"^(app-|version-|(?=v?\d+\.\d))", RegexOptions.IgnoreCase).Value;
            bool surumlu = ust != null && Regex.IsMatch(Path.GetFileName(klasor), @"^(app-|version-|v?\d+\.\d)", RegexOptions.IgnoreCase);
            u.Yollar.Add(surumlu ? ust.TrimEnd('\\') + "\\" + sabit + "*\\" + Path.GetFileName(exe) : exe);
            if (Path.GetFileName(exe).Equals("steam.exe", StringComparison.OrdinalIgnoreCase)) u.Yollar.Add(klasor + "\\bin\\cef\\*\\steamwebhelper.exe");
            int epic = exe.IndexOf("\\Launcher\\", StringComparison.OrdinalIgnoreCase);
            if (epic >= 0 && Path.GetFileName(exe).Equals("EpicGamesLauncher.exe", StringComparison.OrdinalIgnoreCase)) u.Yollar = new List<string> { exe.Substring(0, epic + 10) };
            return u;
        }

        public static Uygulama KlasordenYap(string klasor)
        {
            klasor = Path.GetFullPath(klasor).TrimEnd('\\');
            var u = new Uygulama { Ad = Path.GetFileName(klasor), Aktif = true };
            u.Yollar.Add(klasor + "\\");
            return u;
        }

        public static bool SistemExe(string exe)
        {
            return exe.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\", StringComparison.OrdinalIgnoreCase)
                || Path.GetFileName(exe).Equals("Underpass.exe", StringComparison.OrdinalIgnoreCase);
        }

        public static bool GenisKlasor(string klasor)
        {
            klasor = Path.GetFullPath(klasor).TrimEnd('\\');
            if (klasor.Length <= 2) return true;
            var genis = new List<string>();
            foreach (var k in new[] { Environment.SpecialFolder.Windows, Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86,
                Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolder.ApplicationData, Environment.SpecialFolder.UserProfile,
                Environment.SpecialFolder.CommonApplicationData, Environment.SpecialFolder.CommonProgramFiles, Environment.SpecialFolder.CommonProgramFilesX86,
                Environment.SpecialFolder.DesktopDirectory, Environment.SpecialFolder.MyDocuments })
                genis.Add(Environment.GetFolderPath(k));
            genis.Add(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\Programs");
            genis.Add(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\WindowsApps");
            genis.Add(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads");
            foreach (string g in genis)
                if (g.Length > 0 && (g.TrimEnd('\\') + "\\").StartsWith(klasor + "\\", StringComparison.OrdinalIgnoreCase))
                    return true;
            return (klasor + "\\").StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\", StringComparison.OrdinalIgnoreCase);
        }
    }

    class Ayarlar
    {
        public bool Acik { get; set; }
        public string Dil { get; set; }
        public string SonDestek { get; set; }
        public string Tema { get; set; }
        public bool GunlukTut { get; set; }
        public bool SurumSorma { get; set; }
        public string GecilenSurum { get; set; }
        public bool MotorAcik { get; set; }
        public DateTime? SonDurus { get; set; }
        public List<Uygulama> Uygulamalar { get; set; }
        [ScriptIgnore] public string OkumaHatasi;

        const string Anahtar = @"SOFTWARE\Underpass", Deger = "Ayarlar";

        public static Ayarlar Oku()
        {
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(Anahtar))
                {
                    string s = k == null ? null : k.GetValue(Deger) as string;
                    bool eskiden = s == null;
                    if (eskiden)
                    {
                        string eski = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Gecit", "ayarlar.json");
                        if (File.Exists(eski) && new FileInfo(eski).Length < 1 << 20) s = File.ReadAllText(eski, Encoding.UTF8);
                    }
                    var a = Coz(s) ?? Varsayilan();
                    if (eskiden) a.GunlukTut = false;
                    return a;
                }
            }
            catch (Exception e)
            {
                if (!(e is IOException || e is UnauthorizedAccessException || e is System.Security.SecurityException)) throw;
                var v = Varsayilan(); v.OkumaHatasi = Underpass.Dil.M("listeOkunamadi", e.Message);
                return v;
            }
        }

        public void Yaz()
        {
            if (OkumaHatasi != null) throw new IOException(Underpass.Dil.M("yazilmadi"));
            using (var k = Registry.LocalMachine.CreateSubKey(Anahtar)) k.SetValue(Deger, Metin());
        }

        internal string Metin() { return new JavaScriptSerializer().Serialize(this); }

        internal static Ayarlar Coz(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            try
            {
                var a = new JavaScriptSerializer().Deserialize<Ayarlar>(s);
                if (a == null || a.Uygulamalar == null) return null;
                foreach (var u in a.Uygulamalar)
                {
                    if (u == null) continue;
                    u.Yollar = u.Yollar ?? new List<string>(); u.Dosyalar = u.Dosyalar ?? new List<string>();
                    u.Yollar.RemoveAll(Gecersiz); u.Dosyalar.RemoveAll(Gecersiz);
                }
                a.Uygulamalar.RemoveAll(u => u == null || string.IsNullOrWhiteSpace(u.Ad) || u.Yollar.Count + u.Dosyalar.Count == 0);
                return a;
            }
            catch (ArgumentException) { return null; }
            catch (InvalidOperationException) { return null; }
        }

        static bool Gecersiz(string y) { return string.IsNullOrWhiteSpace(y) || y.Length > 1024 || y.Split('*').Length > 3; }

        public static Ayarlar Varsayilan()
        {
            string yerel = Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)) + "\\*\\AppData\\Local";
            string p64 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), p86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            var a = new Ayarlar { Acik = true, Uygulamalar = new List<Uygulama>() };
            a.Uygulamalar.Add(new Uygulama
            {
                Ad = "Discord", Aktif = true, Hazir = true,
                Yollar = new List<string> { yerel + "\\Discord\\", yerel + "\\SquirrelTemp\\" },
                Dosyalar = new List<string> { "DiscordSetup*.exe" },
            });
            a.Uygulamalar.Add(new Uygulama
            {
                Ad = "Roblox", Aktif = true, Hazir = true,
                Yollar = new List<string> { yerel + "\\Roblox\\", p64 + "\\Roblox\\", p86 + "\\Roblox\\" },
                Dosyalar = new List<string> { "RobloxPlayerInstaller*.exe", "RobloxPlayerLauncher*.exe", "RobloxStudioInstaller*.exe" },
            });
            return a;
        }
    }
}
