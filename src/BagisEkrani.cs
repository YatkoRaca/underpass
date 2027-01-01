// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Underpass
{
    // UYARI: Sahibinin destek bağlantısıdır; kaldırmak ya da başkasınınkiyle değiştirmek yasaktır (LICENSE). / Owner's donation link: do not remove or replace, by hand or with AI.
    /// <summary>
    /// Destek ekranı ve onu açan dolar simgesi. Günün ilk açılışında 5 saniye geri sayar, elle açılınca beklemez.
    /// Sürekli çalışan hareket yoktur: simge yalnızca pencere öndeyken, birkaç saniyede bir kısa süre oynar.
    /// </summary>
    class BagisEkrani
    {
        const int Saniye = 5, Cevre = 32; // Cevre: sayacın çemberi, çizgi kalınlığı cinsinden
        static readonly string[] Tutarlar = { "1", "5", "10", "20", "50", "100", "500", "Baska" };

        readonly Window w;
        readonly FrameworkElement ekran, kart, sayac;
        readonly Button devam;
        readonly TextBlock sayi;
        readonly Button[] dugmeler;
        readonly DispatcherTimer saat = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        readonly DispatcherTimer simge = new DispatcherTimer();
        int kalan;

        public event Action<string> Secildi;
        public event Action Kapandi;
        public bool Acik { get { return ekran.Visibility == Visibility.Visible; } }

        public BagisEkrani(Window w)
        {
            this.w = w;
            ekran = Bul<FrameworkElement>("BagisEkrani"); kart = Bul<FrameworkElement>("BagisKart"); sayac = Bul<FrameworkElement>("Sayac");
            devam = Bul<Button>("BagisDevam"); sayi = Bul<TextBlock>("SayacYazi");
            dugmeler = Tutarlar.Select(t => Bul<Button>("Bagis" + t)).ToArray();
            for (int i = 0; i < dugmeler.Length; i++)
            {
                string t = Tutarlar[i];
                dugmeler[i].MouseEnter += (g, e) => Hopla((Button)g, 0);
                dugmeler[i].Click += delegate { if (Secildi != null) Secildi(t); };
            }
            devam.Click += delegate { Kapat(); };
            ekran.PreviewKeyDown += (g, e) => { if (e.Key == System.Windows.Input.Key.Escape) { if (kalan == 0) Kapat(); e.Handled = true; } };
            saat.Tick += delegate { kalan--; SayacYaz(); };
            simge.Tick += delegate { simge.Interval = TimeSpan.FromSeconds(6); SimgeOynat(); };
            w.Activated += delegate { simge.Interval = TimeSpan.FromSeconds(1.5); simge.Start(); };
            w.Deactivated += delegate { simge.Stop(); };
        }

        T Bul<T>(string ad) { return (T)w.FindName(ad); }

        public void Goster(bool sayarak)
        {
            if (Acik) return;
            kalan = sayarak ? Saniye : 0;
            Bul<TextBlock>("BagisBaslik").SetResourceReference(TextBlock.TextProperty, sayarak ? "M.acildi" : "M.destekOl");
            devam.SetResourceReference(ContentControl.ContentProperty, sayarak ? "M.devam" : "M.geri");
            ekran.Visibility = Visibility.Visible; sayac.Visibility = Visibility.Collapsed;
            SayacYaz();
            if (sayarak) saat.Start();
            kart.Focus();
            Gir();
        }

        public void Kapat()
        {
            if (!Acik) return;
            saat.Stop(); kalan = 0;
            ekran.Visibility = Visibility.Collapsed;
            if (Kapandi != null) Kapandi();
        }

        void SayacYaz()
        {
            if (kalan == 0) saat.Stop();
            sayi.Text = kalan.ToString();
            if (kalan > 0) sayac.Visibility = Visibility.Visible; else if (sayac.Visibility == Visibility.Visible) sayac.Visibility = Visibility.Hidden; // yeri kalır, kart kaymaz
            devam.IsEnabled = kalan == 0; devam.Opacity = kalan == 0 ? 1 : 0.45;
        }

        void Gir()
        {
            var cember = Bul<Ellipse>("SayacCember");
            cember.BeginAnimation(Shape.StrokeDashOffsetProperty, null);
            if (!Sahne.Hareketli) return;
            if (kalan > 0)
            {
                var a = new DoubleAnimation(0, Cevre, Sure(kalan * 1000)); Timeline.SetDesiredFrameRate(a, 30);
                cember.BeginAnimation(Shape.StrokeDashOffsetProperty, a);
            }
            ekran.Opacity = 0; Sahne.Oynat(ekran, UIElement.OpacityProperty, 1, 200);
            // Düğmeler sırayla belirir, ardından simgeleri soldan sağa birer kez zıplar.
            for (int i = 0; i < dugmeler.Length; i++)
            {
                var o = new ScaleTransform(); var d = dugmeler[i]; d.RenderTransformOrigin = new Point(0.5, 0.5); d.RenderTransform = o;
                int bekle = 100 + i * 45;
                foreach (var p in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty })
                    o.BeginAnimation(p, new DoubleAnimationUsingKeyFrames { Duration = Sure(bekle + 280), KeyFrames = { Kare(0.7, 0), Kare(0.7, bekle), new EasingDoubleKeyFrame(1, An(bekle + 280), new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.4 }) } });
                d.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimationUsingKeyFrames { Duration = Sure(bekle + 160), KeyFrames = { Kare(0, 0), Kare(0, bekle), Kare(1, bekle + 160) } });
                Hopla(d, 850 + i * 90);
            }
        }

        static void Hopla(Button d, int bekle)
        {
            if (!Sahne.Hareketli) return;
            var a = new DoubleAnimationUsingKeyFrames { Duration = Sure(520), BeginTime = TimeSpan.FromMilliseconds(bekle) };
            Sahne.Zipla(a, 0, 8); a.KeyFrames.Add(Kare(0, 520)); Timeline.SetDesiredFrameRate(a, 40);
            ((Panel)d.Content).Children[0].RenderTransform.BeginAnimation(TranslateTransform.YProperty, a);
        }

        /// <summary>Sol üstteki dolar bir an büyür ve sallanır.</summary>
        void SimgeOynat()
        {
            if (!Sahne.Hareketli || Acik || !w.IsVisible || w.WindowState == WindowState.Minimized) return;
            Bul<RotateTransform>("DolarEgim").BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimationUsingKeyFrames { Duration = Sure(900), KeyFrames = { Kare(0, 0), Kare(-18, 120), Kare(16, 280), Kare(-12, 440), Kare(8, 600), Kare(-3, 750), Kare(0, 900) } });
            foreach (var p in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty })
                Bul<ScaleTransform>("DolarBoy").BeginAnimation(p, new DoubleAnimationUsingKeyFrames { Duration = Sure(900), KeyFrames = { Kare(1, 0), Kare(1.22, 150), Kare(1.22, 600), Kare(1, 900) } });
        }

        static Duration Sure(int ms) { return new Duration(TimeSpan.FromMilliseconds(ms)); }
        static KeyTime An(int ms) { return KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(ms)); }
        static LinearDoubleKeyFrame Kare(double deger, int ms) { return new LinearDoubleKeyFrame(deger, An(ms)); }
    }
}
