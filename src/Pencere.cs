// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
using Forms = System.Windows.Forms;

namespace Underpass
{
    /// <summary>Listedeki satırın ekrandaki hali.</summary>
    class Satir : INotifyPropertyChanged
    {
        public readonly Uygulama Uygulama;
        public readonly string Exe;        // bilgisayarda bulunduysa
        public string SimgeAdi;            // Windows'un simgeyi bulduğu ad
        readonly Action<Satir> degisti;
        ImageSource simge;
        public Satir(Uygulama u, Action<Satir> degisti, string exe = null) { Uygulama = u; this.degisti = degisti; Exe = exe; }

        public string Ad { get { return Uygulama.Ad; } }
        public string Harf { get { return Ad.Substring(0, 1).ToUpper(); } }
        public string Yol { get { return Uygulama.Yollar.Count > 0 ? Uygulama.Yollar[0] : ""; } }
        public string SilAdi { get { return Dil.M("silAdi", Ad); } }
        public Visibility SilGorunur { get { return Secili && (Yok || !Uygulama.Hazir) ? Visibility.Visible : Visibility.Collapsed; } }
        public Visibility HarfGorunur { get { return simge == null ? Visibility.Visible : Visibility.Collapsed; } }
        public ImageSource Simge { get { return simge; } set { simge = value; Bildir("Simge"); Bildir("HarfGorunur"); } }
        public string Durum { get { return Yok ? Dil.M("tespitYok") : !Aktif ? Dil.M("kapali") : Gecti ? Dil.M("baglandi") : yenileniyor ? Dil.M("yenileniyor") : Dil.M(Goruldu ? "devrede" : "hazir"); } }
        public string DurumAcik { get { return Yok ? Dil.M("tespitYokAcik") : !Aktif ? "" : Dil.M(Gecti ? "baglandiAcik" : Goruldu ? "devredeAcik" : "hazirAcik"); } }
        public string DurumIpucu { get { return Aktif || Yok ? DurumAcik : null; } }
        /// <summary>Kullanıcının listesinde mi, yoksa yalnızca bilgisayarda mı bulundu.</summary>
        public bool Secili { get; private set; }
        public bool Yeni { get; private set; }
        public bool Bekliyor { get { return Tik && !Gecti && !Goruldu; } }
        public bool Devrede { get { return Aktif && !Gecti && Goruldu; } }
        bool bulunamadi;
        /// <summary>Bilgisayar tarandı, bu uygulama çıkmadı.</summary>
        public bool Bulunamadi { set { if (bulunamadi == value) return; bulunamadi = value; DurumDegisti(); } }
        /// <summary>
        /// Karoda "tespit edilemedi" yazar ve tiklenemez. Uygulama.Aktif değişmez: kurulum dosyası (DiscordSetup.exe) yine engeli aşar,
        /// uygulama kurulunca da eski haliyle geri gelir. Bağlantısı görülen uygulama kurulu sayılır.
        /// </summary>
        public bool Yok { get { return bulunamadi && !Gecti && !Goruldu; } }
        public bool Bulundu { get { return !Yok; } }
        /// <summary>İnternete bağlandı, Underpass onu izliyor: karo yeşile döner, logosu kapıdan geçer. Engelli siteye gitmiş olması gerekmez.</summary>
        public bool Gecen { get { return Tik && (Gecti || Goruldu); } }
        /// <summary>Karodaki anahtar.</summary>
        public bool Tik { get { return Aktif && !Yok; } set { if (!Yok) Aktif = value; } }
        /// <summary>Bağlantısı görüldü, engele takılmadı.</summary>
        public bool Goruldu { get; private set; }
        public void Gorundu() { if (Goruldu || !Aktif) return; Goruldu = true; DurumDegisti(); }
        /// <summary>Bu oturumda engelli bir siteye bağlandı.</summary>
        public bool Gecti { get; private set; }
        /// <summary>Son geçişin anı; ondan önce açılmış işlem takılı değildir, bir süre çalışmıştır.</summary>
        public DateTime SonGecis { get; private set; }
        /// <summary>Takılı olduğunun ilk görüldüğü an; kendiliğinden düzelmesi için biraz beklenir.</summary>
        public DateTime? IlkTakili;
        Islem takili; bool yenileniyor;
        /// <summary>Doluysa karoda "Yeniden başlat" düğmesi çıkar.</summary>
        public Islem Takili { get { return takili; } set { if (takili == value) return; takili = value; DurumDegisti(); } }
        public bool Yenileniyor { get { return yenileniyor; } set { yenileniyor = value; DurumDegisti(); } }
        public Visibility TakiliGorunur { get { return takili != null ? Visibility.Visible : Visibility.Collapsed; } }
        public Visibility DurumGorunur { get { return takili == null ? Visibility.Visible : Visibility.Collapsed; } }
        public string YenidenAdi { get { return Ad + ": " + Dil.M("yeniden"); } }
        public string YenidenIpucu { get { return Dil.M("yenidenIpucu", Ad); } }
        void TakiliUnut() { takili = null; IlkTakili = null; yenileniyor = false; }
        public bool Aktif
        {
            get { return Uygulama.Aktif; }
            set { if (Uygulama.Aktif == value) return; Uygulama.Aktif = value; Gecti = Goruldu = false; TakiliUnut(); Bildir("Aktif"); DurumDegisti(); degisti(this); }
        }
        public void Kullanildi(bool d) { if (d) SonGecis = DateTime.UtcNow; bool gorulmus = Goruldu; if (!d) Goruldu = false; if (Goruldu == gorulmus && Gecti == d && takili == null && !yenileniyor) return; Gecti = d; TakiliUnut(); DurumDegisti(); }
        /// <summary>Durum ya da dil değişti.</summary>
        public void DurumDegisti() { if (Secili && Gunluk.Acik) Gunluk.Degisince("SCREEN " + Ad, (Yok ? "not detected" : !Aktif ? "off" : Gecti ? "connected" : yenileniyor ? "restarting" : Goruldu ? "active" : "ready") + (takili != null ? " (stuck, restart button shown)" : "")); foreach (string a in new[] { "Tik", "Bulundu", "Gecen", "Gecti", "Bekliyor", "Devrede", "Durum", "DurumAcik", "DurumIpucu", "SilGorunur", "SilAdi", "TakiliGorunur", "DurumGorunur", "YenidenAdi", "YenidenIpucu" }) Bildir(a); }
        public void Sec(bool secili, bool yeni)
        {
            Secili = secili; Yeni = yeni;
            if (!secili) { Uygulama.Aktif = false; Gecti = Goruldu = false; TakiliUnut(); }
            Bildir("SilGorunur");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void Bildir(string ad) { var o = PropertyChanged; if (o != null) o(this, new PropertyChangedEventArgs(ad)); }
    }

