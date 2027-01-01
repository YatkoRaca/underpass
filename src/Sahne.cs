// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Underpass
{
    /// <summary>
    /// Pencerenin üstündeki güvenlik kontrolü. Süs değil, durumun kendisi: tiki kapalı uygulamalar solda durur (çok kullanılanlar büyük,
    /// kalanı küçük yığın), tiki açık olan kontrol sırasına yürür, engelli bir siteye gerçekten bağlanınca taranıp korumalı alana geçer.
    /// Sürekli dönen hareketler yalnızca pencere öndeyken çalışır; oyun oynarken bilgisayarı yormaz.
    /// </summary>
    class Sahne
    {
        const double Aralik = 42, SiraBas = 236, SagBas = 344, Zemin = 160, En = 38, Boy = 50, Bacak = 12, Kucuk = 15 / En, Orta = 34 / En;
        const int OndeSayisi = 2, YiginSirasi = 5;

        enum Hal { Yigin, Onde, Sira, Gecti }

        class Yer
        {
            public Hal Hal; public double X, Y = Zemin, Olcek = 1, Egim; public bool Gorunur = true;
            public bool Ayni(Yer o) { return X == o.X && Y == o.Y && Olcek == o.Olcek && Egim == o.Egim; }
        }

        class Kisi
        {
            public ContentPresenter El; public Yer Yer; public bool Geciyor;
            public readonly TranslateTransform Konum = new TranslateTransform(); public readonly ScaleTransform Olcek = new ScaleTransform(); public readonly RotateTransform Egim = new RotateTransform();
            public T Parca<T>(string ad) where T : class { El.ApplyTemplate(); return El.ContentTemplate.FindName(ad, El) as T; }
        }

        // Solda büyük duranlar: engele en çok takılan ya da en çok kullanılan önce. Bilgisayarda olmayanın yerini sıradaki alır.
        static readonly string[] CokKullanilan = { "Roblox", "Discord", "Brave", "Google Chrome", "Opera", "Steam", "Spotify", "Epic Games", "Telegram", "WhatsApp", "Instagram", "TikTok", "Firefox", "Mozilla", "Microsoft Edge", "Edge" };

        readonly Window w;
        readonly FrameworkElement alan;
        readonly Canvas katman, kutlama;
        readonly TextBlock solFazla, siraFazla, sagFazla;
        readonly DataTemplate sablon;
        readonly Dictionary<Satir, Kisi> kisiler = new Dictionary<Satir, Kisi>();
        readonly List<Satir> gelenler = new List<Satir>(); // korumalı alandakiler, son gelen başta: kapının önünü boşaltır, öbürleri sağa kayar
        bool acik, donuyor;
        int gecenler, siraBekler; // biri taranırken arkasındaki bu kadar bekleyip öne yürür
        double gen;
        IEnumerable<Satir> son = new Satir[0];

        public Sahne(Window w)
        {
            this.w = w;
            alan = Bul<FrameworkElement>("SahneAlani"); katman = Bul<Canvas>("Kisiler"); kutlama = Bul<Canvas>("Kutlama");
            solFazla = Bul<TextBlock>("SolFazla"); siraFazla = Bul<TextBlock>("SiraFazla"); sagFazla = Bul<TextBlock>("SagFazla");
            sablon = (DataTemplate)w.FindResource("Kisi");
            alan.SizeChanged += delegate { if (Math.Abs(gen - Genislik()) > 0.5) Guncelle(son, acik); };
            w.Activated += delegate { Dondur(); };
            w.Deactivated += delegate { Dondur(); };
            alan.IsVisibleChanged += delegate { Dondur(); }; // pencere gizlenince ve Top 10 sayfası açılınca
        }

        T Bul<T>(string ad) { return (T)w.FindName(ad); }

        public static bool Hareketli { get { return SystemParameters.ClientAreaAnimation; } }

        double Genislik() { return Math.Max(440, Math.Min(580, alan.ActualWidth > 0 ? alan.ActualWidth : 540)); }

        internal static int Oncelik(Satir s)
        {
            int i = Array.FindIndex(CokKullanilan, a => s.Ad.StartsWith(a, StringComparison.OrdinalIgnoreCase));
            if (i < 0) i = CokKullanilan.Length;
            return s.Secili ? i : i + 100; // kullanıcının kendi seçtiği her zaman önde
        }

        public void Guncelle(IEnumerable<Satir> satirlar, bool acikMi)
        {
            son = satirlar.ToList(); gen = Genislik();
            bool degisti = acik != acikMi; acik = acikMi;
            var yerler = Yerlestir(son);
            foreach (var eski in kisiler.Keys.Where(s => !yerler.ContainsKey(s)).ToList()) { Gonder(kisiler[eski]); kisiler.Remove(eski); }
            siraBekler = yerler.Any(y => y.Value.Hal == Hal.Gecti && kisiler.ContainsKey(y.Key) && kisiler[y.Key].Yer.Hal != Hal.Gecti) ? 950 : 0;
            foreach (var y in yerler) Tasi(y.Key, y.Value);
            int gecen = yerler.Values.Count(y => y.Hal == Hal.Gecti);
            // Korumalı alan: geçen her uygulamayla şehirde bir grup pencere daha yanar.
            for (int i = 0; i < 6; i++) Oynat(Bul<UIElement>("Pencere" + i), UIElement.OpacityProperty, !acik ? 0.1 : i < gecen * 2 ? 1 : i == 5 ? 0.45 : 0.16, 500, gecen > 0 && acik ? 1500 + i * 90 : 0);
            Oynat(Bul<UIElement>("Kubbe"), UIElement.OpacityProperty, !acik ? 0.12 : gecen > 0 ? 1 : 0.55, 700);
            if (degisti) Oynat(Bul<UIElement>("Safak"), UIElement.OpacityProperty, acik ? 1 : 0, acik ? 1400 : 500);
            KapiYaz();
        }

        /// <summary>Herkesin duracağı yer. Dar pencerede sıra kısalır, sığmayanlar "+3" diye yazılır.</summary>
        Dictionary<Satir, Yer> Yerlestir(IEnumerable<Satir> satirlar)
        {
            var d = new Dictionary<Satir, Yer>();
            double sol = (480 - gen) / 2, sag = 480 - sol;
            var aktif = satirlar.Where(s => s.Aktif).ToList();
            var bos = satirlar.Where(s => !s.Aktif).OrderBy(Oncelik).ThenBy(s => s.Ad, StringComparer.CurrentCultureIgnoreCase).ToList();

            int enCok = gen >= 530 ? 3 : 2, i = 0;
            var sira = aktif.Where(s => !s.Gecen).ToList();
            foreach (var s in sira) { d[s] = new Yer { Hal = Hal.Sira, X = SiraBas - Math.Min(i, enCok - 1) * Aralik, Gorunur = i < enCok }; i++; }
            Fazla(siraFazla, sira.Count - enCok, SiraBas - (enCok - 1) * Aralik);

            int sagCok = Math.Max(2, (int)((sag - En / 2 - 6 - SagBas) / Aralik) + 1); i = 0;
            var gecti = aktif.Where(s => s.Gecen).ToList();
            gelenler.RemoveAll(s => !gecti.Contains(s));
            foreach (var s in gecti.Except(gelenler).ToList()) gelenler.Insert(0, s);
            gecti = gelenler;
            foreach (var s in gecti) { d[s] = new Yer { Hal = Hal.Gecti, X = SagBas + Math.Min(i, sagCok - 1) * Aralik, Gorunur = i < sagCok }; i++; }
            Fazla(sagFazla, gecti.Count - sagCok, SagBas + (sagCok - 1) * Aralik);

            double yigin = sol + 46; i = 0;
            foreach (var s in bos.Take(OndeSayisi)) d[s] = new Yer { Hal = Hal.Onde, X = yigin + 60 + i++ * 37, Y = Zemin - 8, Olcek = Orta };
            // Yığın: altta beş, üstünde dört... her logo biraz yamuk durur.
            i = 0; int kat = 0, katta = YiginSirasi;
            var kucuk = bos.Skip(OndeSayisi).ToList(); int sigan = YiginSirasi * (YiginSirasi + 1) / 2;
            foreach (var s in kucuk.Take(sigan))
            {
                int n = Math.Min(katta, kucuk.Count - (sigan - katta * (katta + 1) / 2));
                d[s] = new Yer { Hal = Hal.Yigin, X = yigin + (i - (n - 1) / 2.0) * 16.5, Y = Zemin - 2 - kat * 14.5 + Bacak * Kucuk, Olcek = Kucuk, Egim = (i * 7 + kat * 11) % 5 * 5 - 10 };
                if (++i == katta) { i = 0; kat++; katta--; }
            }
            Fazla(solFazla, kucuk.Count - sigan, yigin);
            return d;
        }

        static void Fazla(TextBlock t, int n, double x)
        {
            t.Text = n > 0 ? "+" + n : "";
            Canvas.SetLeft(t, x - t.Width / 2);
        }

        void Tasi(Satir s, Yer yeni)
        {
            Kisi k;
            if (!kisiler.TryGetValue(s, out k))
            {
                k = new Kisi { Yer = yeni };
                k.El = new ContentPresenter { Content = s, ContentTemplate = sablon, Width = En, Height = Boy, Opacity = 0, RenderTransformOrigin = new Point(0.5, 1), RenderTransform = new TransformGroup { Children = { k.Olcek, k.Egim, k.Konum } } };
                Canvas.SetLeft(k.El, -En / 2); Canvas.SetTop(k.El, -Boy);
                katman.Children.Add(k.El); kisiler.Add(s, k);
                Koy(k, yeni);
                Oynat(k.El, UIElement.OpacityProperty, yeni.Gorunur ? 1 : 0, 300);
                return;
            }
            var eski = k.Yer; k.Yer = yeni;
            if (eski.Hal != Hal.Gecti && yeni.Hal == Hal.Gecti) { Gecir(k); return; }
            if (eski.Hal == Hal.Gecti && yeni.Hal != Hal.Gecti) // kapatıldı: kapıdan geri yürümez, yerinde belirir
            {
                if (k.Geciyor) { k.Geciyor = false; gecenler--; }
                Koy(k, yeni);
                if (Hareketli && yeni.Gorunur) k.El.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, Sure(300)));
                else Oynat(k.El, UIElement.OpacityProperty, yeni.Gorunur ? 1 : 0, 0);
                return;
            }
            if (!k.Geciyor && !eski.Ayni(yeni)) Yuru(k, eski);
            if (eski.Gorunur != yeni.Gorunur) Oynat(k.El, UIElement.OpacityProperty, yeni.Gorunur ? 1 : 0, 250);
        }

        /// <summary>Hareketsiz yerleştirir, süren her hareketi bitirir.</summary>
        void Koy(Kisi k, Yer y)
        {
            Birak(k.Konum, TranslateTransform.XProperty, y.X); Birak(k.Konum, TranslateTransform.YProperty, y.Y);
            Birak(k.Olcek, ScaleTransform.ScaleXProperty, y.Olcek); Birak(k.Olcek, ScaleTransform.ScaleYProperty, y.Olcek);
            Birak(k.Egim, RotateTransform.AngleProperty, y.Egim);
            foreach (string b in new[] { "Bacak1", "Bacak2" }) Birak(k.Parca<RotateTransform>(b), RotateTransform.AngleProperty, 0);
            Birak(k.Parca<TranslateTransform>("Hop"), TranslateTransform.YProperty, 0);
            Durus(k, 0);
        }

        static void Birak(Animatable o, DependencyProperty p, double deger) { if (o == null) return; o.BeginAnimation(p, null); o.SetValue(p, deger); }

        /// <summary>Kollar geçince havaya kalkar; yığındakinin kolu bacağı görünmez.</summary>
        void Durus(Kisi k, int ms)
        {
            bool mutlu = k.Yer.Hal == Hal.Gecti && !k.Geciyor;
            Oynat(k.Parca<RotateTransform>("Kol1"), RotateTransform.AngleProperty, mutlu ? 85 : 0, ms);
            Oynat(k.Parca<RotateTransform>("Kol2"), RotateTransform.AngleProperty, mutlu ? -85 : 0, ms);
            Oynat(k.Parca<UIElement>("Uzuv"), UIElement.OpacityProperty, k.Yer.Hal == Hal.Yigin ? 0 : 1, ms);
            Oynat(k.Parca<UIElement>("Golge"), UIElement.OpacityProperty, k.Yer.Hal == Hal.Yigin ? 0 : 1, ms);
            Panel.SetZIndex(k.El, k.Geciyor ? 3 : k.Yer.Hal == Hal.Yigin ? 0 : k.Yer.Hal == Hal.Onde ? 1 : 2);
        }

        void Yuru(Kisi k, Yer eski)
        {
            var y = k.Yer;
            bool yiginda = eski.Hal == Hal.Yigin && y.Hal == Hal.Yigin; // yığın yeniden dizilirken yürünmez, kayılır
            int ms = yiginda ? 300 : (int)Math.Max(350, Math.Min(1500, Math.Abs(y.X - k.Konum.X) * 7.5));
            int bekle = eski.Hal == Hal.Sira && y.Hal == Hal.Sira ? siraBekler : 0;
            var duz = new SineEase { EasingMode = EasingMode.EaseInOut };
            Oynat(k.Konum, TranslateTransform.XProperty, y.X, ms, bekle, duz); Oynat(k.Konum, TranslateTransform.YProperty, y.Y, ms, bekle, duz);
            Oynat(k.Olcek, ScaleTransform.ScaleXProperty, y.Olcek, ms, 0, duz); Oynat(k.Olcek, ScaleTransform.ScaleYProperty, y.Olcek, ms, 0, duz);
            Oynat(k.Egim, RotateTransform.AngleProperty, y.Egim, ms / 2);
            if (!yiginda) Adimla(k, bekle + ms, bekle, bekle + ms);
            Durus(k, 250);
        }

        /// <summary>Bacakları verilen aralıklarda (başlangıç, bitiş, ...) sallar, gövdeyi her adımda hafifçe kaldırır.</summary>
        static void Adimla(Kisi k, int toplam, params int[] aralik)
        {
            if (!Hareketli) return;
            const int Adim = 130;
            for (int b = 0; b < 3; b++)
            {
                var a = new DoubleAnimationUsingKeyFrames { Duration = Sure(toplam), FillBehavior = FillBehavior.Stop };
                for (int s = 0; s < aralik.Length; s += 2)
                {
                    a.KeyFrames.Add(Kare(0, aralik[s])); int n = 0;
                    for (int t = aralik[s]; t + Adim <= aralik[s + 1]; t += Adim, n++)
                    {
                        if (b == 2) a.KeyFrames.Add(Kare(-3, t + Adim / 2));
                        a.KeyFrames.Add(Kare(b == 2 ? 0 : (n + b) % 2 == 0 ? 30 : -30, t + Adim));
                    }
                    a.KeyFrames.Add(Kare(0, aralik[s + 1]));
                }
                if (b == 2) k.Parca<TranslateTransform>("Hop").BeginAnimation(TranslateTransform.YProperty, a);
                else k.Parca<RotateTransform>("Bacak" + (b + 1)).BeginAnimation(RotateTransform.AngleProperty, a);
            }
        }

        static LinearDoubleKeyFrame Kare(double deger, int ms) { return new LinearDoubleKeyFrame(deger, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(ms))); }

        /// <summary>Kapıya yürür, taranır, perde açılınca korumalı alana geçer ve sevinir.</summary>
        void Gecir(Kisi k)
        {
            if (!Hareketli) { Koy(k, k.Yer); Oynat(k.El, UIElement.OpacityProperty, k.Yer.Gorunur ? 1 : 0, 0); return; }
            var hedef = k.Yer; double bas = k.Konum.X;
            int once = gecenler * 1100; // kapıda biri varsa onun geçmesini bekler
            int gelis = once + (int)Math.Max(0, Math.Min(900, Math.Abs(SiraBas - bas) * 6)), bekle = gelis + 520, bitis = bekle + (int)((hedef.X - SiraBas) * 7.5);
            k.Geciyor = true; gecenler++;
            Durus(k, 200); Oynat(k.El, UIElement.OpacityProperty, 1, 150, once);
            bool dolanir = gelis - once > 30; int varis = Math.Max(gelis - once, 1);
            // Sıranın önünde değilse öndekinin önünden dolanır, üstüne basmaz.
            Oynat(k.Konum, TranslateTransform.YProperty, Zemin + (dolanir ? 9 : 0), varis, once); Oynat(k.Egim, RotateTransform.AngleProperty, 0, 200);
            foreach (var p in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty }) Oynat(k.Olcek, p, 1, varis, once);
            Adimla(k, bitis, once, gelis, bekle, bitis);
            var a = new DoubleAnimationUsingKeyFrames { Duration = Sure(bitis) };
            a.KeyFrames.Add(Kare(bas, once)); a.KeyFrames.Add(Kare(SiraBas, gelis)); a.KeyFrames.Add(Kare(SiraBas, bekle)); a.KeyFrames.Add(Kare(hedef.X, bitis));
            a.Completed += delegate
            {
                if (!k.Geciyor || k.Yer.Hal != Hal.Gecti) return;
                k.Geciyor = false; gecenler--;
                Durus(k, 160);
                Kutla(hedef.X);
                if (!k.Yer.Ayni(hedef)) Yuru(k, hedef); // o geçerken yenisi geldiyse yer açar
                else { Oynat(k.Konum, TranslateTransform.YProperty, Zemin, 250); Sevin(k); }
                Oynat(k.El, UIElement.OpacityProperty, k.Yer.Gorunur ? 1 : 0, 250);
                KapiYaz();
            };
            k.Konum.BeginAnimation(TranslateTransform.XProperty, a);
            // Tarama çizgisi baştan ayağa iner.
            var c = Bul<UIElement>("Tarama");
            Bul<TranslateTransform>("TaramaYer").BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, 50, Sure(420)) { BeginTime = TimeSpan.FromMilliseconds(gelis + 40) });
            var o = new DoubleAnimationUsingKeyFrames { Duration = Sure(bekle) };
            o.KeyFrames.Add(Kare(0, gelis)); o.KeyFrames.Add(Kare(1, gelis + 40)); o.KeyFrames.Add(Kare(1, gelis + 420)); o.KeyFrames.Add(Kare(0, bekle));
            c.BeginAnimation(UIElement.OpacityProperty, o);
        }

        static void Sevin(Kisi k)
        {
            var a = new DoubleAnimationUsingKeyFrames { Duration = Sure(1050), FillBehavior = FillBehavior.Stop };
            Zipla(a, 0, 15); Zipla(a, 380, 11); Zipla(a, 720, 6);
            k.Parca<TranslateTransform>("Hop").BeginAnimation(TranslateTransform.YProperty, a);
        }

        internal static void Zipla(DoubleAnimationUsingKeyFrames a, int t, double boy)
        {
            a.KeyFrames.Add(Kare(0, t));
            a.KeyFrames.Add(new EasingDoubleKeyFrame(-boy, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(t + 160)), new QuadraticEase { EasingMode = EasingMode.EaseOut }));
            a.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(t + 320)), new QuadraticEase { EasingMode = EasingMode.EaseIn }));
        }

        void Kutla(double x)
        {
            Canvas.SetLeft(kutlama, x); Canvas.SetTop(kutlama, Zemin - 32);
            foreach (var p in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty })
                Bul<ScaleTransform>("KutlamaBoy").BeginAnimation(p, new DoubleAnimation(0.45, 1.25, Sure(750)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
            kutlama.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1, 0, Sure(850)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn } });
        }

        /// <summary>Sahneden çıkan (listeden silinen, bilgisayardan kaldırılan) solar.</summary>
        void Gonder(Kisi k)
        {
            if (k.Geciyor) { k.Geciyor = false; gecenler--; }
            if (!Hareketli) { katman.Children.Remove(k.El); return; }
            var a = new DoubleAnimation(0, Sure(260)); a.Completed += delegate { katman.Children.Remove(k.El); };
            k.El.BeginAnimation(UIElement.OpacityProperty, a);
        }

        /// <summary>Kapı: kapalıyken kırmızı, açıkken sarı ve tarıyor, biri geçerken yeşil ve perde açık.</summary>
        void KapiYaz()
        {
            bool gecis = gecenler > 0;
            Oynat(Bul<UIElement>("PerdeKapali"), UIElement.OpacityProperty, !acik ? 0.5 : 0, 300);
            Oynat(Bul<UIElement>("PerdeAcik"), UIElement.OpacityProperty, acik && !gecis ? 0.34 : 0, 300, gecis ? 300 : 0);
            Oynat(Bul<UIElement>("IsikKapali"), UIElement.OpacityProperty, !acik ? 1 : 0, 200);
            Oynat(Bul<UIElement>("IsikAcik"), UIElement.OpacityProperty, acik && !gecis ? 1 : 0, 200, gecis ? 300 : 0);
            Oynat(Bul<UIElement>("IsikGecis"), UIElement.OpacityProperty, gecis ? 1 : 0, 200, gecis ? 300 : 0);
            Oynat(Bul<UIElement>("Cubuk"), UIElement.OpacityProperty, acik && !gecis ? 0.9 : 0, 250);
            donuyor = false; Dondur();
        }

        /// <summary>Pencere öndeyken tarayıcı çubuk iner çıkar, korumalı alandakiler arada bir zıplar.</summary>
        void Dondur()
        {
            bool don = acik && Hareketli && w.IsActive && alan.IsVisible;
            if (don == donuyor && !don) return;
            var cubuk = Bul<TranslateTransform>("CubukYer");
            if (!don) cubuk.BeginAnimation(TranslateTransform.YProperty, null);
            else if (!donuyor)
            {
                var a = new DoubleAnimation(0, 58, Sure(1900)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut } };
                Timeline.SetDesiredFrameRate(a, 20); cubuk.BeginAnimation(TranslateTransform.YProperty, a);
            }
            donuyor = don; int sira = 0;
            foreach (var k in kisiler.Values.Where(x => x.Yer.Hal == Hal.Gecti && !x.Geciyor && x.Yer.Gorunur))
            {
                var hop = k.Parca<TranslateTransform>("Hop");
                if (!don) { hop.BeginAnimation(TranslateTransform.YProperty, null); continue; }
                var a = new DoubleAnimationUsingKeyFrames { Duration = Sure(5200), RepeatBehavior = RepeatBehavior.Forever, BeginTime = TimeSpan.FromMilliseconds(2600 + sira++ * 420) };
                Zipla(a, 0, 7); Timeline.SetDesiredFrameRate(a, 24);
                hop.BeginAnimation(TranslateTransform.YProperty, a, HandoffBehavior.Compose);
            }
        }

        static Duration Sure(int ms) { return new Duration(TimeSpan.FromMilliseconds(ms)); }

        internal static void Oynat(IAnimatable o, DependencyProperty p, double hedef, int ms, int bekle = 0, IEasingFunction egri = null)
        {
            var d = (DependencyObject)o;
            if (!Hareketli) { o.BeginAnimation(p, null); d.SetValue(p, hedef); return; }
            o.BeginAnimation(p, new DoubleAnimation(hedef, Sure(ms)) { BeginTime = TimeSpan.FromMilliseconds(bekle), EasingFunction = egri ?? new CubicEase { EasingMode = EasingMode.EaseOut } });
        }
    }
}
