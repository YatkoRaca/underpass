// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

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
    class DonationScreen
    {
        const int Seconds = 5, Circumference = 32;
        static readonly string[] Amounts = { "1", "5", "10", "20", "50", "100", "500", "Other" };

        readonly Window w;
        readonly FrameworkElement screen, card, counter;
        readonly Button continueButton;
        readonly TextBlock number;
        readonly Button[] buttons;
        readonly DispatcherTimer clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        readonly DispatcherTimer iconTimer = new DispatcherTimer();
        int remaining;

        public event Action<string> Chosen;
        public event Action Closed;
        public bool IsOpen { get { return screen.Visibility == Visibility.Visible; } }

        public DonationScreen(Window w)
        {
            this.w = w;
            screen = Find<FrameworkElement>("DonationScreen"); card = Find<FrameworkElement>("DonationCard"); counter = Find<FrameworkElement>("Counter");
            continueButton = Find<Button>("DonationContinue"); number = Find<TextBlock>("CounterText");
            buttons = Amounts.Select(t => Find<Button>("Donate" + t)).ToArray();
            for (int i = 0; i < buttons.Length; i++)
            {
                string t = Amounts[i];
                buttons[i].MouseEnter += (g, e) => Bounce((Button)g, 0);
                buttons[i].Click += delegate { if (Chosen != null) Chosen(t); };
            }
            continueButton.Click += delegate { Close(); };
            screen.PreviewKeyDown += (g, e) => { if (e.Key == System.Windows.Input.Key.Escape) { if (remaining == 0) Close(); e.Handled = true; } };
            clock.Tick += delegate { remaining--; UpdateCounter(); };
            iconTimer.Tick += delegate { iconTimer.Interval = TimeSpan.FromSeconds(6); AnimateIcon(); };
            w.Activated += delegate { iconTimer.Interval = TimeSpan.FromSeconds(1.5); iconTimer.Start(); };
            w.Deactivated += delegate { iconTimer.Stop(); };
        }

        T Find<T>(string name) { return (T)w.FindName(name); }

        public void Show(bool counting)
        {
            if (IsOpen) return;
            remaining = counting ? Seconds : 0;
            Find<TextBlock>("DonationTitle").SetResourceReference(TextBlock.TextProperty, counting ? "Text.pageOpened" : "Text.support");
            continueButton.SetResourceReference(ContentControl.ContentProperty, counting ? "Text.continue" : "Text.back");
            screen.Visibility = Visibility.Visible; counter.Visibility = Visibility.Collapsed;
            UpdateCounter();
            if (counting) clock.Start();
            card.Focus();
            AnimateIn();
        }

        public void Close()
        {
            if (!IsOpen) return;
            clock.Stop(); remaining = 0;
            screen.Visibility = Visibility.Collapsed;
            if (Closed != null) Closed();
        }

        void UpdateCounter()
        {
            if (remaining == 0) clock.Stop();
            number.Text = remaining.ToString();
            if (remaining > 0) counter.Visibility = Visibility.Visible; else if (counter.Visibility == Visibility.Visible) counter.Visibility = Visibility.Hidden;
            continueButton.IsEnabled = remaining == 0; continueButton.Opacity = remaining == 0 ? 1 : 0.45;
        }

        void AnimateIn()
        {
            var circle = Find<Ellipse>("CounterRing");
            circle.BeginAnimation(Shape.StrokeDashOffsetProperty, null);
            if (!Scene.IsAnimated) return;
            if (remaining > 0)
            {
                var a = new DoubleAnimation(0, Circumference, Milliseconds(remaining * 1000)); Timeline.SetDesiredFrameRate(a, 30);
                circle.BeginAnimation(Shape.StrokeDashOffsetProperty, a);
            }
            screen.Opacity = 0; Scene.Animate(screen, UIElement.OpacityProperty, 1, 200);
            for (int i = 0; i < buttons.Length; i++)
            {
                var o = new ScaleTransform(); var d = buttons[i]; d.RenderTransformOrigin = new Point(0.5, 0.5); d.RenderTransform = o;
                int delay = 100 + i * 45;
                foreach (var p in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty })
                    o.BeginAnimation(p, new DoubleAnimationUsingKeyFrames { Duration = Milliseconds(delay + 280), KeyFrames = { Frame(0.7, 0), Frame(0.7, delay), new EasingDoubleKeyFrame(1, At(delay + 280), new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.4 }) } });
                d.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimationUsingKeyFrames { Duration = Milliseconds(delay + 160), KeyFrames = { Frame(0, 0), Frame(0, delay), Frame(1, delay + 160) } });
                Bounce(d, 850 + i * 90);
            }
        }

        static void Bounce(Button d, int delay)
        {
            if (!Scene.IsAnimated) return;
            var a = new DoubleAnimationUsingKeyFrames { Duration = Milliseconds(520), BeginTime = TimeSpan.FromMilliseconds(delay) };
            Scene.Jump(a, 0, 8); a.KeyFrames.Add(Frame(0, 520)); Timeline.SetDesiredFrameRate(a, 40);
            ((Panel)d.Content).Children[0].RenderTransform.BeginAnimation(TranslateTransform.YProperty, a);
        }

        void AnimateIcon()
        {
            if (!Scene.IsAnimated || IsOpen || !w.IsVisible || w.WindowState == WindowState.Minimized) return;
            Find<RotateTransform>("DollarTilt").BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimationUsingKeyFrames { Duration = Milliseconds(900), KeyFrames = { Frame(0, 0), Frame(-18, 120), Frame(16, 280), Frame(-12, 440), Frame(8, 600), Frame(-3, 750), Frame(0, 900) } });
            foreach (var p in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty })
                Find<ScaleTransform>("DollarScale").BeginAnimation(p, new DoubleAnimationUsingKeyFrames { Duration = Milliseconds(900), KeyFrames = { Frame(1, 0), Frame(1.22, 150), Frame(1.22, 600), Frame(1, 900) } });
        }

        static Duration Milliseconds(int ms) { return new Duration(TimeSpan.FromMilliseconds(ms)); }
        static KeyTime At(int ms) { return KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(ms)); }
        static LinearDoubleKeyFrame Frame(double value, int ms) { return new LinearDoubleKeyFrame(value, At(ms)); }
    }
}