    class Pencere
    {
        public readonly Window W;
        readonly Ayarlar ayarlar;
        readonly Action<Ayarlar> kaydet;
        readonly Motor motor = new Motor();
        readonly ObservableCollection<Satir> satirlar = new ObservableCollection<Satir>(), bulunanlar = new ObservableCollection<Satir>();
        List<Satir> bulunanTum = new List<Satir>(); // seçilenler ve aramaya uymayanlar dahil
        List<Satir> secilmeyen = new List<Satir>();
        readonly CheckBox anaAnahtar;
        readonly TextBlock durum, durumAlt, hataMetni, bulunanBos;
        readonly TextBox ara;
        readonly Sahne sahne;
        readonly Bagis bagis;
        readonly BagisEkrani bagisEkrani;
        readonly UserPreferenceChangedEventHandler temaDegisti;
        readonly DispatcherTimer takiliSayac = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        int takiliTur;
        bool takiliBakiyor;
        readonly HashSet<Satir> denenenler = new HashSet<Satir>(); // anahtar açıldığından beri kendiliğinden yeniden başlatılanlar
        DateTime sonKesif;
        bool araniyor, acik;
        readonly Border hataKutusu;
        Forms.NotifyIcon tepsi;
        bool cikiyor, tepsiAnlatildi, elleAcildi, sessiz;
        readonly Acilis acilis;
        readonly DispatcherTimer surumSayac = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
        internal Func<Version> SonSurum = () => Guncelleme.SonSurum();
        static readonly Version BuSurum = Assembly.GetExecutingAssembly().GetName().Version;
        Version yeniSurum, soylenen;

        public Pencere(Ayarlar ayarlar, Action<Ayarlar> kaydet, Bagis bagis = null, Acilis acilis = null)
        {
            this.acilis = acilis ?? new Acilis();
            this.bagis = bagis ?? BagisOku();
            this.ayarlar = ayarlar; this.kaydet = kaydet;
            Dil.Sec(ayarlar.Dil);
            // Pencere işlemciyle çizilir: ekran kartı sürücüsü programa yüklenmez (15 MB daha az bellek) ve oyunun ekran kartına dokunulmaz.
            RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
            W = PencereYukle();
            Tema.Uygula(W, Tema.Koyu(ayarlar.Tema));
            double olcek = Tema.MetinOlcegi();
            if (olcek > 1)
            {
                ((FrameworkElement)W.Content).LayoutTransform = new ScaleTransform(olcek, olcek);
                Bul<FrameworkElement>("AyarKutu").LayoutTransform = new ScaleTransform(olcek, olcek); // ayrı penceredir, kendiliğinden büyümez
                W.MinHeight = Math.Min(W.MinHeight * olcek, SystemParameters.WorkArea.Height);
                W.MinWidth *= olcek; W.Width *= olcek; W.Height = Math.Min(W.Height * olcek, SystemParameters.WorkArea.Height);
            }
            using (var s = Kaynak("Underpass.ico")) W.Icon = BitmapFrame.Create(s, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            anaAnahtar = Bul<CheckBox>("AnaAnahtar"); durum = Bul<TextBlock>("Durum"); durumAlt = Bul<TextBlock>("DurumAlt");
            hataKutusu = Bul<Border>("HataKutusu"); hataMetni = Bul<TextBlock>("HataMetni");
            ara = Bul<TextBox>("Ara"); bulunanBos = Bul<TextBlock>("BulunanBos");
            sahne = new Sahne(W); bagisEkrani = new BagisEkrani(W);
            var liste = Bul<ItemsControl>("Liste");
            liste.ItemsSource = satirlar; Bul<ItemsControl>("BulunanListe").ItemsSource = bulunanlar;

            foreach (var u in ayarlar.Uygulamalar) satirlar.Add(YeniSatir(u, null, false));
            motor.ListeyiAyarla(ayarlar.Uygulamalar);
            motor.Kullanildi += u => W.Dispatcher.BeginInvoke(new Action(() => KullanimGoster(u)));
            motor.Goruldu += u => W.Dispatcher.BeginInvoke(new Action(() => GorulduGoster(u)));
            motor.BeklenmedikDurdu += h => W.Dispatcher.BeginInvoke(new Action(() => SurucuDurdu(h)));

            takiliSayac.Tick += delegate { TakiliBak(); };
            surumSayac.Tick += delegate { surumSayac.Interval = TimeSpan.FromHours(24); SurumBak(); };
            Bul<Button>("SurumAc").Click += delegate { SayfaAc(Guncelleme.Sayfa); };
            Bul<Button>("SurumGec").Click += delegate { ayarlar.GecilenSurum = yeniSurum.ToString(); SurumGoster(null, BuSurum); anaAnahtar.Focus(); Kaydet(); };
            W.SizeChanged += delegate { KaroSutunu(); };
            liste.Loaded += delegate { KaroSutunu(); };
            anaAnahtar.Click += delegate { AcKapat(anaAnahtar.IsChecked == true, true); };
            liste.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(SatirTiklandi));
            Bul<Button>("ExeEkle").Click += delegate { ExeSec(); };
            ara.TextChanged += delegate { Bul<TextBlock>("AraIpucu").Visibility = ara.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed; Suz(); };
            ara.PreviewKeyDown += (g, e) => { if (e.Key == System.Windows.Input.Key.Escape) { ara.Clear(); e.Handled = true; } };
            var destekAc = Bul<Button>("DestekAc"); destekAc.Visibility = this.bagis.Var ? Visibility.Visible : Visibility.Collapsed;
            destekAc.Click += delegate { elleAcildi = true; bagisEkrani.Goster(false); };
            bagisEkrani.Secildi += BagisSayfasi;
            bagisEkrani.Kapandi += delegate { if (elleAcildi) destekAc.Focus(); else anaAnahtar.Focus(); };
            W.Closing += Kapaniyor;
            W.IsVisibleChanged += delegate { BellegiBirak(); };
            W.StateChanged += delegate { BellegiBirak(); };
            W.SourceInitialized += delegate { Tema.Uygula(W, Tema.Koyu(ayarlar.Tema)); }; // başlık çubuğu ancak şimdi boyanabilir
            W.Activated += delegate { if (sonKesif != default(DateTime) && DateTime.UtcNow - sonKesif > TimeSpan.FromSeconds(30)) KesfiBaslat(); }; // arada kurulanlar
            temaDegisti = (g, e) => { if (e.Category == UserPreferenceCategory.General || e.Category == UserPreferenceCategory.Accessibility || e.Category == UserPreferenceCategory.Color) W.Dispatcher.BeginInvoke(new Action(() => Tema.Uygula(W, Tema.Koyu(ayarlar.Tema)))); };
            SystemEvents.UserPreferenceChanged += temaDegisti;
            DilleriKur();
            AyarlariKur();
            DiliUygula();
        }

