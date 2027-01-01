// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Underpass
{
    /// <summary>Pencereyi yönetici izni olmadan açar, ekleme/silme/tik işlerini dener ve ekran görüntüsü alır.</summary>
    static class EkranTest
    {
        static int hata;
        static void Esit(object b, object g, string ad) { bool ok = Equals(b, g); if (!ok) hata++; Console.WriteLine((ok ? "gecti  " : "KALDI  ") + ad + (ok ? "" : " beklenen=" + b + " gelen=" + g)); }
        static void Cek(Window w, string dosya)
        {
            w.UpdateLayout(); w.Dispatcher.Invoke(new Action(() => { }), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            var k = (FrameworkElement)w.Content; const double o = 1.5;
            var gorsel = new DrawingVisual(); double e = k.ActualWidth, b = k.ActualHeight;
            using (var c = gorsel.RenderOpen()) { c.DrawRectangle(w.Background, null, new Rect(0, 0, e, b)); c.DrawRectangle(new VisualBrush(k) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top }, null, new Rect(k.Margin.Left, k.Margin.Top, k.ActualWidth, k.ActualHeight)); }
            var r = new RenderTargetBitmap((int)(e * o), (int)(b * o), 96 * o, 96 * o, PixelFormats.Pbgra32); r.Render(gorsel);
            var p = new PngBitmapEncoder(); p.Frames.Add(BitmapFrame.Create(r)); using (var f = File.Create(dosya)) p.Save(f);
        }
        static T Ilk<T>(DependencyObject o, Func<T, bool> s) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++) { var c = VisualTreeHelper.GetChild(o, i); if (c is T && s((T)c)) return (T)c; var x = Ilk(c, s); if (x != null) return x; }
            return null;
        }

        static Ayarlar Turkce() { var a = Ayarlar.Varsayilan(); a.Dil = "tr"; return a; }

        /// <summary>Görünen yazılardan sığmayıp kesileni bulur.</summary>
        static void Sigiyor(DependencyObject o, string nerede)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++)
            {
                var c = VisualTreeHelper.GetChild(o, i); var t = c as TextBlock; var g = c as UIElement;
                if (g != null && g.Visibility != Visibility.Visible) continue;
                if (t != null && t.Text != "" && t.TextTrimming == TextTrimming.None)
                {
                    var y = new FormattedText(t.Text, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(t.FontFamily, t.FontStyle, t.FontWeight, t.FontStretch), t.FontSize, Brushes.Black, VisualTreeHelper.GetDpi(t).PixelsPerDip);
                    bool kesik = t.TextWrapping == TextWrapping.NoWrap ? y.Width > t.ActualWidth + 2 : LayoutInformation.GetLayoutClip(t) != null;
                    var ust = VisualTreeHelper.GetParent(t) as FrameworkElement;
                    if (!kesik && ust != null) kesik = LayoutInformation.GetLayoutClip(ust) != null;
                    if (kesik) { hata++; Console.WriteLine("KALDI  sigmiyor (" + nerede + "): " + t.Text); }
                }
                Sigiyor(c, nerede);
            }
        }

        /// <summary>Her dilde, en dar pencerede de yazılar sığıyor mu; bayrak seçince her şey anında değişiyor mu?</summary>
        static void DilDene(string klasor)
        {
            var ay = Turkce(); ay.Uygulamalar.Add(new Uygulama { Ad = "Olmayan", Aktif = true, Yollar = new System.Collections.Generic.List<string> { @"C:\yok-boyle\x.exe" } }); string kaydedilen = null; var p = new Pencere(ay, x => kaydedilen = x.Dil, Bagis.Coz(OrnekBagis));
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            p.BulunanlariGoster(Kesif.Tara().Take(3).ToList()); Simgeler(p); p.DurumuGoster(true); p.KullanimGoster(ay.Uygulamalar[0].Kopya()); Bekle(2200);
            var kutu = (Panel)p.W.FindName("DilListe"); Esit(12, kutu.Children.Count, "on iki bayrak"); Esit(1, kutu.Children.Cast<RadioButton>().Count(x => x.IsChecked == true), "tek bayrak secili");
            foreach (RadioButton b in kutu.Children)
            {
                string kod = (string)b.Tag; b.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, b)); Bekle(120);
                Esit(kod, kaydedilen, "dil kaydedilir (" + kod + ")"); p.DurumuGoster(true); var tk = (Satir)((ItemsControl)p.W.FindName("Liste")).Items[1]; tk.Takili = new Islem(); p.SurumGoster(new Version(1, 10, 2), new Version(1, 0)); Esit(Visibility.Visible, tk.TakiliGorunur, "yeniden baslat dugmesi olculur (" + kod + ")"); Esit(Dil.M("acik"), ((TextBlock)p.W.FindName("Durum")).Text, "yazi degisir (" + kod + ")"); Esit(Dil.M("tespitYok"), ((Satir)((ItemsControl)p.W.FindName("Liste")).Items[2]).Durum, "kurulu olmayan olculur (" + kod + ")");
                Cek(p.W, klasor + "\\dil-" + kod + ".png");
                p.W.Width = 500; p.W.Height = 560; Bekle(50); Sigiyor(p.W, kod + " dar"); Cek(p.W, klasor + "\\dil-" + kod + "-dar.png");
                ay.SonDestek = null; p.GunlukDestek(DateTime.Now); Bekle(1500); Sigiyor(p.W, kod + " destek"); Cek(p.W, klasor + "\\dil-" + kod + "-destek.png"); ((UIElement)p.W.FindName("BagisEkrani")).Visibility = Visibility.Collapsed; p.W.Width = 556; p.W.Height = 790; Bekle(350);
            }
            var acilir = (System.Windows.Controls.Primitives.Popup)p.W.FindName("DilPenceresi"); acilir.IsOpen = true; Bekle(300);
            var icerik = (FrameworkElement)acilir.Child; var r = new RenderTargetBitmap((int)(icerik.ActualWidth * 2), (int)(icerik.ActualHeight * 2), 192, 192, PixelFormats.Pbgra32); r.Render(icerik);
            var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(r)); using (var f = File.Create(klasor + "\\dil-secici.png")) e.Save(f);
            acilir.IsOpen = false; p.W.Close(); Dil.Sec("tr");
        }

        /// <summary>Kurulu olmayan uygulama: karoda söylenir, tiklenemez, kurulunca kendiliğinden geri gelir; kurulum dosyası hep geçer.</summary>
        static void YokDene(string klasor)
        {
            string k = Path.Combine(Path.GetTempPath(), "up-" + Guid.NewGuid().ToString("N")) + "\\"; Directory.CreateDirectory(k + "biri\\AppData");
            try
            {
                var ay = Turkce(); int kayit = 0; ay.Uygulamalar[0].Yollar = new System.Collections.Generic.List<string> { k + "*\\Discord\\" };
                ay.Uygulamalar[1] = new Uygulama { Ad = "Yazi", Aktif = true, Yollar = new System.Collections.Generic.List<string> { Sahte(k + "Yazi\\Yazi.exe") } };
                var p = new Pencere(ay, x => kayit++); p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show(); p.DurumuGoster(true);
                var liste = (ItemsControl)p.W.FindName("Liste"); var s = liste.Items.Cast<Satir>().ToList(); var bos = new System.Collections.Generic.List<Bulunan>();
                Func<int, CheckBox> anahtar = i => { p.W.UpdateLayout(); return Ilk<CheckBox>(liste.ItemContainerGenerator.ContainerFromIndex(i), x => true); };
                Func<string> hal = () => { Bekle(80); var c = anahtar(0); return s[0].Durum + " " + c.IsChecked + " " + c.IsEnabled; };
                Esit("hazır True True", hal(), "tarama bitmeden yok denmez");
                p.BulunanlariGoster(bos); Esit("tespit edilemedi False False", hal(), "kurulu olmayan soylenir ve tiklenemez"); Esit("Visible", "" + s[0].SilGorunur, "kurulu olmayan hazir uygulama da silinebilir"); Esit("hazır True", s[1].Durum + " " + anahtar(1).IsEnabled, "kurulu olan etkilenmez");
                Esit(Dil.M("acikAlt1"), ((TextBlock)p.W.FindName("DurumAlt")).Text, "kurulu olmayan sayilmaz"); Esit(Dil.M("tespitYokAcik"), s[0].DurumIpucu, "ne yapilacagi yazar"); Bekle(1500); Cek(p.W, klasor + "\\10-tespit-yok.png");
                s[0].Tik = false; Esit("True 0", ay.Uygulamalar[0].Aktif + " " + kayit, "secimi degismez"); Esit(true, Uygulama.Bul(ay.Uygulamalar.ToArray(), @"C:\x\DiscordSetup.exe") != null, "kurulum dosyasi yine kapsanir");
                Sahte(k + "biri\\Discord\\Update.exe"); p.BulunanlariGoster(bos); Esit("tespit edilemedi False False", hal(), "kaldirilmis uygulamanin artigi kurulu sayilmaz");
                Sahte(k + "biri\\Discord\\app-1.0\\Discord.exe"); File.WriteAllBytes(k + "biri\\Discord\\app-1.0\\updater_bootstrap.exe", new byte[9000000]); p.BulunanlariGoster(bos); Esit("hazır True True", hal(), "kurulunca tikli geri gelir"); Esit("Collapsed", "" + s[0].SilGorunur, "kurulu hazir uygulama silinmez"); Esit(k + "biri\\Discord\\app-1.0\\Discord.exe", s[0].SimgeAdi, "Baslat menusunde olmasa da logosu bulunur");
                Directory.Delete(k + "biri\\Discord", true); p.BulunanlariGoster(bos); Esit("tespit edilemedi False False", hal(), "kaldirilinca yine soylenir");
                p.GorulduGoster(ay.Uygulamalar[0].Kopya()); Esit("devrede True True", hal(), "baglantisi gorulen kurulu sayilir"); Esit(Dil.M("acikAltN", 2), ((TextBlock)p.W.FindName("DurumAlt")).Text, "sayiya da girer");
                p.DurumuGoster(false); Esit("tespit edilemedi False False", hal(), "kapaninca eski haline doner"); p.DurumuGoster(true); p.KullanimGoster(ay.Uygulamalar[0].Kopya()); Esit("bağlandı True True", hal(), "engeli asan kurulu sayilir");
                File.Delete(k + "Yazi\\Yazi.exe"); p.BulunanlariGoster(bos); Esit("tespit edilemedi Visible", s[1].Durum + " " + s[1].SilGorunur, "elle eklenmis uygulama silinmisse listeden cikarilabilir");
                Esit("", Kesif.Yeri(new Uygulama { Yollar = new System.Collections.Generic.List<string> { "\\\\sunucu\\pay\\x.exe" } }), "ag yoluna bakilmaz, yok da denmez");
                p.W.Close();
                // Silme tuşu gerçekten siler, kaydeder ve yeniden açılınca geri gelmez.
                ay = Turkce(); ay.Uygulamalar[1].Yollar = new System.Collections.Generic.List<string> { k + "*\\Roblox\\" }; kayit = 0;
                p = new Pencere(ay, x => kayit++); p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show(); p.DurumuGoster(true); p.BulunanlariGoster(bos); Bekle(300);
                liste = (ItemsControl)p.W.FindName("Liste"); p.W.UpdateLayout(); Func<Button> silTusu = () => Ilk<Button>(liste.ItemContainerGenerator.ContainerFromIndex(1), x => "Sil".Equals(x.Tag) && x.IsVisible);
                Esit(true, silTusu() != null, "tespit edilemeyen Roblox'ta silme tusu gorunur"); Cek(p.W, klasor + "\\10-tespit-yok-sil.png"); Bas(silTusu()); Bekle(200);
                Esit("0 1", ay.Uygulamalar.Count(x => x.Ad == "Roblox") + " " + kayit, "silinen Roblox listeden cikar ve kaydedilir");
                Esit(0, Ayarlar.Coz(new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ay)).Uygulamalar.Count(x => x.Ad == "Roblox"), "yeniden acilinca geri gelmez");
                var rb = Ayarlar.Varsayilan().Uygulamalar[1]; string rexe = rb.Yollar[0].Replace("*", "biri") + "Versions\\version-1\\RobloxPlayerBeta.exe";
                p.BulunanlariGoster(new System.Collections.Generic.List<Bulunan> { new Bulunan { Uygulama = Uygulama.ExedenYap(rexe), Exe = rexe, Simge = "x" } }); Bekle(100);
                var geri = ((ItemsControl)p.W.FindName("BulunanListe")).Items.Cast<Satir>().Where(x => x.Ad.StartsWith("Roblox")).ToList(); Esit("1 True False", geri.Count + " " + (geri.Count > 0 && geri[0].Uygulama.Hazir) + " " + (geri.Count > 0 && geri[0].Tik), "sonradan kurulunca hazir haliyle, tiksiz sunulur");
                p.W.Close();
            }
            finally { Directory.Delete(k, true); }
        }

        static void Bekle(int ms)
        {
            var c = new System.Windows.Threading.DispatcherFrame(); var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) };
            t.Tick += delegate { t.Stop(); c.Continue = false; }; t.Start(); System.Windows.Threading.Dispatcher.PushFrame(c);
        }
        static void Simgeler(Pencere p)
        {
            foreach (string l in new[] { "Liste", "BulunanListe" }) foreach (Satir s in ((ItemsControl)p.W.FindName(l)).Items) if (s.SimgeAdi != null) s.Simge = Kesif.SimgeAl(s.SimgeAdi, 64);
        }

        /// <summary>README'deki görüntü. Bilgisayardaki gerçek liste görünmesin diye örnek uygulamalarla çekilir.</summary>
        static int Tanitim(string klasor)
        {
            var ay = Turkce(); var p = new Pencere(ay, x => { });
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            string[] goster = { "Discord", "Microsoft Edge", "Roblox Player", "Steam", "Spotify", "Epic Games Launcher", "Brave", "WhatsApp", "XBOX", "Microsoft Teams", "Outlook", "OneDrive", "Microsoft Clipchamp", "Copilot" };
            p.BulunanlariGoster(Kesif.Tara().Where(b => goster.Contains(b.Uygulama.Ad)).ToList()); Simgeler(p);
            p.DilSec("en"); p.DurumuGoster(true); p.KullanimGoster(ay.Uygulamalar[0].Kopya()); Tema.Uygula(p.W, true); Bekle(1500); Cek(p.W, klasor + "\\underpass.png");
            Tema.Uygula(p.W, false); p.DurumuGoster(false); Bekle(600); p.DurumuGoster(true); p.KullanimGoster(ay.Uygulamalar[0].Kopya()); Bekle(1500); Cek(p.W, klasor + "\\underpass-light.png"); p.W.Close(); return 0;
        }

        /// <summary>1.0: tema seçimi, günlük, silinen sürücü dosyası.</summary>
        static void TeshisDene(string klasor)
        {
            // Tema: seçim hemen uygulanır, kaydedilir, yeniden açılınca geri gelir; sahne de değişir.
            var ay = Turkce(); int kayit = 0; ay.Acik = false; var p = new Pencere(ay, x => kayit++, Bagis.Coz(OrnekBagis), new SahteAcilis());
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show(); p.BulunanlariGoster(Kesif.Tara().Where(b => Uygulama.Bul(ay.Uygulamalar.ToArray(), b.Exe ?? "") != null).ToList()); Simgeler(p); p.DurumuGoster(true);
            Func<string, RadioButton> sec = ad => (RadioButton)p.W.FindName(ad); Action<ButtonBase> bas = b => b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, b));
            Func<double> isik = () => { var r = new RenderTargetBitmap(500, 120, 96, 96, PixelFormats.Pbgra32); var g = new DrawingVisual(); using (var c = g.RenderOpen()) { c.DrawRectangle((Brush)p.W.FindResource("Gok"), null, new Rect(0, 0, 500, 120)); c.DrawRectangle((Brush)p.W.FindResource("Ufuk"), null, new Rect(0, 0, 500, 120)); } r.Render(g); var b = new byte[500 * 120 * 4]; r.CopyPixels(b, 2000, 0); return b.Where((x, i) => i % 4 != 3).Average(x => (double)x); };
            Esit("True False False", sec("TemaOto").IsChecked + " " + sec("TemaAcik").IsChecked + " " + sec("TemaKoyu").IsChecked, "baslangicta Windows'unki secili");
            sec("TemaAcik").IsChecked = true; bas(sec("TemaAcik")); double a = isik(); Esit("acik 1", ay.Tema + " " + kayit, "aydinlik secimi kaydedilir"); Bekle(1500); Cek(p.W, klasor + "\\t1-aydinlik.png");
            sec("TemaKoyu").IsChecked = true; bas(sec("TemaKoyu")); double k = isik(); Esit("koyu 2", ay.Tema + " " + kayit, "karanlik secimi kaydedilir"); Bekle(1500); Cek(p.W, klasor + "\\t2-karanlik.png");
            Esit(true, a > 150 && k < 80, "sahne aydinlikta aydinlik (" + (int)a + "), karanlikta karanlik (" + (int)k + ")");
            Esit("koyu True", Ayarlar.Coz(ay.Metin()).Tema + " " + (Ayarlar.Coz("{\"Uygulamalar\":[],\"Tema\":\"sacma\"}") != null), "secim saklanir, bozuk deger sorun cikarmaz"); sec("TemaOto").IsChecked = true; bas(sec("TemaOto")); Esit(null, ay.Tema, "Windows'unkine donulur");

            // Ekran okuyucuya söylenen adlar.
            var grup = (GroupBox)((FrameworkElement)((FrameworkElement)p.W.FindName("TemaListe")).Parent).Parent; Esit(Dil.M("gorunum"), System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(grup).GetName(), "gorunum secenekleri grubunun adi okunur");
            foreach (string t in new[] { "1", "500" }) Esit("Destek ol: $" + t, System.Windows.Automation.AutomationProperties.GetName((DependencyObject)p.W.FindName("Bagis" + t)), "destek dugmesi ne yaptigini soyler");

            // Günlük: tik açar, kapatınca dosya kalır, yeniden açınca üstüne eklenir.
            string yol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Gunluk.DosyaAdi); File.Delete(yol); var tik = (CheckBox)p.W.FindName("AyarGunluk"); var goster = (Button)p.W.FindName("GunlukGoster");
            Gunluk.Yaz("kapaliyken"); Esit("False False Collapsed", Gunluk.Acik + " " + File.Exists(yol) + " " + goster.Visibility, "kapaliyken dosya olusmaz");
            tik.IsChecked = true; bas(tik); Gunluk.Yaz("birinci"); Bekle(1500); Esit("True True Visible", Gunluk.Acik + " " + ay.GunlukTut + " " + goster.Visibility, "tik gunlugu acar");
            tik.IsChecked = false; bas(tik); Esit("False False True", Gunluk.Acik + " " + ay.GunlukTut + " " + File.Exists(yol), "kapaninca dosya kalir"); long boy = new FileInfo(yol).Length; Gunluk.Yaz("arada"); Bekle(1200); Esit(boy, new FileInfo(yol).Length, "kapaliyken yazilmaz");
            tik.IsChecked = true; bas(tik); Gunluk.Yaz("ikinci C:\\Users\\" + Environment.UserName + "\\x.exe " + Environment.MachineName + " D:\\" + Environment.UserName + "_yedek\\x.exe"); Bekle(1500); Gunluk.Kapat("test"); string m = File.ReadAllText(yol);
            Esit("True True False False", m.Contains("birinci") + " " + (m.IndexOf("ikinci") > m.IndexOf("birinci")) + " " + m.Contains("arada") + " " + m.Contains("kapaliyken"), "yeniden acilinca ustune eklenir");
            Esit(false, m.IndexOf(Environment.UserName, StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf(Environment.MachineName, StringComparison.OrdinalIgnoreCase) >= 0, "kullanici ve bilgisayar adi yazilmaz");
            Esit(false, System.Text.RegularExpressions.Regex.Replace(m, @"[A-Za-z]:\\[^;\r\n]*", "").Where(c => "çğıöşüÇĞİÖŞÜ".IndexOf(c) >= 0).Any() && !m.Contains("could not read"), "gunluk Ingilizce");

            // Bağlantı konmuş yere yazılmaz; büyüyen dosyanın eskisi atılır.
            string d = Path.Combine(Path.GetTempPath(), "gecit-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(d); d = Yerel.ProgramYolu(Sahte(d + "\\a.exe")).Replace("\\a.exe", ""); File.WriteAllText(d + "\\hedef.txt", "korunan");
            Func<string, string> dene = y => { try { using (Gunluk.DosyaAc(y)) return "acildi"; } catch (Exception) { return "reddedildi"; } };
            Komut("mklink /H \"" + d + "\\sert.txt\" \"" + d + "\\hedef.txt\""); Esit("True reddedildi", File.Exists(d + "\\sert.txt") + " " + dene(d + "\\sert.txt"), "baska adi olan dosyaya yazilmaz");
            Directory.CreateDirectory(d + "\\asil"); Komut("mklink /J \"" + d + "\\baglanti\" \"" + d + "\\asil\""); Esit("True reddedildi", Directory.Exists(d + "\\baglanti") + " " + dene(d + "\\baglanti\\g.txt"), "baska klasore cikan yola yazilmaz"); Esit("acildi reddedildi", dene(d + "\\yeni.txt") + " " + dene(d + "\\asil"), "olagan dosya acilir, klasor acilmaz"); Esit("korunan", File.ReadAllText(d + "\\hedef.txt"), "hedef degismedi");
            using (var f = Gunluk.DosyaAc(d + "\\uzun.txt")) { var v = System.Text.Encoding.ASCII.GetBytes(string.Concat(Enumerable.Range(0, 1000).Select(i => "satir " + i.ToString("0000") + "\r\n"))); f.Write(v, 0, v.Length); Gunluk.Kirp(f, 100); }
            string uz = File.ReadAllText(d + "\\uzun.txt"); Esit("True True True", uz.StartsWith("satir 0") + " " + uz.EndsWith("satir 0999\r\n") + " " + (uz.Length <= 100), "dolunca yalniz son satirlar kalir");

            // Sürücü dosyaları: silinmiş, değişmiş, zip'in içinden açılmış.
            Func<string> denetle = () => { try { Yerel.Denetle(d); return "saglam"; } catch (MotorHatasi e) { return e.Antivirus + " " + e.Message; } }; string buradan = AppDomain.CurrentDomain.BaseDirectory;
            Esit("False " + Dil.M("zipAcilmadi"), denetle(), "zip'in icinden acilmis"); File.WriteAllText(d + "\\LICENSE.txt", ""); Esit("True " + Dil.M("dosyaYok", "WinDivert.dll"), denetle(), "silinmis kutuphane");
            File.Copy(buradan + "WinDivert.dll", d + "\\WinDivert.dll"); Esit("True " + Dil.M("dosyaYok", "WinDivert64.sys"), denetle(), "antivirusun sildigi surucu adiyla soylenir"); File.WriteAllText(d + "\\WinDivert64.sys", "bozuk"); Esit("False " + Dil.M("dosyaDegismis", "WinDivert64.sys"), denetle(), "degismis surucu");
            File.Delete(d + "\\WinDivert64.sys"); File.Copy(buradan + "WinDivert64.sys", d + "\\WinDivert64.sys"); Komut("mklink /J \"" + d + "-b\" \"" + d + "\""); string gercek = d; d = gercek + "-b"; Esit("saglam " + gercek, denetle() + " " + Yerel.asilKlasor, "dosya geri gelince duzelir, baglantidan gelinse de surucu gercek yerinden yuklenir"); d = gercek; Komut("rmdir \"" + d + "-b\""); bool silindi = true; try { File.Delete(d + "\\WinDivert64.sys"); } catch (Exception) { silindi = false; } Esit(false, silindi, "program acikken surucu silinemez");
            foreach (string kod in Dil.Kodlar) { p.DilSec(kod); p.HataGoster(Dil.M("dosyaYok", "WinDivert64.sys"), true); Bekle(120); Sigiyor(p.W, kod + " uyari"); Esit(true, ((UIElement)p.W.FindName("HataDugme")).IsVisible, "Windows Guvenligi dugmesi (" + kod + ")"); if (kod == "tr" || kod == "en" || kod == "ar") Cek(p.W, klasor + "\\t3-uyari-" + kod + ".png"); }
            p.HataGoster("x", false); Esit(false, ((UIElement)p.W.FindName("HataDugme")).IsVisible, "baska hatada dugme cikmaz"); p.W.Close();
        }

        /// <summary>Sahnenin kalabalık, dar, geniş ve açık temalı halleri. Yalnız sahneye bakmak içindir.</summary>
        static int SahneDene(string klasor)
        {
            var ay = Turkce(); var p = new Pencere(ay, x => { });
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            p.BulunanlariGoster(Kesif.Tara().Where(b => b.Uygulama.Ad != "Discord").ToList()); Simgeler(p); p.DurumuGoster(true); Bekle(900); Cek(p.W, klasor + "\\s1-discord-yok.png");
            var bul = ((ItemsControl)p.W.FindName("BulunanListe")).Items; for (int i = 0; i < 7; i++) ((Satir)bul[1]).Aktif = true;
            p.DurumuGoster(true); Bekle(1700); Cek(p.W, klasor + "\\s2-uzun-sira.png");
            foreach (var u in ay.Uygulamalar.Skip(2).Take(5).ToList()) p.KullanimGoster(u.Kopya()); Bekle(600); Cek(p.W, klasor + "\\s3-toplu-gecis.png"); Bekle(2500); Cek(p.W, klasor + "\\s3b-toplu-gecis.png"); Bekle(6500); Cek(p.W, klasor + "\\s4-kalabalik.png");
            p.W.Width = 476; Bekle(1200); Cek(p.W, klasor + "\\s5-dar.png"); p.W.Width = 900; Bekle(1200); Cek(p.W, klasor + "\\s6-genis.png");
            p.DurumuGoster(false); Bekle(600); Cek(p.W, klasor + "\\s7-kapandi.png"); p.W.Close(); return 0;
        }

        const string OrnekBagis = "{\"Sayfa\":\"https://ornek.test/\"}";

        /// <summary>Destek ekranı kare kare: açılış, geri sayım, düğmenin açılması.</summary>
        static int DestekFilmi(string klasor)
        {
            var p = new Pencere(Turkce(), x => { }, Bagis.Coz(OrnekBagis));
            p.W.ShowInTaskbar = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show(); p.W.Activate();
            p.BulunanlariGoster(Kesif.Tara()); Simgeler(p); p.DurumuGoster(true); Tema.Uygula(p.W, true); Bekle(600);
            var s = System.Diagnostics.Stopwatch.StartNew(); bool acildi = false; Console.WriteLine("pencere onde: " + p.W.IsActive);
            while (s.ElapsedMilliseconds < 14500) { if (!acildi && s.ElapsedMilliseconds > 7600) { acildi = true; p.GunlukDestek(DateTime.Now); } Cek(p.W, klasor + "\\" + s.ElapsedMilliseconds.ToString("00000") + ".png"); Bekle(15); }
            p.W.Close(); return 0;
        }

        /// <summary>Çalıştırılabilir gerçek bir program: bu testin kendi kopyası.</summary>
        static string Sahte(string yol) { Directory.CreateDirectory(Path.GetDirectoryName(yol)); File.Copy(System.Reflection.Assembly.GetExecutingAssembly().Location, yol, true); return yol; }
        static void Komut(string s) { using (var c = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c " + s) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true })) { c.StandardOutput.ReadToEnd(); c.WaitForExit(); } }

        /// <summary>Saçma dosyalar reddedilir; geçerli ama programın kendisinin bulamadığı exe'ler eklenir ve çalışınca tanınır.</summary>
        static void ExeDene(Pencere p, Ayarlar ay, string d)
        {
            int n = ay.Uygulamalar.Count; string k = d + "-exe\\"; Directory.CreateDirectory(k); Func<string> hataYazi = () => ((TextBlock)p.W.FindName("HataMetni")).Text;
            string test = System.Reflection.Assembly.GetExecutingAssembly().Location, win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            File.WriteAllText(k + "bos.exe", ""); File.WriteAllText(k + "yazi.exe", new string('a', 5000)); File.WriteAllText(k + "MZ.exe", "MZ" + new string('\0', 3000)); File.WriteAllBytes(k + "yarim.exe", File.ReadAllBytes(test).Take(300).ToArray()); File.WriteAllBytes(k + "yarisi.exe", File.ReadAllBytes(test).Take((int)new FileInfo(test).Length / 2).ToArray());
            File.Copy(win + "\\System32\\version.dll", k + "dll.exe"); File.Copy(test, k + "resim.png"); Directory.CreateDirectory(k + "klasor.exe");
            foreach (string s in new[] { "bos.exe", "yazi.exe", "MZ.exe", "yarim.exe", "yarisi.exe", "dll.exe", "resim.png", "klasor.exe", "hic-yok.exe" }) { p.ExeEkle(k + s); Esit(n + " True", ay.Uygulamalar.Count + " " + (hataYazi() == Dil.M("exeDegil")), "sacma dosya reddedilir: " + s); }
            foreach (string s in new[] { @"\\ornek.test\p\a.exe", "a.exe", @"C:a.exe", @"\\.\pipe\a.exe", @"C:\a|b.exe" }) { var sure = System.Diagnostics.Stopwatch.StartNew(); p.ExeEkle(s); Esit(n + " True True", ay.Uygulamalar.Count + " " + (hataYazi() == Dil.M("exeDegil")) + " " + (sure.ElapsedMilliseconds < 500), "sacma yol reddedilir: " + s); }
            foreach (string s in new[] { win + "\\System32\\svchost.exe", win + "\\explorer.exe", win.ToUpperInvariant() + "\\system32\\CMD.EXE", Sahte(k + "Underpass.exe") }) { p.ExeEkle(s); Esit(n + " True", ay.Uygulamalar.Count + " " + (hataYazi() == Dil.M("exeOlmaz")), "sistem programi reddedilir: " + Path.GetFileName(s)); }
            Komut("mklink /J \"" + k + "baglanti\" \"" + k + "asil yer\"");
            string[] yerler = { "düz.exe", "Boşluklu Klasör (2)\\Şahin & Ğüç [v2] 'x'.exe", "游戏\\игра.exe", "sürüm\\app-4.2.1\\guncel.exe", "nokta.li.ad.exe", "BUYUK.EXE", new string('u', 60) + "\\" + new string('z', 60) + ".exe" };
            var ekle = yerler.Select(y => new[] { Sahte(k + y), k + y }).ToList(); string asil = Sahte(k + "asil yer\\gizli.exe"); ekle.Add(new[] { asil, k + "baglanti\\gizli.exe" });
            foreach (var e in ekle)
            {
                p.ExeEkle(e[1]); n++; var u = ay.Uygulamalar.Last();
                // Çalıştırılır ve Windows'un bildirdiği yol, motorun baktığı gibi listede aranır.
                using (var c = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e[1], "x bekle") { UseShellExecute = false, CreateNoWindow = true }))
                {
                    string yol = Yerel.IslemYolu((uint)c.Id); c.WaitForExit();
                    Esit(n + " True True", ay.Uygulamalar.Count + " " + u.Aktif + " " + (Uygulama.Bul(new[] { u }, yol) == u), "bulunamayan exe eklenir ve calisinca taninir: " + e[1].Substring(k.Length));
                }
                p.ExeEkle(e[1]); Esit(n, ay.Uygulamalar.Count, "  ikinci kez eklenmez");
            }
            Komut("rmdir \"" + k + "baglanti\"");
        }

        /// <summary>Hareketi kare kare çeker: soldan birinin sıraya yürüyüşü, açılış, iki geçiş. Dosya adı saniyenin binde biridir.</summary>
        static int Film(string klasor, bool hepsi)
        {
            var ay = Turkce(); var p = new Pencere(ay, x => { });
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            string[] goster = { "Discord", "Microsoft Edge", "Roblox Player", "Steam", "Spotify", "Epic Games Launcher", "Brave", "WhatsApp", "XBOX", "Microsoft Teams", "Outlook", "OneDrive", "Microsoft Clipchamp", "Copilot" };
            p.BulunanlariGoster(Kesif.Tara().Where(b => hepsi || goster.Contains(b.Uygulama.Ad)).ToList()); Simgeler(p); p.DilSec("en"); p.DurumuGoster(false); Tema.Uygula(p.W, true); Bekle(900);
            var s = System.Diagnostics.Stopwatch.StartNew(); int adim = 0;
            while (s.ElapsedMilliseconds < 9800)
            {
                if (adim == 0 && s.ElapsedMilliseconds > 400) { adim++; ((ItemsControl)p.W.FindName("BulunanListe")).Items.Cast<Satir>().First(x => x.Ad == "Steam").Aktif = true; }
                if (adim == 1 && s.ElapsedMilliseconds > 2300) { adim++; p.DurumuGoster(true); }
                if (adim == 2 && s.ElapsedMilliseconds > 3800) { adim++; p.KullanimGoster(ay.Uygulamalar[0].Kopya()); }
                if (adim == 3 && s.ElapsedMilliseconds > 6300) { adim++; p.KullanimGoster(ay.Uygulamalar[1].Kopya()); }
                Cek(p.W, klasor + "\\" + s.ElapsedMilliseconds.ToString("00000") + ".png"); Bekle(15);
            }
            p.W.Close(); return 0;
        }

        /// <summary>Engele takılmış programın taklidi: alt işlemi sahte adrese bağlanmayı bekler. "pencere" olanı kapatılmak istenince açık kalır.</summary>
        static int TakilanProgram(string tur)
        {
            if (tur == "takil-ust") using (System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(System.Reflection.Assembly.GetExecutingAssembly().Location, "x takil-alt") { UseShellExecute = false, CreateNoWindow = true })) { }
            if (tur == "takil-pencere") { var w = new Window { Title = "Kaydedilsin mi?", Width = 200, Height = 100, Left = -3000, ShowInTaskbar = false, ShowActivated = false, WindowStartupLocation = WindowStartupLocation.Manual }; w.Closing += (g, e) => e.Cancel = true; w.Show(); Bekle(45000); return 0; }
            if (tur == "takil-kaydet")
            {
                var w = new Window { Width = 200, Height = 100, Left = -3000, ShowInTaskbar = false, ShowActivated = false, WindowStartupLocation = WindowStartupLocation.Manual };
                w.Closing += (g, e) => { w.Hide(); System.Threading.Thread.Sleep(3000); File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kayit.txt"), "tam"); Environment.Exit(0); }; w.Show(); Bekle(45000); return 0;
            }
            if (tur == "takil-canli" || tur == "takil-bagli") new System.Net.Sockets.TcpClient().Connect("1.1.1.1", 443);
            if (tur == "takil-alt" || tur == "takil-canli") new System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, System.Net.Sockets.ProtocolType.Tcp).BeginConnect("195.175.254.2", 443, x => { }, null);
            System.Threading.Thread.Sleep(45000); return 0;
        }

        /// <summary>Yalnız testin kendi geçici klasöründen çalışan işlemler. Kullanıcının aynı adlı programları asla sayılmaz.</summary>
        static System.Collections.Generic.List<System.Diagnostics.Process> Benimkiler(string klasor)
        {
            return System.Diagnostics.Process.GetProcesses().Where(c => { string y = Yerel.IslemYolu((uint)c.Id); return y != null && y.StartsWith(klasor, StringComparison.OrdinalIgnoreCase); }).ToList();
        }

        /// <summary>Takılı program tanınır; kapatma kaydedilmemiş işe ve başka programlara dokunmaz. Yeniden açma yönetici ister, burada yalnız hatası denenir.</summary>
        static void TakiliDene(string klasor)
        {
            string k = Path.Combine(Path.GetTempPath(), "gecit-" + Guid.NewGuid().ToString("N")); k = Path.GetDirectoryName(Yerel.ProgramYolu(Sahte(k + "\\kok.exe"))) + "\\";
            // Aradaki cmd kapanır; başlatanı kalmayan program kullanıcının açtığı gibi görünür.
            Func<string, string, System.Diagnostics.Process> ac = (ad, tur) =>
            {
                string yol = Sahte(k + ad + "\\" + ad + ".exe"); using (var cmd = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c start \"\" /b \"" + yol + "\" x " + tur) { UseShellExecute = false, CreateNoWindow = true })) cmd.WaitForExit(5000);
                for (int i = 0; i < 40; i++) { Bekle(100); var c = Benimkiler(k + ad + "\\").OrderBy(x => x.StartTime).FirstOrDefault(); if (c != null) return c; }
                throw new Exception(ad + " acilmadi");
            };
            Func<string, Uygulama> uyg = ad => Uygulama.ExedenYap(k + ad + "\\" + ad + ".exe");
            try
            {
                var motor = new Motor(); var c1 = ac("Takilan", "takil-ust"); var u = uyg("Takilan"); motor.ListeyiAyarla(new[] { u }); Bekle(1200);
                var l = motor.Takililar(); Esit("False", string.Join(",", l.Select(x => x.Canli)), "hicbir yere baglanamayan buyuk olcude takilidir"); Esit("1 Takilan " + c1.Id, l.Count + " " + string.Join(",", l.Select(x => x.Uygulama.Ad + " " + (x.Kok == null ? 0 : x.Kok.Pid))), "sahte adresi bekleyen program ve asil islemi bulunur");
                u.Aktif = false; motor.ListeyiAyarla(new[] { u }); Esit(0, motor.Takililar().Count, "tiki kapaliysa bakilmaz"); u.Aktif = true;
                var kok = Yeniden.Kok(u, (uint)c1.Id); Esit(2, Yeniden.Agac(u, kok).Count, "alt islemi de sayilir");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Sahte(k + "Komsu\\Komsu.exe"), "x takil-bekle") { UseShellExecute = false, CreateNoWindow = true }); Bekle(400); var komsu = Benimkiler(k + "Komsu\\").First();
                Esit(true, Yeniden.Kapat(u, kok, false), "penceresi olmayan kapatilir"); Esit("0 1", Benimkiler(k + "Takilan\\").Count + " " + Benimkiler(k + "Komsu\\").Count, "alt islemiyle kapanir, baska programa dokunulmaz");
                Esit(false, Yeniden.Yasiyor(kok), "kapandigi anlasilir"); Esit(false, Yeniden.Baslat(u, kok, true), "kapanmis olan icin islem yapilmaz");
                Esit(null, Yeniden.Kok(uyg("Komsu"), (uint)komsu.Id), "baska programin baslattigi (oyun) yeniden baslatilmaz");
                ac("Canli", "takil-canli"); Bekle(1500); motor.ListeyiAyarla(new[] { uyg("Canli") }); Esit("True", string.Join(",", motor.Takililar().Select(x => x.Canli)), "baska yere bagli olan canli sayilir"); Esit(0, motor.Baglilar().Count, "engel sayfasini bekleyen devrede sayilmaz");
                ac("Bagli", "takil-bagli"); Bekle(1500); var bu = uyg("Bagli"); motor.ListeyiAyarla(new[] { bu, uyg("Komsu") }); Esit("Bagli", string.Join(",", motor.Baglilar().Select(x => x.Ad)), "onceden acilmis bagli uygulama gorulur, bagli olmayan gorulmez");
                bu.Aktif = false; motor.ListeyiAyarla(new[] { bu }); Esit(0, motor.Baglilar().Count, "tiki kapali olan gorulmez");
                Func<string, bool, string, int, bool> ken = (ad, hazir, exe, dk) => new Takili { Uygulama = new Uygulama { Ad = ad, Hazir = hazir }, Kok = new Islem { Yol = "C:\\x\\" + exe, An = DateTime.UtcNow.AddMinutes(-dk) } }.Kendiliginden(DateTime.UtcNow);
                Esit("True True False True False", ken("Discord", true, "Discord.exe", 90) + " " + ken("Roblox", true, "RobloxPlayerBeta.exe", 90) + " " + ken("Roblox", true, "RobloxStudioBeta.exe", 1) + " " + ken("Yazi", false, "Yazi.exe", 2) + " " + ken("Yazi", false, "Yazi.exe", 30), "Roblox ve yeni acilanlar kendiliginden; Studio ve uzun suredir acik olanlar sorularak");
                var ta = ac("librewolf", "takil-bekle"); Esit(null, Yeniden.Kok(uyg("librewolf"), (uint)ta.Id), "tarayici yeniden baslatilmaz");
                var c2 = ac("Yazi", "takil-pencere"); Bekle(1500); var pu = uyg("Yazi"); var k2 = Yeniden.Kok(pu, (uint)c2.Id);
                Esit("False False", Yeniden.Kapat(pu, k2, false) + " " + c2.HasExited, "kaydedilsin mi diye soran program acik kalir");
                IntPtr ort, kim = Yeniden.Kimlik(k2); Esit("True True", (kim != IntPtr.Zero) + " " + (Yeniden.CreateEnvironmentBlock(out ort, kim, false) && ort != IntPtr.Zero && System.Runtime.InteropServices.Marshal.PtrToStringUni(ort).Contains("=")), "uygulamanin kendi kullanicisinin ortami alinir");
                var c4 = ac("Kayit", "takil-kaydet"); Bekle(1500); Esit("True True", Yeniden.Kapat(uyg("Kayit"), Yeniden.Kok(uyg("Kayit"), (uint)c4.Id), false) + " " + File.Exists(k + "Kayit\\kayit.txt"), "penceresini kapatip dosya kaydeden programin kaydi yarim kalmaz");
                // Ekran
                var ay = Turkce(); ay.Uygulamalar.Add(pu); var p = new Pencere(ay, x => { }); p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show(); p.DurumuGoster(true);
                var satir = ((ItemsControl)p.W.FindName("Liste")).Items.Cast<Satir>().ToList(); var an = DateTime.UtcNow; var dc = ay.Uygulamalar[0];
                bool canli = true; Action<Uygulama, Islem, int> bak = (x, y, sn) => p.TakiliGoster(new System.Collections.Generic.List<Takili> { new Takili { Uygulama = x.Kopya(), Kok = y, Canli = canli } }, an.AddSeconds(sn));
                Action kapatAc = () => { p.DurumuGoster(false); p.DurumuGoster(true); };
                bak(pu, k2, 0); Esit(null, satir[2].Takili, "hemen dugme cikmaz, kendiliginden duzelebilir"); bak(pu, k2, 7); Bekle(300);
                var d = Ilk<Button>((DependencyObject)p.W.FindName("Liste"), b => "Yeniden".Equals(b.Tag) && b.IsVisible); Esit("Yazi: Yeniden başlat", d == null ? "" : System.Windows.Automation.AutomationProperties.GetName(d), "takili karoda dugme cikar"); Esit(false, c2.HasExited, "baglantisi olan kendiliginden kapatilmaz"); Cek(p.W, klasor + "\\9-takili.png");
                canli = false; kapatAc(); bak(pu, k2, 0); bak(pu, k2, 7); Esit(true, satir[2].Yenileniyor, "yeni acilmis takili uygulama kendiliginden yeniden baslatilir"); Bekle(7500);
                Esit("False True Collapsed", c2.HasExited + " " + (satir[2].Takili != null) + " " + ((UIElement)p.W.FindName("HataKutusu")).Visibility, "kapanmak istemezse acik kalir, hata yerine dugme cikar"); canli = true;
                p.KullanimGoster(pu.Kopya()); Bekle(100); Esit("True False", satir[2].Gecti + " " + d.IsVisible, "baglaninca dugme kalkar");
                kapatAc(); bak(pu, k2, 0); bak(pu, k2, 7); Bekle(100); Bas(d); Bekle(7500); Esit("False " + Dil.M("yenidenOlmadi", "Yazi"), c2.HasExited + " " + ((TextBlock)p.W.FindName("HataMetni")).Text, "kapanmayan icin kullaniciya soylenir");
                kapatAc(); p.KullanimGoster(dc.Kopya()); kapatAc(); bak(dc, k2, 0); bak(dc, k2, 7); Esit("True False", (satir[0].Takili != null) + " " + satir[0].Yenileniyor, "az once calisan Discord kendiliginden kapatilmaz");
                kapatAc(); p.KullanimGoster(dc.Kopya()); var ilkGecis = satir[0].SonGecis; Bekle(50); p.KullanimGoster(dc.Kopya()); Esit(true, satir[0].SonGecis > ilkGecis, "son gecis ani her baglantida tazelenir");
                var c3 = ac("Dc", "takil-bekle"); var k3 = Yeniden.Kok(uyg("Dc"), (uint)c3.Id); ay.SonDurus = DateTime.UtcNow; kapatAc(); bak(dc, k3, 0); bak(dc, k3, 7); Esit("True False", (satir[0].Takili != null) + " " + satir[0].Yenileniyor, "Underpass yeniden acilinca onceden calisan Discord kapatilmaz"); ay.SonDurus = k3.An.AddMinutes(-1);
                kapatAc(); string s0 = satir[2].Durum; p.GorulduGoster(pu.Kopya()); Bekle(100); Esit("hazır devrede True False " + Dil.M("devredeAcik"), s0 + " " + satir[2].Durum + " " + satir[2].Devrede + " " + satir[2].Bekliyor + " " + satir[2].DurumIpucu, "engele takilmadan calisan uygulama devrede gorunur"); Esit(true, satir[2].Gecen, "engelli siteye gitmeden kapidan gecer"); Bekle(2500); Cek(p.W, klasor + "\\9-devrede.png");
                p.KullanimGoster(pu.Kopya()); string s1 = satir[2].Durum; p.GorulduGoster(pu.Kopya()); Esit("bağlandı bağlandı", s1 + " " + satir[2].Durum, "baglandi yazisi geri donmez"); kapatAc(); Esit("hazır", satir[2].Durum, "kapatip acinca hazirdan baslar");
                kapatAc(); bak(dc, k3, 0); Esit(false, satir[0].Yenileniyor, "Discord da once beklenir");
                bak(dc, k3, 7); Esit("True yeniden açılıyor", satir[0].Yenileniyor + " " + satir[0].Durum, "takili Discord kendiliginden yeniden baslatilir"); Bekle(3500); Esit(true, c3.HasExited, "takili islem kapatilir");
                p.W.Close();
            }
            finally { foreach (var c in Benimkiler(k)) try { c.Kill(); c.WaitForExit(2000); } catch (Exception) { } Bekle(300); Directory.Delete(k, true); }
        }

        static void SurumDene(Pencere p, Ayarlar ay, string klasor)
        {
            foreach (var x in new[] { "https://github.com/a/b/releases/tag/v1.2|1.2", "https://github.com/a/b/releases/tag/1.10.3|1.10.3", "https://github.com/a/b/releases|", "https://github.com/a/b/releases/tag/v1.2-beta|", "https://github.com/a/b/releases/tag/v1.2\n|", "https://github.com/a/b/releases/tag/99999.1|", "|" })
            { var b = x.Split('|'); Esit(b[1], "" + Guncelleme.Coz(b[0]), "surum okunur: " + b[0].Trim()); }
            Esit(null, Guncelleme.Coz(null), "yonlendirme yoksa surum yok");
            var gercek = Guncelleme.SonSurum("https://github.com/basil00/WinDivert/releases/latest"); Esit(true, gercek != null && gercek >= new Version(2, 2, 2), "GitHub'dan gercek surum okunur: " + gercek);
            Esit(null, Guncelleme.SonSurum("https://github.com/basil00/yok-boyle-depo-0/releases/latest"), "sayfa yoksa sessizce gecilir"); Esit(null, Guncelleme.SonSurum("https://127.0.0.1:9/"), "baglanti yoksa sessizce gecilir");
            var kutu = (UIElement)p.W.FindName("SurumKutusu"); Func<string, Version> v = s => new Version(s); Action<string, string> goster = (y, bu) => { p.SurumGoster(v(y), v(bu)); Bekle(50); };
            goster("1.0", "1.0.0.0"); Esit(false, kutu.IsVisible, "ayni surumde haber yok"); goster("1.0", "1.1.0.0"); Esit(false, kutu.IsVisible, "eski surumde haber yok");
            goster("1.10", "1.9.0.0"); Esit("True Yeni sürüm çıktı: 1.10", kutu.IsVisible + " " + ((TextBlock)p.W.FindName("SurumMetni")).Text, "1.10, 1.9'dan yenidir"); Cek(p.W, klasor + "\\surum.png");
            Bas((Button)p.W.FindName("SurumGec")); Esit("False 1.10", kutu.IsVisible + " " + ay.GecilenSurum, "gecilen surum kapanir"); goster("1.10", "1.9.0.0"); Esit(false, kutu.IsVisible, "gecilen surum bir daha soylenmez"); goster("1.11", "1.9.0.0"); Esit(true, kutu.IsVisible, "sonraki surum soylenir");
            ((System.Windows.Threading.DispatcherTimer)typeof(Pencere).GetField("surumSayac", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(p)).Stop(); // açılıştan 10 sn sonraki bakış sayıya karışmasın
            int bakis = 0; p.SonSurum = () => { bakis++; return v("9.9"); }; var h = (CheckBox)p.W.FindName("AyarSurum"); Action tikla = () => { h.IsChecked = h.IsChecked != true; h.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, h)); Bekle(300); };
            tikla(); Esit("False True 0", kutu.IsVisible + " " + ay.SurumSorma + " " + bakis, "haber kapatilinca GitHub'a bakilmaz"); tikla(); Esit("True False 1", kutu.IsVisible + " " + ay.SurumSorma + " " + bakis, "acilinca hemen bakilir");
            Esit("9.9 True", ay.GecilenSurum == "1.10" ? "9.9 " + Ayarlar.Coz(new Ayarlar { SurumSorma = true, Uygulamalar = ay.Uygulamalar }.Metin()).SurumSorma : "", "secim saklanir"); p.SurumGoster(null, v("1.0"));
        }

        class SahteAcilis : Acilis
        {
            public bool Oturum, Izin, Bozuk; public int Yenilendi;
            public override bool Var(bool oturum) { return oturum ? Oturum : Izin; }
            public override void Ayarla(bool oturum, bool ac) { if (Bozuk) throw new InvalidOperationException(Dil.M("ayarYonetici")); if (oturum) Oturum = ac; else Izin = ac; }
            public override void Yenile() { Yenilendi++; }
        }

        /// <summary>Ayarlar bölümü ve sessiz açılış. Bilgisayara görev ya da dosya konmaz; görev tanımı Windows'a yalnızca denetletilir.</summary>
        static void AyarDene(string klasor)
        {
            foreach (bool oturum in new[] { true, false })
            {
                string sonuc = "gecerli"; try { Acilis.Cagir(Acilis.Kok(), "RegisterTask", "Underpass-Deneme", Acilis.Xml(oturum), 1, null, null, 3, null); } catch (Exception h) { sonuc = h.Message; } // 1: yalnızca denetle
                Esit("gecerli", sonuc, "gorev tanimini Windows kabul eder (" + (oturum ? "oturum" : "elle") + ")");
                Esit(oturum, Acilis.Xml(oturum).Contains("LogonTrigger") && Acilis.Xml(oturum).Contains(Acilis.OturumArg), "yalniz oturum gorevi kendiliginden calisir");
            }
            bool kaldi = true; try { Acilis.Cagir(Acilis.Kok(), "GetTask", "Underpass-Deneme"); } catch (Exception) { kaldi = false; } Esit(false, kaldi, "deneme gorevi birakilmaz");
            Func<string, bool> kor = s => Acilis.Korumali(s);
            Esit("True True False False False", kor("O:BAG:BAD:P(A;;FA;;;BA)(A;;FA;;;SY)(A;;GRGX;;;BU)") + " " + kor("O:SYG:SYD:(A;;0x1200a9;;;BU)") + " " + kor("O:BAG:BAD:P(A;;FA;;;BU)") + " " + kor("O:BAG:BAD:P(A;;GW;;;BU)") + " " + kor("O:BUG:BAD:P(A;;FA;;;BA)"), "baskasinin degistirebildigi gorev kabul edilmez");
            string kk = Path.GetTempPath() + "underpass-kopya-" + Guid.NewGuid() + "\\"; foreach (var y in new[] { "a\\", "b\\" }) { Directory.CreateDirectory(kk + y); foreach (var ad in new[] { "Underpass.exe", "WinDivert.dll", "WinDivert64.sys" }) File.WriteAllText(kk + y + ad, ad); }
            Func<bool> saglam = () => Acilis.KopyaSaglam(kk + "a\\Underpass.exe", kk + "b"); Esit(true, saglam(), "ayni kopya saglamdir"); File.WriteAllText(kk + "b\\WinDivert.dll", "bozuk"); Esit(false, saglam(), "dosyasi degismis kopya yenilenir"); File.WriteAllText(kk + "b\\WinDivert.dll", "WinDivert.dll"); File.Delete(kk + "b\\WinDivert64.sys"); Esit(false, saglam(), "surucusu silinmis kopya yenilenir"); Directory.Delete(kk, true);
            var az = Ayarlar.Varsayilan(); az.MotorAcik = true; az.SonDurus = new DateTime(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc); var ao = Ayarlar.Coz(az.Metin()); Esit("True True", ao.MotorAcik + " " + (ao.SonDurus.Value.ToUniversalTime() == az.SonDurus), "kapanma ani saklanir");
            Esit(new Version(0, 0), Acilis.Surum(Path.GetTempPath() + "yok-" + Guid.NewGuid() + ".exe"), "olmayan kopya yenilenir"); string bz = Path.GetTempFileName(); File.WriteAllText(bz, "MZ yarim"); Esit(new Version(0, 0), Acilis.Surum(bz), "yarim kalan kopya yenilenir"); File.Delete(bz);
            string tu = Sahte(Path.Combine(Path.GetTempPath(), "gecit-" + Guid.NewGuid().ToString("N"), "Tut.exe")); using (var tc = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tu, "x tut") { UseShellExecute = false, CreateNoWindow = true }))
            {
                Bekle(1200); bool degisti = true; try { File.Move(tu, tu + ".eski"); } catch (IOException) { degisti = false; } Esit(false, degisti, "calisirken yerine baska dosya konamaz"); tc.WaitForExit(5000);
            }
            Directory.Delete(Path.GetDirectoryName(tu), true);
            var yazabilen = Acilis.KlasorIzni().GetAccessRules(true, true, typeof(System.Security.Principal.SecurityIdentifier)).Cast<System.Security.AccessControl.FileSystemAccessRule>()
                .Where(k => (k.FileSystemRights & (System.Security.AccessControl.FileSystemRights.Write | System.Security.AccessControl.FileSystemRights.Delete | System.Security.AccessControl.FileSystemRights.DeleteSubdirectoriesAndFiles | System.Security.AccessControl.FileSystemRights.ChangePermissions | System.Security.AccessControl.FileSystemRights.TakeOwnership)) != 0).Select(k => k.IdentityReference.Value).OrderBy(x => x);
            Esit("S-1-5-18 S-1-5-32-544", string.Join(" ", yazabilen), "izinli kopyaya yalniz yonetici ve Windows yazabilir");
            string ben = System.Reflection.Assembly.GetExecutingAssembly().Location, d = Path.Combine(Path.GetTempPath(), "gecit-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(d);
            File.Copy(ben, d + "\\a.exe"); var bayt = File.ReadAllBytes(ben); bayt[bayt.Length / 2] ^= 1; File.WriteAllBytes(d + "\\b.exe", bayt);
            Esit("True False False", Acilis.Ayni(ben, d + "\\a.exe") + " " + Acilis.Ayni(ben, d + "\\b.exe") + " " + Acilis.Ayni(ben, d + "\\yok.exe"), "baska ya da degistirilmis program izinsiz acilmaz"); Directory.Delete(d, true);

            var ay = Turkce(); ay.Acik = false; var sa = new SahteAcilis(); var p = new Pencere(ay, x => { }, Bagis.Coz(OrnekBagis), sa);
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000;
            p.Basla(true); Bekle(300); Esit("False 1", p.W.IsVisible + " " + sa.Yenilendi, "Windows'la acilinca pencere cikmaz"); p.DurumuGoster(true); Bekle(500);
            p.OneGetir(); Bekle(1500); Esit(true, p.W.IsVisible, "simgeden pencere acilir"); Cek(p.W, klasor + "\\ayar-sessizden.png"); Esit(1.0, ((UIElement)p.W.FindName("DurumAlani")).Opacity, "gizliyken baslayan yazi gorunur");
            var pencere = (System.Windows.Controls.Primitives.Popup)p.W.FindName("AyarPenceresi"); var ac = (Button)p.W.FindName("AyarAc"); CheckBox o = (CheckBox)p.W.FindName("AyarOturum"), i = (CheckBox)p.W.FindName("AyarIzin");
            Action<CheckBox> tikla = k => { k.IsChecked = k.IsChecked != true; k.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, k)); };
            sa.Izin = true; Bas(ac); Bekle(200); Esit("True False True", pencere.IsOpen + " " + o.IsChecked + " " + i.IsChecked, "ayarlar Windows'taki halini gosterir");
            tikla(o); Esit("True True", sa.Oturum + " " + sa.Izin, "Windows'la baslatma acilir, oteki degismez"); tikla(i); Esit("True False", sa.Oturum + " " + sa.Izin, "izin ayari kapanir");
            foreach (string kod in Dil.Kodlar)
            {
                p.DilSec(kod); pencere.IsOpen = true; Bekle(250); var ic = (FrameworkElement)pencere.Child;
                Esit(true, ic.ActualHeight > 150 && ic.ActualHeight < 700, "ayarlar sigar (" + kod + ") " + (int)ic.ActualHeight); Esit(kod == "ar" || kod == "fa" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight, ic.FlowDirection, "yon (" + kod + ")");
                var r = new RenderTargetBitmap((int)(ic.ActualWidth * 1.5), (int)(ic.ActualHeight * 1.5), 144, 144, PixelFormats.Pbgra32); r.Render(ic); var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(r)); using (var f = File.Create(klasor + "\\ayar-" + kod + ".png")) e.Save(f);
            }
            p.DilSec("tr"); SurumDene(p, ay, klasor);
            pencere.IsOpen = true; Bekle(150); sa.Bozuk = true; tikla(i); Bekle(100);
            Esit("False False " + Dil.M("ayarOlmadi", Dil.M("ayarYonetici")), pencere.IsOpen + " " + i.IsChecked + " " + ((TextBlock)p.W.FindName("HataMetni")).Text, "degismeyen ayar eski haline doner, nedeni yazar");
            p.Birak(); Environment.ExitCode = hata;
        }

        static void Bas(Button b) { b.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, b)); }

        static void DestekDene(string klasor)
        {
            int kayit = 0; var ay = Turkce(); var p = new Pencere(ay, x => kayit++, Bagis.Coz(OrnekBagis));
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            var ekran = (UIElement)p.W.FindName("BagisEkrani"); var devam = (Button)p.W.FindName("BagisDevam"); var sayac = (UIElement)p.W.FindName("Sayac"); var ac = (Button)p.W.FindName("DestekAc");
            Func<string> odak = () => ((FrameworkElement)System.Windows.Input.FocusManager.GetFocusedElement(p.W)).Name;
            Action<System.Windows.Input.Key> tus = k => ekran.RaiseEvent(new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice, PresentationSource.FromVisual(p.W), 0, k) { RoutedEvent = UIElement.PreviewKeyDownEvent });
            Esit(Visibility.Visible, ac.Visibility, "destek simgesi gorunur"); Bas(ac); Bekle(1400);
            Esit("Visible Collapsed True", ekran.Visibility + " " + sayac.Visibility + " " + devam.IsEnabled, "elle acilinca beklenmez"); Cek(p.W, klasor + "\\7-destek.png");
            Tema.Uygula(p.W, !Tema.Koyu(null)); p.W.Width = 500; p.W.Height = 520; Bekle(100); Cek(p.W, klasor + "\\8-destek-kucuk.png"); p.W.Width = 556; p.W.Height = 790; Cek(p.W, klasor + "\\8-destek-oteki-tema.png");
            Bas(devam); Esit("Collapsed DestekAc", ekran.Visibility + " " + odak(), "kapaninca odak dugmeye doner");
            var gun = new DateTime(2026, 12, 30, 23, 59, 0); var s = System.Diagnostics.Stopwatch.StartNew(); p.GunlukDestek(gun);
            Esit("Visible Visible False 5", ekran.Visibility + " " + sayac.Visibility + " " + devam.IsEnabled + " " + ((TextBlock)p.W.FindName("SayacYazi")).Text, "gunun ilk acilisinda sayar"); Esit(1, kayit, "gun kaydedilir");
            tus(System.Windows.Input.Key.Escape); Esit(Visibility.Visible, ekran.Visibility, "sayarken Esc kapatmaz");
            while (!devam.IsEnabled && s.ElapsedMilliseconds < 9000) Bekle(50);
            Esit(true, s.ElapsedMilliseconds >= 4500 && s.ElapsedMilliseconds < 6500, "5 saniye bekletir (" + s.ElapsedMilliseconds + " ms)");
            tus(System.Windows.Input.Key.Escape); Esit("Collapsed AnaAnahtar", ekran.Visibility + " " + odak(), "sonra Esc kapatir, odak ana anahtara doner");
            p.GunlukDestek(gun); Esit(Visibility.Collapsed, ekran.Visibility, "ayni gun bir daha cikmaz");
            p.GunlukDestek(gun.AddMinutes(1)); Esit(Visibility.Visible, ekran.Visibility, "ertesi gun yine cikar"); p.W.Close();
            var bos = new Pencere(Turkce(), x => { }, Bagis.Coz("{\"Sayfa\":\"\"}")); bos.W.ShowInTaskbar = false; bos.W.Left = -3000; bos.W.Show(); bos.GunlukDestek(gun);
            Esit(Visibility.Collapsed, ((UIElement)bos.W.FindName("BagisEkrani")).Visibility, "baglanti yokken gunluk ekran cikmaz"); Esit(Visibility.Collapsed, ((UIElement)bos.W.FindName("DestekAc")).Visibility, "baglanti yokken simge gorunmez"); bos.W.Close();
        }

        [STAThread]
        static int Main(string[] a)
        {
            if (a.Length > 1 && a[1] == "bekle") { System.Threading.Thread.Sleep(400); return 0; }
            if (a.Length > 1 && a[1].StartsWith("takil-")) return TakilanProgram(a[1]);
            if (a.Length > 1 && a[1] == "takili") { TakiliDene(a[0]); Console.WriteLine(hata == 0 ? "TAMAM" : hata + " TEST KALDI"); return hata; }
            if (a.Length > 1 && a[1] == "yok") { YokDene(a[0]); Console.WriteLine(hata == 0 ? "TAMAM" : hata + " TEST KALDI"); return hata; }
            if (a.Length > 1 && a[1] == "teshis") { TeshisDene(a[0]); Console.WriteLine(hata == 0 ? "TAMAM" : hata + " TEST KALDI"); Environment.Exit(hata); }
            if (a.Length > 1 && a[1] == "tut") { Acilis.Tut(); System.Threading.Thread.Sleep(2500); return 0; }
            if (a.Length > 1 && a[1] == "ayar") { AyarDene(a[0]); Console.WriteLine(hata == 0 ? "TAMAM" : hata + " TEST KALDI"); return hata; }
            if (a.Length > 1 && a[1] == "tanitim") return Tanitim(a[0]);
            if (a.Length > 1 && a[1] == "sahne") return SahneDene(a[0]);
            if (a.Length > 1 && a[1] == "destek") return DestekFilmi(a[0]);
            if (a.Length > 1 && a[1] == "film") return Film(a[0], a.Length > 2);
            if (a.Length > 1 && a[1] == "dil") { DilDene(a[0]); Console.WriteLine(hata == 0 ? "TAMAM" : hata + " TEST KALDI"); return hata; }
            var ay = Turkce(); int kayit = 0; ay.Acik = false;
            string brv = @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe"; var brvU = Uygulama.ExedenYap(brv); brvU.Ad = "Brave"; ay.Uygulamalar.Add(brvU);
            var p = new Pencere(ay, x => kayit++);
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            p.BulunanlariGoster(Kesif.Tara()); Simgeler(p);
            Cek(p.W, a[0] + "\\1-kapali.png");
            int n = ay.Uygulamalar.Count;
            string d = Path.Combine(Path.GetTempPath(), "gecit-" + Guid.NewGuid().ToString("N"), "Ornek"); Directory.CreateDirectory(d + "\\app-1.2.3"); d = Yerel.ProgramYolu(Sahte(d + "\\Update.exe")).Replace("\\Update.exe", ""); Sahte(d + "\\app-1.2.3\\Ornek.exe");
            p.ExeEkle(d + "\\Update.exe");
            Esit(d + "\\", ay.Uygulamalar.Last().Yollar[0], "Update.exe kisayolu klasoru ekler"); Esit(n + 1, ay.Uygulamalar.Count, "eklendi"); Esit(1, kayit, "kaydedildi");
            p.ExeEkle(d + "\\app-1.2.3\\Ornek.exe"); Esit(n + 1, ay.Uygulamalar.Count, "ayni uygulama iki kez eklenmez");
            ExeDene(p, ay, d); n = ay.Uygulamalar.Count - 1;
            Cek(p.W, a[0] + "\\2-hata.png");
            // Kısayollar: bozuk ya da web / ağ adresine giden biri programı kapatmamalı, bağlanmamalı
            foreach (string adres in new[] { "https://ornek.test/a.exe", @"\\ornek.test\p\a.exe", "file://ornek.test/p/a.exe", @"C:\a|b.exe", "file:///C:/yok/a.exe", "" })
            {
                File.WriteAllText(d + "\\k.url", "[InternetShortcut]\r\nURL=" + adres + "\r\n"); var sure = System.Diagnostics.Stopwatch.StartNew(); p.ExeEkle(d + "\\k.url");
                Esit(n + 1 + " True True", ay.Uygulamalar.Count + " " + (((TextBlock)p.W.FindName("HataMetni")).Text == Dil.M("kisayolYanlis")) + " " + (sure.ElapsedMilliseconds < 500), "gecersiz kisayol reddedilir: " + adres);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(d) + "\\Opera"); foreach (string e in new[] { "launcher.exe", "opera.exe" }) Sahte(Path.GetDirectoryName(d) + "\\Opera\\" + e);
            File.WriteAllText(d + "\\k.url", "[InternetShortcut]\r\nURL=" + new Uri(Path.GetDirectoryName(d) + "\\Opera\\launcher.exe").AbsoluteUri + "\r\n");
            p.ExeEkle(d + "\\k.url"); Esit(Path.GetDirectoryName(d) + "\\Opera\\opera.exe", ay.Uygulamalar.Last().Yollar[0], "file: kisayolu ve Opera acicisi"); Esit(n + 2, ay.Uygulamalar.Count, "Opera eklendi");
            p.ExeEkle(Path.GetDirectoryName(d) + "\\Opera\\launcher.exe"); Esit(n + 2, ay.Uygulamalar.Count, "Opera iki kez eklenmez");
            var ms = Kesif.Masaustu("Opera", Path.GetDirectoryName(d) + "\\Opera\\launcher.exe"); Esit(true, ms.Uygulama.Kapsar(ms.Exe), "bulunan Opera listedekiyle eslesir");
            p.W.UpdateLayout(); Bekle(100);
            var os = Ilk<Button>((DependencyObject)p.W.FindName("Liste"), b => System.Windows.Automation.AutomationProperties.GetName(b).IndexOf("opera", StringComparison.OrdinalIgnoreCase) >= 0);
            os.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, os));
            var kutu = Ilk<CheckBox>((DependencyObject)p.W.FindName("Liste"), c => System.Windows.Automation.AutomationProperties.GetName(c) == "Brave");
            kutu.IsChecked = false; Esit(false, ay.Uygulamalar.First(u => u.Ad == "Brave").Aktif, "tik kalkinca Brave kapanir"); kutu.IsChecked = true;
            var sil = Ilk<Button>((DependencyObject)p.W.FindName("Liste"), b => System.Windows.Automation.AutomationProperties.GetName(b).StartsWith("Ornek"));
            sil.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, sil)); Esit(n, ay.Uygulamalar.Count, "Sil dugmesi siler");
            Esit(true, ay.Uygulamalar.All(u => u.Ad != "Ornek"), "dogru satir silindi");
            var brave = ay.Uygulamalar.First(u => u.Ad == "Brave");
            // bilgisayarda bulunanlar
            var bul = (ItemsControl)p.W.FindName("BulunanListe"); int bn = bul.Items.Count; Esit(true, bn > 0, "bilgisayardaki uygulamalar listelendi (" + bn + ")");
            Esit(false, bul.Items.Cast<Satir>().Any(s => s.Ad == "Brave" || s.Ad == "Discord"), "secili olanlar altta tekrar cikmaz");
            var ilk = (Satir)bul.Items[0]; ilk.Aktif = true;
            Esit(n + 1, ay.Uygulamalar.Count, "tik acilinca listeye girer"); Esit(bn - 1, bul.Items.Count, "alttan kalkar"); Esit(true, ay.Uygulamalar.Last().Aktif, "acik olarak eklenir");
            Bekle(400); Esit(ilk.Ad, System.Windows.Automation.AutomationProperties.GetName((DependencyObject)System.Windows.Input.FocusManager.GetFocusedElement(p.W)), "odak satirla birlikte tasinir");
            ilk.Aktif = false; Esit(n + 1, ay.Uygulamalar.Count, "tik kapaninca listede kalir");
            sil = Ilk<Button>((DependencyObject)p.W.FindName("Liste"), b => System.Windows.Automation.AutomationProperties.GetName(b).StartsWith(ilk.Ad));
            sil.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, sil));
            Esit(n, ay.Uygulamalar.Count, "listeden cikarilir"); Esit(bn, bul.Items.Count, "alttaki listeye doner");
            var ara = (TextBox)p.W.FindName("Ara"); Esit(true, Pencere.Uyuyor("Instagram", "instagram") && Pencere.Uyuyor("Işık", "ışık") && !Pencere.Uyuyor("Steam", "insta"), "arama Turkce I harfinde takilmaz"); ara.Text = "zzzz"; Esit(0, bul.Items.Count, "arama uymayanlari gizler"); Esit(true, ((TextBlock)p.W.FindName("BulunanBos")).Text.Contains("zzzz"), "bos arama aciklanir"); ara.Text = "";
            Esit(bn, bul.Items.Count, "arama silinince liste geri gelir");
            p.KullanimGoster(brave.Kopya()); Esit(false, ((ItemsControl)p.W.FindName("Liste")).Items.Cast<Satir>().Any(s => s.Gecti), "kapaliyken gecis gosterilmez");
            p.DurumuGoster(true); p.KullanimGoster(brave.Kopya()); Bekle(550); Cek(p.W, a[0] + "\\3-geciyor.png"); Bekle(900); Cek(p.W, a[0] + "\\4-acik.png");
            Tema.Uygula(p.W, !Tema.Koyu(null)); Cek(p.W, a[0] + "\\5-oteki-tema.png"); Tema.Uygula(p.W, Tema.Koyu(null));
            p.W.Width = 476; p.W.Height = 480; Cek(p.W, a[0] + "\\6-kucuk.png");
            var ana = (CheckBox)p.W.FindName("AnaAnahtar"); ana.IsChecked = true; ana.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, ana));
            Esit(Dil.M("dosyaEngelli", "WinDivert64.sys"), ((TextBlock)p.W.FindName("HataMetni")).Text, "surucuye erisim engellenirse antivirus soylenir"); Esit(false, ana.IsChecked, "hata olunca anahtar kapaniyor");
            p.W.Close(); Directory.Delete(Path.GetDirectoryName(d), true);
            DestekDene(a[0]);
            Console.WriteLine(hata == 0 ? "TAMAM" : hata + " TEST KALDI"); return hata;
        }
    }
}
