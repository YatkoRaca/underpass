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
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Underpass
{
    class Bulunan
    {
        public Uygulama Uygulama;
        public string Exe;    // listedeki bir kaydın bunu zaten kapsayıp kapsamadığını anlamak için
        public string Simge;  // Windows'un simgeyi bulduğu ad
    }

    /// <summary>
    /// Bilgisayardaki uygulamaları Başlat menüsünün listesinden (shell:AppsFolder) ve Denetim Masası'ndaki kurulu programlardan
    /// çıkarır. İkincisi, kısayolu exe yerine mağazaya giden Steam ve Epic oyunları içindir. Hiçbir şey kaydedilmez ve gönderilmez.
    /// </summary>
    static class Kesif
    {
        // İnternete bağlanan ama uygulama olmayanlar. Yorumlayıcı eklemek onunla çalışan her şeyi eklemek olur.
        static readonly Regex IstenmeyenExe = new Regex(@"^(unins.*|.*uninstall.*|.*setup|.*installer|update|.*_proxy|python.*|node|java.*|cmd|msiexec|wmplayer|iexplore)\.exe$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        static readonly Regex IstenmeyenAd = new Regex(@"\b(uninstall|kaldır|readme|manual)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        // Windows'la gelen Store uygulamalarından yalnızca iletişim ve oyun olanlar gösterilir.
        static readonly Regex Microsoftun = new Regex(@"_(8wekyb3d8bbwe|cw5n1h2txyewy)!", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        static readonly Regex MicrosofttanGoster = new Regex(@"^(MSTeams|Microsoft\.(GamingApp|OutlookForWindows|MicrosoftOfficeHub|SkypeApp))_", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>Taramayı arka planda yapar. Önce liste, sonra her simge hazır oldukça tek tek bildirilir.</summary>
        public static void Baslat(Action<List<Bulunan>> liste, Action<string, ImageSource> simge, Func<IEnumerable<string>> simgesizler)
        {
            var t = new Thread(() =>
            {
                List<Bulunan> l;
                try { l = Tara(); } catch (Exception) { l = new List<Bulunan>(); } // liste boş kalırsa elle ekleme çalışır
                try
                {
                    liste(l);
                    // Windows yeni açılan programa simgeyi bazen hemen vermez; gelmeyenler biraz sonra yeniden istenir.
                    foreach (int bekle in new[] { 0, 1500, 5000 })
                    {
                        Thread.Sleep(bekle);
                        var kalan = simgesizler().ToList();
                        if (kalan.Count == 0) break;
                        foreach (string s in kalan) { var g = SimgeAl(s, 64) ?? YedekSimge(l, s); if (g != null) simge(s, g); }
                    }
                }
                catch (OperationCanceledException) { } // tarama sürerken programdan çıkıldı
            }) { IsBackground = true, Priority = ThreadPriority.BelowNormal };
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
        }

        /// <summary>Kısayolun logosu alınamadıysa uygulamanın kendi exe'sindeki.</summary>
        static ImageSource YedekSimge(List<Bulunan> l, string ad)
        {
            var b = l.FirstOrDefault(x => x.Simge == ad);
            string exe = b == null ? ad : File.Exists(b.Exe) ? b.Exe : Yeri(b.Uygulama);
            return string.IsNullOrEmpty(exe) ? null : SimgeAl(exe, 64) ?? ExeSimgesi(exe, 64);
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern uint PrivateExtractIcons(string dosya, int sira, int en, int boy, out IntPtr simge, out int kimlik, uint adet, uint bayrak);
        [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr simge);

        /// <summary>Simgeyi Gezgin'e sormadan doğrudan exe'nin içinden okur; yoksa null.</summary>
        internal static ImageSource ExeSimgesi(string exe, int boy)
        {
            IntPtr h = IntPtr.Zero; int kimlik;
            try
            {
                uint n = PrivateExtractIcons(exe, 0, boy, boy, out h, out kimlik, 1, 0);
                if (n == 0 || n == uint.MaxValue || h == IntPtr.Zero) return null;
                var r = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(h, System.Windows.Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                r.Freeze();
                return r;
            }
            catch (Exception) { return null; }
            finally { if (h != IntPtr.Zero) DestroyIcon(h); }
        }

        /// <summary>Elle eklenenin logosu: exe ise kendisi, klasör ise içindeki en büyük exe.</summary>
        internal static string SimgeKaynagi(string yol)
        {
            try
            {
                if (File.Exists(yol)) return yol;
                if (!Directory.Exists(yol)) return null;
                var exe = new DirectoryInfo(yol).GetFiles("*.exe").OrderByDescending(f => f.Length).FirstOrDefault();
                return exe == null ? null : exe.FullName;
            }
            catch (IOException) { return null; } catch (UnauthorizedAccessException) { return null; } catch (ArgumentException) { return null; }
        }

        public static List<Bulunan> Tara()
        {
            var sonuc = new Dictionary<string, Bulunan>(StringComparer.OrdinalIgnoreCase);
            dynamic kabuk = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("13709620-C279-11CE-A49E-444553540000"))); // Shell.Application
            try
            {
                dynamic hepsi = kabuk.NameSpace("shell:AppsFolder");
                if (hepsi == null) BaslatMenusu(sonuc); // Windows 7
                else foreach (dynamic o in hepsi.Items())
                {
                    try
                    {
                        string ad = o.Name, kimlik = o.Path;
                        string kurulum = o.ExtendedProperty("System.AppUserModel.PackageInstallPath") as string;
                        string hedef = o.ExtendedProperty("System.Link.TargetParsingPath") as string;
                        Bulunan b = string.IsNullOrEmpty(kurulum) ? Masaustu(ad, hedef) : Magaza(ad, kimlik, kurulum);
                        if (b == null) continue;
                        b.Simge = "shell:AppsFolder\\" + kimlik;
                        string yol = b.Uygulama.Yollar[0];
                        if (!sonuc.ContainsKey(yol)) sonuc.Add(yol, b);
                    }
                    catch (Exception) { } // bozuk tek kısayol listeyi durdurmaz
                }
            }
            finally { Marshal.FinalReleaseComObject(kabuk); }
            var l = new List<Bulunan>(sonuc.Values);
            try { DenetimMasasi(l); } catch (Exception) { } // okunamazsa Başlat menüsündekiler yeter
            l.Sort((x, y) => string.Compare(x.Uygulama.Ad, y.Uygulama.Ad, StringComparison.CurrentCultureIgnoreCase));
            return l;
        }

        /// <summary>Windows 7'de uygulama listesi klasörü yoktur; Başlat menüsünün kısayolları tek tek okunur.</summary>
        internal static void BaslatMenusu(Dictionary<string, Bulunan> sonuc)
        {
            foreach (var k in new[] { Environment.SpecialFolder.CommonPrograms, Environment.SpecialFolder.Programs })
                foreach (string kisayol in Kisayollar(Environment.GetFolderPath(k)))
                    try
                    {
                        string hedef = KisayolHedefi(kisayol);
                        var b = Masaustu(Path.GetFileNameWithoutExtension(kisayol), hedef);
                        if (b == null || sonuc.ContainsKey(b.Uygulama.Yollar[0])) continue;
                        b.Simge = hedef;
                        sonuc.Add(b.Uygulama.Yollar[0], b);
                    }
                    catch (Exception) { } // bozuk tek kısayol listeyi durdurmaz
        }

        static List<string> Kisayollar(string klasor)
        {
            var l = new List<string>();
            try
            {
                l.AddRange(Directory.GetFiles(klasor, "*.lnk"));
                foreach (string a in Directory.GetDirectories(klasor)) l.AddRange(Kisayollar(a));
            }
            catch (IOException) { } catch (UnauthorizedAccessException) { } catch (ArgumentException) { }
            return l;
        }

        // Denetim Masası'nda görünen ama uygulama olmayanlar: sürücüler, çalışma ortamları, geliştirici araçları.
        static readonly Regex IstenmeyenKurulu = new Regex(@"redistributable|runtime|\b(driver|sürücü\w*|framework|sdk|service|hizmeti|update|python|node\.js|java|jdk|jre)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        static void DenetimMasasi(List<Bulunan> l)
        {
            foreach (var kok in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
                foreach (var bit in new[] { RegistryView.Registry64, RegistryView.Registry32 })
                    using (var ana = RegistryKey.OpenBaseKey(kok, bit))
                    using (var k = ana.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"))
                        foreach (string n in k == null ? new string[0] : k.GetSubKeyNames())
                            try
                            {
                                using (var p = k.OpenSubKey(n))
                                {
                                    if (Convert.ToInt32(p.GetValue("SystemComponent", 0)) == 1 || p.GetValue("ParentKeyName") != null) continue;
                                    var b = Kurulu(p.GetValue("DisplayName") as string, p.GetValue("InstallLocation") as string, p.GetValue("DisplayIcon") as string);
                                    if (b != null && !l.Exists(x => Ayni(x, b))) l.Add(b);
                                }
                            }
                            catch (Exception) { } // bozuk tek kayıt listeyi durdurmaz
        }

        /// <summary>Kısayolun gittiği yer: exe yolu ya da steam:// , com.epicgames.launcher:// gibi bir adres. Bulunamazsa null.</summary>
        internal static string KisayolHedefi(string kisayol)
        {
            if (kisayol.EndsWith(".url", StringComparison.OrdinalIgnoreCase))
                try { var m = new FileInfo(kisayol).Length > 65536 ? null : Regex.Match(File.ReadAllText(kisayol), @"^URL=(.*?)\s*$", RegexOptions.IgnoreCase | RegexOptions.Multiline); return m != null && m.Success ? m.Groups[1].Value : null; }
                catch (IOException) { return null; } catch (UnauthorizedAccessException) { return null; }
            dynamic kabuk = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("13709620-C279-11CE-A49E-444553540000")));
            try { return kabuk.NameSpace(Path.GetDirectoryName(kisayol)).ParseName(Path.GetFileName(kisayol)).ExtendedProperty("System.Link.TargetParsingPath") as string; }
            catch (Exception) { return null; }
            finally { Marshal.FinalReleaseComObject(kabuk); }
        }

        /// <summary>Steam ya da Epic oyununun kısayolundaki adres; oyunun klasörü kurulum kaydından bulunur. Bulunamazsa null.</summary>
        internal static Bulunan MagazaOyunu(string adres)
        {
            string ad = KayitAdi(adres);
            if (ad == null) return null;
            foreach (var kok in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
                foreach (var bit in new[] { RegistryView.Registry64, RegistryView.Registry32 })
                    using (var ana = RegistryKey.OpenBaseKey(kok, bit))
                    using (var p = ana.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\" + ad))
                    {
                        var b = p == null ? null : Kurulu(p.GetValue("DisplayName") as string, p.GetValue("InstallLocation") as string, p.GetValue("DisplayIcon") as string);
                        if (b != null) return b;
                    }
            return null;
        }

        internal static string KayitAdi(string adres)
        {
            var s = Regex.Match(adres ?? "", @"^steam://rungameid/(\d+)", RegexOptions.IgnoreCase);
            if (s.Success) return "Steam App " + s.Groups[1].Value;
            var e = Regex.Match(adres ?? "", @"^com\.epicgames\.launcher://apps/(?:[^?]*(?::|%3A))?([\w-]+)(\?|$)", RegexOptions.IgnoreCase);
            return e.Success ? "EpicGames-" + e.Groups[1].Value : null;
        }

        /// <summary>İkisi aynı programı mı gösteriyor?</summary>
        internal static bool Ayni(Bulunan x, Bulunan b) { return x.Uygulama.Kapsar(b.Exe) || b.Uygulama.Kapsar(x.Exe); }

        internal static Bulunan Kurulu(string ad, string yer, string simge)
        {
            if (string.IsNullOrWhiteSpace(ad) || IstenmeyenKurulu.IsMatch(ad) || IstenmeyenAd.IsMatch(ad)) return null;
            ad = Regex.Replace(ad, @"(\s+v?\d+(\.\d+)+)?(\s*\((x64|x86|64-bit|32-bit)\))?\s*$", "", RegexOptions.IgnoreCase).Trim();
            simge = Regex.Replace(simge ?? "", @",\s*-?\d+$", "").Trim(' ', '"'); yer = (yer ?? "").Trim(' ', '"');
            if (!Regex.IsMatch(simge, @"\.(exe|ico)$", RegexOptions.IgnoreCase) || !Yerelde(simge) || !File.Exists(simge)) simge = null;
            Bulunan b;
            if (Yerelde(yer) && Directory.Exists(yer) && !Uygulama.GenisKlasor(yer) && ExeBul(yer, 3, "") != null)
            {
                var u = Uygulama.KlasordenYap(yer);
                b = new Bulunan { Uygulama = u, Exe = u.Yollar[0] + "x.exe" };
            }
            else b = simge == null || simge.IndexOf("\\Package Cache\\", StringComparison.OrdinalIgnoreCase) >= 0 || simge.IndexOf("\\InstallShield", StringComparison.OrdinalIgnoreCase) >= 0 ? null : Masaustu(ad, simge);
            if (b == null) return null;
            b.Uygulama.Ad = ad; b.Uygulama.Aktif = false; b.Simge = simge ?? ExeBul(yer, 3, ad); // Discord kaydına simge yazmaz
            return b;
        }

        // Program yönetici izniyle çalışır; kayıttaki ağ adresine gidip bilgisayarın kimliğini başkasına sunmasın.
        static bool Yerelde(string yol) { return Regex.IsMatch(yol, @"^[A-Za-z]:\\") && new DriveInfo(yol.Substring(0, 1)).DriveType == DriveType.Fixed; }

        /// <summary>Klasördeki program; birkaç tane varsa adı uygulamanınkiyle başlayanların, onların da en büyüğü.</summary>
        static string ExeBul(string klasor, int derinlik, string ad)
        {
            try
            {
                var exe = new DirectoryInfo(klasor).GetFiles("*.exe").Where(f => !IstenmeyenExe.IsMatch(f.Name)).OrderByDescending(f => f.Name.StartsWith(ad, StringComparison.OrdinalIgnoreCase)).ThenByDescending(f => f.Length).FirstOrDefault();
                if (exe != null) return exe.FullName;
                if (derinlik > 0) foreach (string a in Directory.EnumerateDirectories(klasor)) { string e = ExeBul(a, derinlik - 1, ad); if (e != null) return e; }
            }
            catch (UnauthorizedAccessException) { }
            return null;
        }

        /// <summary>
        /// Listedeki uygulamanın diskteki bir exe'si; bu bilgisayarda yoksa null, bakılamadıysa (çıkarılmış disk, izin) boş. Başlat menüsüne
        /// güvenilmez: Underpass başka bir yönetici hesabıyla açıldıysa Windows o hesabın menüsünü gösterir.
        /// </summary>
        internal static string Yeri(Uygulama u)
        {
            bool bakilamadi = false;
            foreach (string y in u.Yollar)
                try
                {
                    if (!Yerelde(y)) { bakilamadi = true; continue; }
                    foreach (string yol in Ac(y))
                    {
                        string e = !y.EndsWith("\\") ? (File.Exists(yol) ? yol : null) : Directory.Exists(yol) ? ExeBul(yol, 3, u.Ad) : null;
                        if (e != null) return e;
                    }
                }
                catch (IOException) { bakilamadi = true; } catch (UnauthorizedAccessException) { bakilamadi = true; } catch (ArgumentException) { bakilamadi = true; }
            return bakilamadi ? "" : null;
        }

        /// <summary>Yoldaki * yerine diskteki klasör adlarını koyar.</summary>
        static List<string> Ac(string yol)
        {
            var l = new List<string> { yol.Substring(0, 3) };
            foreach (string p in yol.Substring(3).Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries))
                l = p.IndexOf('*') < 0 ? l.ConvertAll(k => Path.Combine(k, p)) : l.Where(Directory.Exists).SelectMany(k => Directory.GetDirectories(k, p)).ToList();
            return l;
        }

        internal static Bulunan Masaustu(string ad, string hedef)
        {
            if (string.IsNullOrEmpty(hedef) || !Regex.IsMatch(hedef, @"^[A-Za-z]:\\.*\.exe$", RegexOptions.IgnoreCase)) return null; // web adresi, belge, steam:// ...
            string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\";
            if (hedef.StartsWith(windows, StringComparison.OrdinalIgnoreCase) || IstenmeyenExe.IsMatch(Path.GetFileName(hedef)) || IstenmeyenAd.IsMatch(ad) || !File.Exists(hedef)) return null;
            var u = Uygulama.ExedenYap(hedef);
            u.Ad = ad; u.Aktif = false;
            return new Bulunan { Uygulama = u, Exe = u.Kapsar(hedef) ? hedef : u.Yollar[0] }; // Opera: launcher.exe değil opera.exe
        }

        internal static Bulunan Magaza(string ad, string kimlik, string kurulum)
        {
            if (Microsoftun.IsMatch(kimlik) && !MicrosofttanGoster.IsMatch(kimlik)) return null;
            if (Uygulama.GenisKlasor(kurulum)) return null;
            var u = Uygulama.KlasordenYap(kurulum);
            // Ad_1.2.3.0_x64__yayıncı: sürüm her güncellemede değişir, ad ve yayıncı aynı kalır.
            var m = Regex.Match(Path.GetFileName(kurulum), @"^([^_]+)_[^_]*_[^_]*_[^_]*_([a-z0-9]{13})$", RegexOptions.IgnoreCase);
            if (m.Success) u.Yollar[0] = Path.GetDirectoryName(kurulum) + "\\" + m.Groups[1].Value + "_*_" + m.Groups[2].Value + "\\";
            u.Ad = ad; u.Aktif = false;
            return new Bulunan { Uygulama = u, Exe = kurulum + "\\x.exe" };
        }

        [ComImport, Guid("BCC18B79-BA16-442F-80C4-8A59C30C463B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IShellItemImageFactory { [PreserveSig] int GetImage(Boyut b, int bayrak, out IntPtr bitmap); }
        [StructLayout(LayoutKind.Sequential)] struct Boyut { public int En, Boy; }
        [StructLayout(LayoutKind.Sequential)]
        struct BitmapBilgisi { public int Boyu, En, Boy; public short Duzlem, Bit; public int Sikistirma, Veri, X, Y, Renk, Onemli, Palet; }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        static extern void SHCreateItemFromParsingName(string ad, IntPtr bos, [MarshalAs(UnmanagedType.LPStruct)] Guid iid, [MarshalAs(UnmanagedType.Interface)] out IShellItemImageFactory oge);
        [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr w);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr w, IntPtr dc);
        [DllImport("gdi32.dll")] static extern int GetDIBits(IntPtr dc, IntPtr bitmap, uint ilk, uint satir, byte[] veri, ref BitmapBilgisi b, uint kullanim);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr h);

        /// <summary>Uygulamanın simgesi; bulunamazsa null. Dönen resim her iş parçacığından kullanılabilir.</summary>
        public static ImageSource SimgeAl(string ad, int boy)
        {
            IShellItemImageFactory oge = null; IntPtr h = IntPtr.Zero, dc = IntPtr.Zero;
            try
            {
                SHCreateItemFromParsingName(ad, IntPtr.Zero, typeof(IShellItemImageFactory).GUID, out oge);
                const int YALNIZ_SIMGE = 0x4;
                if (oge.GetImage(new Boyut { En = boy, Boy = boy }, YALNIZ_SIMGE, out h) != 0 || h == IntPtr.Zero) return null;
                var b = new BitmapBilgisi { Boyu = 40, En = boy, Boy = -boy, Duzlem = 1, Bit = 32 }; // eksi: üstten alta
                var veri = new byte[boy * boy * 4];
                dc = GetDC(IntPtr.Zero);
                if (GetDIBits(dc, h, 0, (uint)boy, veri, ref b, 0) == 0) return null;
                // Çoğu simgenin rengi saydamlıkla çarpılmamış gelir; çarpılmış sayılırsa kenarı tırtıklı görünür.
                bool ham = false;
                for (int i = 0; i < veri.Length && !ham; i += 4) ham = veri[i] > veri[i + 3] || veri[i + 1] > veri[i + 3] || veri[i + 2] > veri[i + 3];
                var r = BitmapSource.Create(boy, boy, 96, 96, ham ? PixelFormats.Bgra32 : PixelFormats.Pbgra32, null, veri, boy * 4);
                r.Freeze();
                return r;
            }
            catch (Exception) { return null; } // simgesiz satır baş harfiyle gösterilir
            finally
            {
                if (dc != IntPtr.Zero) ReleaseDC(IntPtr.Zero, dc);
                if (h != IntPtr.Zero) DeleteObject(h);
                if (oge != null) Marshal.ReleaseComObject(oge);
            }
        }
    }
}