        static Window PencereYukle()
        {
            using (var o = new StreamReader(Kaynak("Pencere.xaml")))
            {
                string x = o.ReadToEnd();
                // Windows'ta animasyonlar kapatılmışsa tikler de kaymadan yer değiştirir.
                if (!Sahne.Hareketli) x = System.Text.RegularExpressions.Regex.Replace(x, "Duration=\"0:0:[0-9.]+\"", "Duration=\"0:0:0\"");
                return (Window)XamlReader.Parse(x);
            }
        }

        Satir YeniSatir(Uygulama u, string exe, bool yeni)
        {
            var s = new Satir(u, SatirDegisti, exe);
            if (exe == null) s.Sec(true, yeni);
            return s;
        }

        T Bul<T>(string ad) { return (T)W.FindName(ad); }
        static Stream Kaynak(string ad) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(ad); }

        static Bagis BagisOku() { using (var o = new StreamReader(Kaynak("bagis.json"))) return Bagis.Coz(o.ReadToEnd()); }

        void DilleriKur()
        {
            var pencere = Bul<Popup>("DilPenceresi"); var kutu = Bul<UniformGrid>("DilListe"); var ac = Bul<Button>("DilAc");
            var kapandi = DateTime.MinValue;
            for (int i = 0; i < Dil.Kodlar.Length; i++)
            {
                string kod = Dil.Kodlar[i];
                var d = new RadioButton { Style = (Style)W.FindResource("BayrakDugme"), Tag = kod, ToolTip = Dil.Adlar[i], Content = new Image { Source = (ImageSource)W.FindResource("Bayrak." + kod), Width = 39, Height = 26 } };
                System.Windows.Automation.AutomationProperties.SetName(d, Dil.Adlar[i]);
                d.Click += delegate { pencere.IsOpen = false; DilSec(kod); ac.Focus(); };
                kutu.Children.Add(d);
            }
            pencere.Closed += delegate { kapandi = DateTime.UtcNow; };
            // Açıkken düğmeye basınca pencere önce kendiliğinden kapanır; aynı tıklama onu yeniden açmasın.
            ac.Click += delegate { if ((DateTime.UtcNow - kapandi).TotalMilliseconds > 250) pencere.IsOpen = true; };
            pencere.Opened += delegate { foreach (RadioButton d in kutu.Children) if (d.IsChecked == true) d.Focus(); };
            kutu.PreviewKeyDown += (g, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Escape) { pencere.IsOpen = false; ac.Focus(); e.Handled = true; }
                var d = e.OriginalSource as RadioButton; // seçim düğmesi Enter'a kendiliğinden uymaz
                if (e.Key == System.Windows.Input.Key.Enter && d != null) { d.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, d)); e.Handled = true; }
            };
        }

        void AyarlariKur()
        {
            var pencere = Bul<Popup>("AyarPenceresi"); var ac = Bul<Button>("AyarAc");
            CheckBox oturum = Bul<CheckBox>("AyarOturum"), izin = Bul<CheckBox>("AyarIzin");
            var kapandi = DateTime.MinValue;
            Action oku = () => { oturum.IsChecked = acilis.Var(true); izin.IsChecked = acilis.Var(false); };
            pencere.Closed += delegate { kapandi = DateTime.UtcNow; };
            ac.Click += delegate { if ((DateTime.UtcNow - kapandi).TotalMilliseconds > 250) { oku(); pencere.IsOpen = true; } };
            pencere.Opened += delegate { foreach (string ad in new[] { "TemaOto", "TemaAcik", "TemaKoyu" }) { var d = Bul<RadioButton>(ad); if (d.IsChecked == true) d.Focus(); } };
            Action kapat = () => { pencere.IsOpen = false; ac.Focus(); }; // odak kaybolmasın
            Bul<FrameworkElement>("AyarKutu").PreviewKeyDown += (g, e) => { if (e.Key == System.Windows.Input.Key.Escape) { kapat(); e.Handled = true; } };
            RoutedEventHandler degisti = (g, e) =>
            {
                var k = (CheckBox)g;
                try { acilis.Ayarla(k == oturum, k.IsChecked == true); Hata(null); }
                catch (Exception h) { kapat(); Hata(Dil.M("ayarOlmadi", h.Message)); }
                oku();
            };
            oturum.Click += degisti; izin.Click += degisti;
            var haber = Bul<CheckBox>("AyarSurum"); haber.IsChecked = !ayarlar.SurumSorma;
            haber.Click += delegate { ayarlar.SurumSorma = haber.IsChecked != true; SurumGoster(yeniSurum, BuSurum); Kaydet(); SurumBak(); };
            foreach (string ad in new[] { "TemaOto", "TemaAcik", "TemaKoyu" })
            {
                var d = Bul<RadioButton>(ad); string secim = d.Tag as string;
                d.IsChecked = secim == (ayarlar.Tema == "acik" || ayarlar.Tema == "koyu" ? ayarlar.Tema : "");
                d.Click += delegate { ayarlar.Tema = secim == "" ? null : secim; Tema.Uygula(W, Tema.Koyu(ayarlar.Tema)); Kaydet(); };
            }
            var gunluk = Bul<CheckBox>("AyarGunluk"); gunluk.IsChecked = ayarlar.GunlukTut;
            gunluk.Click += delegate
            {
                bool tut = gunluk.IsChecked == true;
                Hata(null);
                if (tut && !GunluguAc()) { gunluk.IsChecked = false; kapat(); return; }
                if (!tut) Gunluk.Kapat("turned off in Settings");
                ayarlar.GunlukTut = tut; Kaydet();
            };
            Bul<Button>("GunlukGoster").Click += delegate { kapat(); GezginAc("/select,\"" + Gunluk.Yol + "\""); };
            Bul<Button>("Bildir").Click += delegate { kapat(); SayfaAc("https://github.com/YatkoRaca/underpass/issues/new/choose"); };
            Bul<Button>("HataDugme").Click += delegate { SayfaAc("windowsdefender://history"); };
            Bul<TextBlock>("Surum").Text = "Underpass " + BuSurum.ToString(3);
        }

        /// <summary>Açılamazsa nedeni ekranda yazar.</summary>
        bool GunluguAc()
        {
            try { Gunluk.Ac(); }
            catch (IOException e) { Hata(Dil.M("gunlukOlmadi", e.Message)); return false; }
            Bul<Button>("GunlukGoster").Visibility = Visibility.Visible;
            return true;
        }

        internal void DilSec(string kod)
        {
            ayarlar.Dil = kod; Dil.Sec(kod);
            Hata(null);
            DiliUygula();
            Kaydet();
        }

        void DiliUygula()
        {
            foreach (string a in Dil.Anahtarlar) W.Resources["M." + a] = Dil.M(a);
            W.Language = XmlLanguage.GetLanguage(Dil.Kod);
            Bul<FrameworkElement>("Kok").FlowDirection = Dil.SagdanSola ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            Bul<FrameworkElement>("AyarKutu").FlowDirection = Bul<FrameworkElement>("Kok").FlowDirection;
            Bul<Image>("DilBayrak").Source = (ImageSource)W.FindResource("Bayrak." + Dil.Kod);
            foreach (RadioButton d in Bul<UniformGrid>("DilListe").Children) d.IsChecked = Dil.Kod.Equals(d.Tag);
            string ad = Dil.M("dil") + ": " + Dil.Adlar[Array.IndexOf(Dil.Kodlar, Dil.Kod)];
            foreach (string t in new[] { "1", "5", "10", "20", "50", "100", "500" }) System.Windows.Automation.AutomationProperties.SetName(Bul<Button>("Bagis" + t), Dil.M("destekOl") + ": $" + t);
            var ac = Bul<Button>("DilAc"); ac.ToolTip = ad; System.Windows.Automation.AutomationProperties.SetName(ac, ad);
            foreach (var s in satirlar.Concat(bulunanTum)) s.DurumDegisti();
            if (tepsi != null) TepsiYaz();
            if (yeniSurum != null) Bul<TextBlock>("SurumMetni").Text = Dil.M("yeniSurum", yeniSurum);
            Suz();
            DurumuYaz();
        }

        /// <summary>Pencere genişledikçe yan yana daha çok karo sığar.</summary>
        void KaroSutunu()
        {
            var liste = Bul<ItemsControl>("Liste");
            var p = liste.Items.Count > 0 ? VisualTreeHelper.GetParent(liste.ItemContainerGenerator.ContainerFromIndex(0) ?? liste) as UniformGrid : null;
            if (p != null) p.Columns = Math.Max(2, (int)(liste.ActualWidth / 210));
        }

        /// <summary>Açılan sayfa hafifçe kayarak gelir.</summary>
        static void KayarakGel(FrameworkElement e, double x, double y)
        {
            if (!Sahne.Hareketli) return;
            var t = new TranslateTransform(x, y); e.RenderTransform = t; e.Opacity = 0;
            Sahne.Oynat(t, TranslateTransform.XProperty, 0, 320); Sahne.Oynat(t, TranslateTransform.YProperty, 0, 320); Sahne.Oynat(e, UIElement.OpacityProperty, 1, 260);
        }

        /// <summary>Program açılınca, günde bir kez. Motor o sırada çalışmaktadır, ekran hiçbir şeyi bekletmez.</summary>
        internal void GunlukDestek(DateTime gun)
        {
            string bugun = gun.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            if (!bagis.Var || !W.IsVisible || ayarlar.SonDestek == bugun || hataKutusu.Visibility == Visibility.Visible) return;
            ayarlar.SonDestek = bugun;
            if (ayarlar.OkumaHatasi == null) Kaydet();
            if (hataKutusu.Visibility == Visibility.Visible) return;
            elleAcildi = false; bagisEkrani.Goster(true);
        }

        /// <summary>Açılıştan biraz sonra, ardından günde bir. İnternet yoksa sessizce geçilir.</summary>
        void SurumBak()
        {
            if (ayarlar.SurumSorma) return;
            ThreadPool.QueueUserWorkItem(delegate
            {
                Version v = null;
                try { v = SonSurum(); } catch (Exception) { }
                if (v != null) W.Dispatcher.BeginInvoke(new Action(() => SurumGoster(v, BuSurum)));
            });
        }

        internal void SurumGoster(Version v, Version bu)
        {
            yeniSurum = v != null && v > bu && !ayarlar.SurumSorma && v.ToString() != ayarlar.GecilenSurum ? v : null;
            Bul<Border>("SurumKutusu").Visibility = yeniSurum == null ? Visibility.Collapsed : Visibility.Visible;
            if (yeniSurum == null) return;
            string m = Dil.M("yeniSurum", yeniSurum);
            Bul<TextBlock>("SurumMetni").Text = m;
            if (W.IsVisible || tepsi == null || soylenen == yeniSurum) return;
            soylenen = yeniSurum; // pencere kapalıyken bir kez saatin yanından söylenir
            tepsi.ShowBalloonTip(5000, "Underpass", m, Forms.ToolTipIcon.Info);
        }

        void BagisSayfasi(string tutar) { SayfaAc(bagis.Adres(tutar)); }

        void SayfaAc(string adres) { GezginAc("\"" + adres + "\""); }

        void GezginAc(string ne)
        {
            // Program yönetici izniyle çalışır, tarayıcı öyle açılmasın: adresi masaüstünün kendi Gezgin'i açar.
            try { using (System.Diagnostics.Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"), ne)) { } }
            catch (Exception e) { Hata(Dil.M("sayfaAcilamadi", e.Message)); }
        }

        /// <summary>Sessiz: Windows'la birlikte açılınca pencere çıkmaz, program saatin yanında bekler.</summary>
        public void Basla(bool sessiz)
        {
            this.sessiz = sessiz;
            string gunlukHatasi = null;
            if (ayarlar.GunlukTut && !GunluguAc()) { gunlukHatasi = hataMetni.Text; Bul<CheckBox>("AyarGunluk").IsChecked = false; } // motordan önce: açılış da yazılsın
            TepsiKur();
            if (sessiz) BellegiBirak(); else { W.Show(); KesfiBaslat(); }
            surumSayac.Start();
            try { acilis.Yenile(); } catch (Exception) { } // izinli kopya eski kalsa da çalışır
            if (ayarlar.MotorAcik) MotoruDurdur(); // geçen sefer düzgün kapanmamış
            if (ayarlar.Acik) AcKapat(true, false);
            else try { Yerel.Denetle(AppDomain.CurrentDomain.BaseDirectory); } catch (MotorHatasi e) { Hata(e.Message, e.Antivirus); } // antivirüs sürücüyü sildiyse anahtar açılmadan söylenir
            if (ayarlar.OkumaHatasi != null && hataKutusu.Visibility != Visibility.Visible) Hata(ayarlar.OkumaHatasi);
            if (gunlukHatasi != null && hataKutusu.Visibility != Visibility.Visible) Hata(gunlukHatasi);
        }

        void AcKapat(bool ac, bool sakla)
        {
            Hata(null);
            try
            {
                if (ac) { motor.Baslat(AppDomain.CurrentDomain.BaseDirectory); ayarlar.MotorAcik = true; if (ayarlar.OkumaHatasi == null) Kaydet(); } else MotoruDurdur();
            }
            catch (MotorHatasi e) { Hata(e.Message, e.Antivirus); sakla = false; }
            catch (Exception e) { Hata(Dil.M("acilamadi", e.Message)); sakla = false; }
            DurumuYaz();
            denenenler.Clear(); TakiliAra();
            if (sakla) { ayarlar.Acik = ac; Kaydet(); }
            if (ac && motor.Calisiyor) { GunlukDestek(DateTime.Now); BenzeriniAra(); }
        }

        /// <summary>Sürücü kendiliğinden durdu. Dosyası silinmişse neden budur; değilse yeniden açması söylenir.</summary>
        void SurucuDurdu(string h)
        {
            MotoruDurdur();
            string silinen = new[] { "WinDivert.dll", "WinDivert64.sys" }.FirstOrDefault(ad => !File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ad)));
            if (silinen != null) Hata(Dil.M("dosyaYok", silinen), true); else Hata(Dil.M("tekrarAc", h));
            DurumuYaz();
        }

        /// <summary>Aynı işi yapan başka bir program açıksa ikisi aynı bağlantıyı birden bozabilir.</summary>
        void BenzeriniAra()
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                string ad = null;
                foreach (string b in new[] { "goodbyedpi", "winws", "winws2" })
                    foreach (var p in System.Diagnostics.Process.GetProcessesByName(b)) using (p) ad = b == "goodbyedpi" ? "GoodbyeDPI" : "zapret";
                if (ad != null) W.Dispatcher.BeginInvoke(new Action(() => { if (acik && hataKutusu.Visibility != Visibility.Visible) Hata(Dil.M("cakisma", ad)); }));
            });
        }

        /// <summary>Kapanma anı saklanır: ondan önce açılmış uygulama engeli aşarak çalışıyor olabilir, kendiliğinden kapatılmaz.</summary>
        void MotoruDurdur()
        {
            motor.Durdur();
            if (!ayarlar.MotorAcik) return;
            ayarlar.MotorAcik = false; ayarlar.SonDurus = DateTime.UtcNow;
            if (ayarlar.OkumaHatasi == null) Kaydet();
        }

        /// <summary>
        /// Önceden açılıp engele takılmış uygulama var mı diye yarım dakika sık, sonra beş dakikaya kadar seyrek bakılır: uzun süredir takılı
        /// duran Discord denemelerinin arasını açar, kısa aramada hiç görünmeyebilir.
        /// </summary>
        void TakiliAra() { takiliTur = 0; takiliSayac.Interval = TimeSpan.FromSeconds(0.5); if (motor.Calisiyor) takiliSayac.Start(); else takiliSayac.Stop(); }

        void TakiliBak()
        {
            foreach (var s in satirlar) if (s.Takili != null && !Yeniden.Yasiyor(s.Takili)) s.Takili = null; // kullanıcı kendisi kapatmış
            if (++takiliTur == 1) takiliSayac.Interval = TimeSpan.FromSeconds(2); // ilk bakış hemen: önceden açık uygulama beklemeden yeşile döner
            if (takiliTur == 15) takiliSayac.Interval = TimeSpan.FromSeconds(5);
            if (takiliTur > 70) { if (!motor.Calisiyor || !satirlar.Any(s => s.Takili != null)) takiliSayac.Stop(); return; }
            if (takiliBakiyor) return;
            takiliBakiyor = true;
            bool bekleyen = satirlar.Any(s => s.Bekliyor);
            ThreadPool.QueueUserWorkItem(delegate
            {
                List<Takili> l = new List<Takili>(); var bagli = new List<Uygulama>();
                try { l = motor.Takililar(); if (bekleyen) bagli = motor.Baglilar(); } catch (Exception) { }
                W.Dispatcher.BeginInvoke(new Action(() => { takiliBakiyor = false; foreach (var u in bagli) GorulduGoster(u); TakiliGoster(l, DateTime.UtcNow); }));
            });
        }

        internal void TakiliGoster(List<Takili> l, DateTime simdi)
        {
            if (!acik) return;
            foreach (var t in l)
            {
                var s = SatirBul(t.Uygulama);
                if (s != null) Gunluk.Degisince("stuck decision " + s.Ad, "selected " + s.Aktif + ", connected " + s.Gecti + ", restarting " + s.Yenileniyor + ", button " + (s.Takili != null) + ", main process " + (t.Kok != null) + ", has other connections " + t.Canli +
                    (t.Kok == null ? "" : ", opened before Underpass was last turned off " + (t.Kok.An <= ayarlar.SonDurus) + ", had connected in this session " + (s.SonGecis >= t.Kok.An) + ", may restart by itself " + t.Kendiliginden(simdi) + ", already tried " + denenenler.Contains(s)));
                if (s == null || !s.Aktif || s.Gecti || s.Yenileniyor || s.Takili != null || t.Kok == null) continue;
                if (s.IlkTakili == null) s.IlkTakili = simdi;
                if (simdi - s.IlkTakili < TimeSpan.FromSeconds(6)) continue;
                // Bu açılışında bir kez bağlanmış olana (sesli sohbet ya da oyun sürüyor olabilir) ancak kullanıcı isterse dokunulur.
                if (s.SonGecis < t.Kok.An && !(t.Kok.An <= ayarlar.SonDurus) && t.Kendiliginden(simdi) && denenenler.Add(s)) YenidenBaslat(s, t.Kok, s.Uygulama.Hazir && s.Ad == "Discord", true);
                else s.Takili = t.Kok;
            }
        }

        void YenidenBaslat(Satir s, Islem kok, bool zorla, bool kendiliginden)
        {
            var u = s.Uygulama.Kopya();
            s.Takili = null; s.Yenileniyor = true;
            ThreadPool.QueueUserWorkItem(delegate
            {
                bool oldu = false;
                Gunluk.Yaz("RESTARTING " + u.Ad + (kendiliginden ? " (automatically)" : " (button)"));
                try { oldu = Yeniden.Baslat(u, kok, zorla); } catch (Exception e) { Gunluk.Hata("restart", e); }
                Gunluk.Yaz("restart result " + u.Ad + ": " + oldu);
                W.Dispatcher.BeginInvoke(new Action(() =>
                {
                    s.IlkTakili = null;
                    if (!oldu && kendiliginden && Yeniden.Yasiyor(kok)) { s.Yenileniyor = false; s.Takili = kok; return; } // kapanmak istemedi, karar kullanıcının
                    if (!oldu) { s.Yenileniyor = false; Hata(Dil.M("yenidenOlmadi", s.Ad)); return; }
                    var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(20) };
                    t.Tick += delegate { t.Stop(); if (s.Yenileniyor) s.Yenileniyor = false; };
                    t.Start();
                    TakiliAra();
                }));
            });
        }

        void KesfiBaslat()
        {
            if (araniyor) return;
            araniyor = true; Suz();
            Kesif.Baslat(l => W.Dispatcher.Invoke(new Action(() => BulunanlariGoster(l))),
                (ad, g) => W.Dispatcher.BeginInvoke(new Action(() => { foreach (var s in satirlar.Concat(bulunanTum)) if (s.SimgeAdi == ad && s.Simge == null) s.Simge = g; }), DispatcherPriority.Background),
                () => (IEnumerable<string>)W.Dispatcher.Invoke(new Func<IEnumerable<string>>(() => satirlar.Concat(bulunanTum).Where(s => s.Simge == null && s.SimgeAdi != null).Select(s => s.SimgeAdi).Distinct().ToList())));
        }

        internal void BulunanlariGoster(List<Bulunan> l)
        {
            araniyor = false; sonKesif = DateTime.UtcNow;
            var eski = bulunanTum;
            // Listeden silinmiş Discord ya da Roblox sonradan kurulduysa hazır tanımıyla, bütün klasörüyle geri sunulur.
            foreach (var u in Ayarlar.Varsayilan().Uygulamalar.Where(u => !satirlar.Any(s => s.Uygulama.Hazir && s.Ad == u.Ad)))
            {
                var b = l.FirstOrDefault(x => u.Kapsar(x.Exe)); string exe = b != null ? b.Exe : Kesif.Yeri(u);
                if (string.IsNullOrEmpty(exe)) continue;
                u.Aktif = false;
                l = l.Where(x => !u.Kapsar(x.Exe)).Concat(new[] { new Bulunan { Uygulama = u, Exe = exe, Simge = b != null ? b.Simge : exe } }).OrderBy(x => x.Uygulama.Ad, StringComparer.CurrentCultureIgnoreCase).ToList();
            }
            // Zaten bilinenlerin satırı (simgesi, seçimi) olduğu gibi kalır.
            bulunanTum = l.Select(b => eski.FirstOrDefault(s => s.Yol == b.Uygulama.Yollar[0]) ?? new Satir(b.Uygulama, SatirDegisti, b.Exe) { SimgeAdi = b.Simge }).ToList();
            foreach (var s in satirlar)
            {
                var b = l.FirstOrDefault(x => s.Uygulama.Kapsar(x.Exe));
                string yer = b != null ? b.Exe : Kesif.Yeri(s.Uygulama);
                if (s.Simge == null) s.SimgeAdi = b != null ? b.Simge : string.IsNullOrEmpty(yer) ? Kesif.SimgeKaynagi(s.Yol) : yer;
                s.Bulunamadi = yer == null;
            }
            Suz();
            DurumuGoster(acik); // kurulu olmadığı şimdi anlaşılanlar
        }

        /// <summary>Alttaki listeyi yeniler: henüz seçilmemiş ve aramaya uyanlar.</summary>
        void Suz()
        {
            string a = ara.Text.Trim();
            var kalan = bulunanTum.Where(s => !s.Secili && !satirlar.Any(x => x.Uygulama.Kapsar(s.Exe))).ToList();
            var uyan = kalan.Where(s => Uyuyor(s.Ad, a)).ToList();
            if (!kalan.SequenceEqual(secilmeyen)) { secilmeyen = kalan; SahneyiYaz(); }
            if (!uyan.SequenceEqual(bulunanlar)) { bulunanlar.Clear(); foreach (var s in uyan) bulunanlar.Add(s); }
            bulunanBos.Text = uyan.Count > 0 ? "" : bulunanTum.Count == 0 && araniyor ? Dil.M("araniyor")
                            : kalan.Count > 0 ? Dil.M("bulunamadi", a)
                            : bulunanTum.Count > 0 ? Dil.M("hepsiYukarida") : Dil.M("uygulamaYok");
            bulunanBos.Visibility = uyan.Count > 0 ? Visibility.Collapsed : Visibility.Visible;
        }

        /// <summary>Sahnede bilgisayardaki bütün uygulamalar durur. Kurulu olmayan yer tutmaz.</summary>
        void SahneyiYaz()
        {
            sahne.Guncelle(satirlar.Where(s => !s.Yok).Concat(secilmeyen), acik);
        }

        /// <summary>Türkçede I'nın küçüğü ı'dır; "instagram" yazınca Instagram da bulunsun diye iki kurala da bakılır.</summary>
        internal static bool Uyuyor(string ad, string aranan)
        {
            const CompareOptions o = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
            return CultureInfo.InvariantCulture.CompareInfo.IndexOf(ad, aranan, o) >= 0 || CultureInfo.CurrentCulture.CompareInfo.IndexOf(ad, aranan, o) >= 0;
        }

        void SatirDegisti(Satir s)
        {
            if (!s.Secili)
            {
                s.Sec(true, true);
                satirlar.Add(s);
                Suz();
                OdakVer(s);
            }
            ListeDegisti();
        }

        /// <summary>Satır yukarıdaki listeye taşınınca klavye odağı da onunla gider.</summary>
        void OdakVer(Satir s)
        {
            // Fareyle tıklayanın baktığı yer kaymasın.
            var son = System.Windows.Input.InputManager.Current.MostRecentInputDevice;
            if (son is System.Windows.Input.MouseDevice || son is System.Windows.Input.TouchDevice || son is System.Windows.Input.StylusDevice) return;
            W.Dispatcher.BeginInvoke(new Action(() =>
            {
                var k = Bul<ItemsControl>("Liste").ItemContainerGenerator.ContainerFromItem(s) as FrameworkElement;
                var anahtar = k == null ? null : AnahtarBul(k);
                if (anahtar != null) anahtar.Focus();
            }), DispatcherPriority.Loaded);
        }

        static CheckBox AnahtarBul(DependencyObject o)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++)
            {
                var c = VisualTreeHelper.GetChild(o, i);
                var b = c as CheckBox ?? AnahtarBul(c);
                if (b != null) return b;
            }
            return null;
        }

        void DurumuYaz() { DurumuGoster(motor.Calisiyor); }

        internal void DurumuGoster(bool acik)
        {
            bool degisti = this.acik != acik;
            this.acik = acik;
            int n = satirlar.Count(s => s.Tik);
            anaAnahtar.IsChecked = acik;
            durum.Text = Dil.M(acik ? "acik" : "kapali");
            if (degisti) KayarakGel(Bul<FrameworkElement>("DurumAlani"), 0, 14);
            durumAlt.Text = !acik ? Dil.M("kapaliAlt")
                          : n == 0 ? Dil.M("acikAlt0")
                          : n == 1 ? Dil.M("acikAlt1") : Dil.M("acikAltN", n);
            if (!acik) foreach (var s in satirlar) s.Kullanildi(false);
            SahneyiYaz();
            KaroSutunu();
            if (tepsi != null) TepsiYaz();
        }

        internal void HataGoster(string m, bool antivirus) { Hata(m, antivirus); }
        void Hata(string m, bool antivirus = false)
        {
            if (m != null) Gunluk.Yaz("ERROR SHOWN: " + m);
            Bul<Button>("HataDugme").Visibility = antivirus ? Visibility.Visible : Visibility.Collapsed;
            if (m != null) bagisEkrani.Kapat(); // hata ana sayfada yazar
            hataKutusu.Visibility = m == null ? Visibility.Collapsed : Visibility.Visible; // önce görünür: ekran okuyucu metni ancak o zaman okur
            hataMetni.Text = m ?? "";
            if (m != null && tepsi != null && !W.IsVisible) tepsi.ShowBalloonTip(5000, "Underpass", m, Forms.ToolTipIcon.Warning); // pencere kapalıyken saatin yanından söylenir
        }

        Satir SatirBul(Uygulama u) { return satirlar.FirstOrDefault(x => x.Ad == u.Ad && x.Uygulama.Yollar.SequenceEqual(u.Yollar)); }

        internal void KullanimGoster(Uygulama u)
        {
            var s = SatirBul(u);
            if (s == null || !acik || !s.Aktif) return;
            bool yeni = !s.Gecti;
            s.Kullanildi(true); // son geçiş anı her seferinde tazelenir
            if (yeni) DurumuGoster(acik);
        }

        internal void GorulduGoster(Uygulama u)
        {
            var s = SatirBul(u);
            if (s == null || !acik) return;
            bool gecmisti = s.Gecen;
            s.Gorundu();
            if (s.Gecen != gecmisti) DurumuGoster(acik);
        }

        void ListeDegisti()
        {
            ayarlar.Uygulamalar = satirlar.Select(s => s.Uygulama).ToList();
            motor.ListeyiAyarla(ayarlar.Uygulamalar);
            DurumuYaz();
            TakiliAra();
            Kaydet();
        }

        void Kaydet()
        {
            try { kaydet(ayarlar); }
            catch (Exception e) { Hata(Dil.M("kaydedilemedi", e.Message)); }
        }

        void SatirTiklandi(object g, RoutedEventArgs e)
        {
            var d = e.OriginalSource as Button;
            if (d == null || !(d.DataContext is Satir)) return;
            var s = (Satir)d.DataContext;
            if ("Yeniden".Equals(d.Tag) && s.Takili != null) { Hata(null); YenidenBaslat(s, s.Takili, false, false); }
            if (!"Sil".Equals(d.Tag)) return;
            int sira = satirlar.IndexOf(s);
            satirlar.Remove(s);
            s.Sec(false, false);
            Hata(null);
            Suz();
            if (satirlar.Count > 0) OdakVer(satirlar[Math.Min(sira, satirlar.Count - 1)]);
            ListeDegisti();
        }

        void ExeSec()
        {
            var d = new Microsoft.Win32.OpenFileDialog
            {
                Title = Dil.M("exeBaslik"),
                Filter = Dil.M("exeTuru") + " (*.exe; *.lnk; *.url)|*.exe;*.lnk;*.url",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                DereferenceLinks = false, CheckFileExists = true,
            };
            if (d.ShowDialog(W) == true) ExeEkle(d.FileName);
        }

        internal void ExeEkle(string yol)
        {
            if (yol.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) || yol.EndsWith(".url", StringComparison.OrdinalIgnoreCase))
            {
                yol = Kesif.KisayolHedefi(yol) ?? "";
                var oyun = Kesif.MagazaOyunu(yol);
                if (oyun != null) { oyun.Uygulama.Aktif = true; Ekle(oyun.Uygulama, oyun.Exe); return; }
                Uri dosya;
                if (yol.StartsWith("file:", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(yol, UriKind.Absolute, out dosya)) yol = dosya.LocalPath;
                // Web ya da ağ adresine giden kısayol: program yönetici izniyle çalışır, başkasının sunucusuna bağlanmasın.
                if (!System.Text.RegularExpressions.Regex.IsMatch(yol, @"^[A-Za-z]:\\") || !File.Exists(yol)) yol = "";
            }
            if (yol == "") { Hata(Dil.M("kisayolYanlis")); return; }
            // Seçilen yol bir bağlantıdan geçiyorsa (junction, subst) Windows çalışan programı asıl yoluyla bildirir; o saklanır.
            string asil = Yerel.ProgramYolu(yol);
            if (asil == null) { Hata(Dil.M("exeDegil")); return; }
            var yeni = Uygulama.ExedenYap(asil);
            if (Uygulama.SistemExe(asil)) { Hata(Dil.M("exeOlmaz")); return; }
            Ekle(yeni, asil);
        }

        void Ekle(Uygulama yeni, string secilen)
        {
            Hata(null);
            if (!yeni.Kapsar(secilen)) secilen = yeni.Yollar[0]; // Opera: launcher.exe değil opera.exe
            var var = satirlar.FirstOrDefault(s => s.Uygulama.Kapsar(secilen));
            if (var != null) { var.Aktif = true; Hata(Dil.M("zatenListede", var.Ad)); return; }
            // Bilgisayarda bulunanlardan biriyse onun adı ve simgesi kullanılır.
            var bulunan = bulunanTum.FirstOrDefault(s => !s.Secili && (s.Yol.Equals(yeni.Yollar[0], StringComparison.OrdinalIgnoreCase) || (yeni.Kapsar(s.Exe) && s.Uygulama.Kapsar(secilen))));
            if (bulunan != null) { bulunan.Aktif = true; return; }
            var satir = YeniSatir(yeni, null, true);
            satirlar.Add(satir);
            string logo = Kesif.SimgeKaynagi(secilen);
            if (logo != null) { satir.SimgeAdi = logo; satir.Simge = Kesif.SimgeAl(logo, 64); }
            Suz();
            ListeDegisti();
            OdakVer(satir);
        }

        void TepsiKur()
        {
            Yerel.GorevCubuguHaberiniAl();
            var menu = new Forms.ContextMenuStrip();
            menu.Items.Add("", null, delegate { OneGetir(); });
            menu.Items.Add("", null, delegate { cikiyor = true; W.Close(); });
            tepsi = new Forms.NotifyIcon { Visible = true, Text = "Underpass", ContextMenuStrip = menu };
            using (var s = Kaynak("Underpass.ico")) tepsi.Icon = new System.Drawing.Icon(s, Forms.SystemInformation.SmallIconSize);
            tepsi.DoubleClick += delegate { OneGetir(); };
            tepsi.BalloonTipClicked += delegate { OneGetir(); };
            TepsiYaz();
        }

        void TepsiYaz()
        {
            tepsi.Text = "Underpass: " + Dil.M(acik ? "acik" : "kapali");
            tepsi.ContextMenuStrip.Items[0].Text = Dil.M("goster"); tepsi.ContextMenuStrip.Items[1].Text = Dil.M("cikis");
        }

        public void OneGetir()
        {
            W.Show();
            if (sessiz) { sessiz = false; KesfiBaslat(); if (motor.Calisiyor) GunlukDestek(DateTime.Now); }
            if (W.WindowState == WindowState.Minimized) W.WindowState = WindowState.Normal;
            W.Activate();
        }

        /// <summary>Pencere gizlenince çizim için tutulan bellek Windows'a geri verilir; motor kendi kullandığını hemen geri alır.</summary>
        void BellegiBirak()
        {
            if (W.IsVisible && W.WindowState != WindowState.Minimized) return;
            var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
            t.Tick += delegate
            {
                t.Stop();
                if (W.IsVisible && W.WindowState != WindowState.Minimized) return; // arada geri açıldı
                GC.Collect();
                Yerel.BellegiBirak();
            };
            t.Start();
        }

        /// <summary>Açıkken çarpı işareti pencereyi saate yakın simgeye küçültür; kapalıyken programdan çıkar.</summary>
        void Kapaniyor(object g, CancelEventArgs e)
        {
            if (!cikiyor && motor.Calisiyor && tepsi != null)
            {
                e.Cancel = true;
                W.Hide();
                if (!tepsiAnlatildi)
                {
                    tepsiAnlatildi = true;
                    tepsi.ShowBalloonTip(5000, Dil.M("surmekte"), Dil.M("surmekteAlt"), Forms.ToolTipIcon.Info);
                }
                return;
            }
            Birak();
        }

        public void Birak()
        {
            SystemEvents.UserPreferenceChanged -= temaDegisti;
            takiliSayac.Stop(); surumSayac.Stop();
            MotoruDurdur();
            if (tepsi != null) { tepsi.Visible = false; tepsi.Dispose(); tepsi = null; }
        }
    }
}
