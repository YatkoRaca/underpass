// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Underpass
{
    class Scene
    {
        const double Gap = 42, QueueStart = 236, RightStart = 344, Ground = 160, Width = 38, Height = 50, Leg = 12, SmallScale = 15 / Width, MediumScale = 34 / Width;
        const int FrontCount = 2, CrowdRows = 5;

        enum Spot { Crowd, Front, Queue, Passed }

        class Place
        {
            public Spot Spot; public double X, Y = Ground, Scale = 1, Tilt; public bool Visible = true;
            public bool Same(Place o) { return X == o.X && Y == o.Y && Scale == o.Scale && Tilt == o.Tilt; }
        }

        class Person
        {
            public ContentPresenter Element; public Place Place; public bool Passing;
            public readonly TranslateTransform Offset = new TranslateTransform(); public readonly ScaleTransform Scale = new ScaleTransform(); public readonly RotateTransform Tilt = new RotateTransform();
            public T Part<T>(string name) where T : class { Element.ApplyTemplate(); return Element.ContentTemplate.FindName(name, Element) as T; }
        }

        static readonly string[] Popular = { "Roblox", "Discord", "Brave", "Google Chrome", "Opera", "Steam", "Spotify", "Epic Games", "Telegram", "WhatsApp", "Instagram", "TikTok", "Firefox", "Mozilla", "Microsoft Edge", "Edge" };

        readonly Window w;
        readonly FrameworkElement area;
        readonly Canvas layer, celebration;
        readonly TextBlock leftMore, queueMore, rightMore;
        readonly DataTemplate template;
        readonly Dictionary<AppRow, Person> people = new Dictionary<AppRow, Person>();
        readonly List<AppRow> arriving = new List<AppRow>();
        bool isOn, frozen;
        int passing, queueWait;
        double width;
        IEnumerable<AppRow> latest = new AppRow[0];

        public Scene(Window w)
        {
            this.w = w;
            area = Find<FrameworkElement>("SceneArea"); layer = Find<Canvas>("People"); celebration = Find<Canvas>("Celebration");
            leftMore = Find<TextBlock>("LeftMore"); queueMore = Find<TextBlock>("QueueMore"); rightMore = Find<TextBlock>("RightMore");
            template = (DataTemplate)w.FindResource("Person");
            area.SizeChanged += delegate { if (Math.Abs(width - SceneWidth()) > 0.5) Update(latest, isOn); };
            w.Activated += delegate { Freeze(); };
            w.Deactivated += delegate { Freeze(); };
            area.IsVisibleChanged += delegate { Freeze(); };
        }

        T Find<T>(string name) { return (T)w.FindName(name); }

        public static bool IsAnimated { get { return SystemParameters.ClientAreaAnimation; } }

        double SceneWidth() { return Math.Max(440, Math.Min(580, area.ActualWidth > 0 ? area.ActualWidth : 540)); }

        internal static int Priority(AppRow s)
        {
            int i = Array.FindIndex(Popular, a => s.Name.StartsWith(a, StringComparison.OrdinalIgnoreCase));
            if (i < 0) i = Popular.Length;
            return s.Selected ? i : i + 100;
        }

        public void Update(IEnumerable<AppRow> rows, bool nowOn)
        {
            latest = rows.ToList(); width = SceneWidth();
            bool changed = isOn != nowOn; isOn = nowOn;
            var places = Arrange(latest);
            foreach (var old in people.Keys.Where(s => !places.ContainsKey(s)).ToList()) { SendAway(people[old]); people.Remove(old); }
            queueWait = places.Any(y => y.Value.Spot == Spot.Passed && people.ContainsKey(y.Key) && people[y.Key].Place.Spot != Spot.Passed) ? 950 : 0;
            foreach (var y in places) MoveTo(y.Key, y.Value);
            int passed = places.Values.Count(y => y.Spot == Spot.Passed);
            for (int i = 0; i < 6; i++) Animate(Find<UIElement>("Window" + i), UIElement.OpacityProperty, !isOn ? 0.1 : i < passed * 2 ? 1 : i == 5 ? 0.45 : 0.16, 500, passed > 0 && isOn ? 1500 + i * 90 : 0);
            Animate(Find<UIElement>("Dome"), UIElement.OpacityProperty, !isOn ? 0.12 : passed > 0 ? 1 : 0.55, 700);
            if (changed) Animate(Find<UIElement>("Dawn"), UIElement.OpacityProperty, isOn ? 1 : 0, isOn ? 1400 : 500);
            UpdateGate();
        }

        Dictionary<AppRow, Place> Arrange(IEnumerable<AppRow> rows)
        {
            var d = new Dictionary<AppRow, Place>();
            double left = (480 - width) / 2, right = 480 - left;
            var enabled = rows.Where(s => s.Enabled).ToList();
            var unused = rows.Where(s => !s.Enabled).OrderBy(Priority).ThenBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase).ToList();

            int maximum = width >= 530 ? 3 : 2, i = 0;
            var queued = enabled.Where(s => !s.Through).ToList();
            foreach (var s in queued) { d[s] = new Place { Spot = Spot.Queue, X = QueueStart - Math.Min(i, maximum - 1) * Gap, Visible = i < maximum }; i++; }
            ShowMore(queueMore, queued.Count - maximum, QueueStart - (maximum - 1) * Gap);

            int rightExtra = Math.Max(2, (int)((right - Width / 2 - 6 - RightStart) / Gap) + 1); i = 0;
            var passedRows = enabled.Where(s => s.Through).ToList();
            arriving.RemoveAll(s => !passedRows.Contains(s));
            foreach (var s in passedRows.Except(arriving).ToList()) arriving.Insert(0, s);
            passedRows = arriving;
            foreach (var s in passedRows) { d[s] = new Place { Spot = Spot.Passed, X = RightStart + Math.Min(i, rightExtra - 1) * Gap, Visible = i < rightExtra }; i++; }
            ShowMore(rightMore, passedRows.Count - rightExtra, RightStart + (rightExtra - 1) * Gap);

            double crowd = left + 46; i = 0;
            foreach (var s in unused.Take(FrontCount)) d[s] = new Place { Spot = Spot.Front, X = crowd + 60 + i++ * 37, Y = Ground - 8, Scale = MediumScale };
            i = 0; int row = 0, rowSize = CrowdRows;
            var small = unused.Skip(FrontCount).ToList(); int fits = CrowdRows * (CrowdRows + 1) / 2;
            foreach (var s in small.Take(fits))
            {
                int n = Math.Min(rowSize, small.Count - (fits - rowSize * (rowSize + 1) / 2));
                d[s] = new Place { Spot = Spot.Crowd, X = crowd + (i - (n - 1) / 2.0) * 16.5, Y = Ground - 2 - row * 14.5 + Leg * SmallScale, Scale = SmallScale, Tilt = (i * 7 + row * 11) % 5 * 5 - 10 };
                if (++i == rowSize) { i = 0; row++; rowSize--; }
            }
            ShowMore(leftMore, small.Count - fits, crowd);
            return d;
        }

        static void ShowMore(TextBlock t, int n, double x)
        {
            t.Text = n > 0 ? "+" + n : "";
            Canvas.SetLeft(t, x - t.Width / 2);
        }

        void MoveTo(AppRow s, Place added)
        {
            Person k;
            if (!people.TryGetValue(s, out k))
            {
                k = new Person { Place = added };
                k.Element = new ContentPresenter { Content = s, ContentTemplate = template, Width = Width, Height = Height, Opacity = 0, RenderTransformOrigin = new Point(0.5, 1), RenderTransform = new TransformGroup { Children = { k.Scale, k.Tilt, k.Offset } } };
                Canvas.SetLeft(k.Element, -Width / 2); Canvas.SetTop(k.Element, -Height);
                layer.Children.Add(k.Element); people.Add(s, k);
                Put(k, added);
                Animate(k.Element, UIElement.OpacityProperty, added.Visible ? 1 : 0, 300);
                return;
            }
            var old = k.Place; k.Place = added;
            if (old.Spot != Spot.Passed && added.Spot == Spot.Passed) { PassThrough(k); return; }
            if (old.Spot == Spot.Passed && added.Spot != Spot.Passed)
            {
                if (k.Passing) { k.Passing = false; passing--; }
                Put(k, added);
                if (IsAnimated && added.Visible) k.Element.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, Milliseconds(300)));
                else Animate(k.Element, UIElement.OpacityProperty, added.Visible ? 1 : 0, 0);
                return;
            }
            if (!k.Passing && !old.Same(added)) Walk(k, old);
            if (old.Visible != added.Visible) Animate(k.Element, UIElement.OpacityProperty, added.Visible ? 1 : 0, 250);
        }

        void Put(Person k, Place y)
        {
            SetStill(k.Offset, TranslateTransform.XProperty, y.X); SetStill(k.Offset, TranslateTransform.YProperty, y.Y);
            SetStill(k.Scale, ScaleTransform.ScaleXProperty, y.Scale); SetStill(k.Scale, ScaleTransform.ScaleYProperty, y.Scale);
            SetStill(k.Tilt, RotateTransform.AngleProperty, y.Tilt);
            foreach (string b in new[] { "Leg1", "Leg2" }) SetStill(k.Part<RotateTransform>(b), RotateTransform.AngleProperty, 0);
            SetStill(k.Part<TranslateTransform>("Hop"), TranslateTransform.YProperty, 0);
            Pose(k, 0);
        }

        static void SetStill(Animatable o, DependencyProperty p, double value) { if (o == null) return; o.BeginAnimation(p, null); o.SetValue(p, value); }

        void Pose(Person k, int ms)
        {
            bool happy = k.Place.Spot == Spot.Passed && !k.Passing;
            Animate(k.Part<RotateTransform>("Arm1"), RotateTransform.AngleProperty, happy ? 85 : 0, ms);
            Animate(k.Part<RotateTransform>("Arm2"), RotateTransform.AngleProperty, happy ? -85 : 0, ms);
            Animate(k.Part<UIElement>("Limb"), UIElement.OpacityProperty, k.Place.Spot == Spot.Crowd ? 0 : 1, ms);
            Animate(k.Part<UIElement>("Shadow"), UIElement.OpacityProperty, k.Place.Spot == Spot.Crowd ? 0 : 1, ms);
            Panel.SetZIndex(k.Element, k.Passing ? 3 : k.Place.Spot == Spot.Crowd ? 0 : k.Place.Spot == Spot.Front ? 1 : 2);
        }

        void Walk(Person k, Place old)
        {
            var y = k.Place;
            bool inCrowd = old.Spot == Spot.Crowd && y.Spot == Spot.Crowd;
            int ms = inCrowd ? 300 : (int)Math.Max(350, Math.Min(1500, Math.Abs(y.X - k.Offset.X) * 7.5));
            int delay = old.Spot == Spot.Queue && y.Spot == Spot.Queue ? queueWait : 0;
            var linear = new SineEase { EasingMode = EasingMode.EaseInOut };
            Animate(k.Offset, TranslateTransform.XProperty, y.X, ms, delay, linear); Animate(k.Offset, TranslateTransform.YProperty, y.Y, ms, delay, linear);
            Animate(k.Scale, ScaleTransform.ScaleXProperty, y.Scale, ms, 0, linear); Animate(k.Scale, ScaleTransform.ScaleYProperty, y.Scale, ms, 0, linear);
            Animate(k.Tilt, RotateTransform.AngleProperty, y.Tilt, ms / 2);
            if (!inCrowd) Step(k, delay + ms, delay, delay + ms);
            Pose(k, 250);
        }

        static void Step(Person k, int total, params int[] times)
        {
            if (!IsAnimated) return;
            const int StepTime = 130;
            for (int b = 0; b < 3; b++)
            {
                var a = new DoubleAnimationUsingKeyFrames { Duration = Milliseconds(total), FillBehavior = FillBehavior.Stop };
                for (int s = 0; s < times.Length; s += 2)
                {
                    a.KeyFrames.Add(Frame(0, times[s])); int n = 0;
                    for (int t = times[s]; t + StepTime <= times[s + 1]; t += StepTime, n++)
                    {
                        if (b == 2) a.KeyFrames.Add(Frame(-3, t + StepTime / 2));
                        a.KeyFrames.Add(Frame(b == 2 ? 0 : (n + b) % 2 == 0 ? 30 : -30, t + StepTime));
                    }
                    a.KeyFrames.Add(Frame(0, times[s + 1]));
                }
                if (b == 2) k.Part<TranslateTransform>("Hop").BeginAnimation(TranslateTransform.YProperty, a);
                else k.Part<RotateTransform>("Leg" + (b + 1)).BeginAnimation(RotateTransform.AngleProperty, a);
            }
        }

        static LinearDoubleKeyFrame Frame(double value, int ms) { return new LinearDoubleKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(ms))); }

        void PassThrough(Person k)
        {
            if (!IsAnimated) { Put(k, k.Place); Animate(k.Element, UIElement.OpacityProperty, k.Place.Visible ? 1 : 0, 0); return; }
            var target = k.Place; double startX = k.Offset.X;
            int before = passing * 1100;
            int arrival = before + (int)Math.Max(0, Math.Min(900, Math.Abs(QueueStart - startX) * 6)), delay = arrival + 520, end = delay + (int)((target.X - QueueStart) * 7.5);
            k.Passing = true; passing++;
            Pose(k, 200); Animate(k.Element, UIElement.OpacityProperty, 1, 150, before);
            bool detours = arrival - before > 30; int landing = Math.Max(arrival - before, 1);
            Animate(k.Offset, TranslateTransform.YProperty, Ground + (detours ? 9 : 0), landing, before); Animate(k.Tilt, RotateTransform.AngleProperty, 0, 200);
            foreach (var p in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty }) Animate(k.Scale, p, 1, landing, before);
            Step(k, end, before, arrival, delay, end);
            var a = new DoubleAnimationUsingKeyFrames { Duration = Milliseconds(end) };
            a.KeyFrames.Add(Frame(startX, before)); a.KeyFrames.Add(Frame(QueueStart, arrival)); a.KeyFrames.Add(Frame(QueueStart, delay)); a.KeyFrames.Add(Frame(target.X, end));
            a.Completed += delegate
            {
                if (!k.Passing || k.Place.Spot != Spot.Passed) return;
                k.Passing = false; passing--;
                Pose(k, 160);
                Celebrate(target.X);
                if (!k.Place.Same(target)) Walk(k, target);
                else { Animate(k.Offset, TranslateTransform.YProperty, Ground, 250); Cheer(k); }
                Animate(k.Element, UIElement.OpacityProperty, k.Place.Visible ? 1 : 0, 250);
                UpdateGate();
            };
            k.Offset.BeginAnimation(TranslateTransform.XProperty, a);
            var c = Find<UIElement>("Scan");
            Find<TranslateTransform>("ScanOffset").BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, 50, Milliseconds(420)) { BeginTime = TimeSpan.FromMilliseconds(arrival + 40) });
            var o = new DoubleAnimationUsingKeyFrames { Duration = Milliseconds(delay) };
            o.KeyFrames.Add(Frame(0, arrival)); o.KeyFrames.Add(Frame(1, arrival + 40)); o.KeyFrames.Add(Frame(1, arrival + 420)); o.KeyFrames.Add(Frame(0, delay));
            c.BeginAnimation(UIElement.OpacityProperty, o);
        }

        static void Cheer(Person k)
        {
            var a = new DoubleAnimationUsingKeyFrames { Duration = Milliseconds(1050), FillBehavior = FillBehavior.Stop };
            Jump(a, 0, 15); Jump(a, 380, 11); Jump(a, 720, 6);
            k.Part<TranslateTransform>("Hop").BeginAnimation(TranslateTransform.YProperty, a);
        }

        internal static void Jump(DoubleAnimationUsingKeyFrames a, int t, double height)
        {
            a.KeyFrames.Add(Frame(0, t));
            a.KeyFrames.Add(new EasingDoubleKeyFrame(-height, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(t + 160)), new QuadraticEase { EasingMode = EasingMode.EaseOut }));
            a.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(t + 320)), new QuadraticEase { EasingMode = EasingMode.EaseIn }));
        }

        void Celebrate(double x)
        {
            Canvas.SetLeft(celebration, x); Canvas.SetTop(celebration, Ground - 32);
            foreach (var p in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty })
                Find<ScaleTransform>("CelebrationScale").BeginAnimation(p, new DoubleAnimation(0.45, 1.25, Milliseconds(750)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
            celebration.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1, 0, Milliseconds(850)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn } });
        }

        void SendAway(Person k)
        {
            if (k.Passing) { k.Passing = false; passing--; }
            if (!IsAnimated) { layer.Children.Remove(k.Element); return; }
            var a = new DoubleAnimation(0, Milliseconds(260)); a.Completed += delegate { layer.Children.Remove(k.Element); };
            k.Element.BeginAnimation(UIElement.OpacityProperty, a);
        }

        void UpdateGate()
        {
            bool crossing = passing > 0;
            Animate(Find<UIElement>("ShutterClosed"), UIElement.OpacityProperty, !isOn ? 0.5 : 0, 300);
            Animate(Find<UIElement>("ShutterOpen"), UIElement.OpacityProperty, isOn && !crossing ? 0.34 : 0, 300, crossing ? 300 : 0);
            Animate(Find<UIElement>("LightOff"), UIElement.OpacityProperty, !isOn ? 1 : 0, 200);
            Animate(Find<UIElement>("LightOn"), UIElement.OpacityProperty, isOn && !crossing ? 1 : 0, 200, crossing ? 300 : 0);
            Animate(Find<UIElement>("LightPassing"), UIElement.OpacityProperty, crossing ? 1 : 0, 200, crossing ? 300 : 0);
            Animate(Find<UIElement>("Bar"), UIElement.OpacityProperty, isOn && !crossing ? 0.9 : 0, 250);
            frozen = false; Freeze();
        }

        void Freeze()
        {
            bool animate = isOn && IsAnimated && w.IsActive && area.IsVisible;
            if (animate == frozen && !animate) return;
            var bar = Find<TranslateTransform>("BarOffset");
            if (!animate) bar.BeginAnimation(TranslateTransform.YProperty, null);
            else if (!frozen)
            {
                var a = new DoubleAnimation(0, 58, Milliseconds(1900)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut } };
                Timeline.SetDesiredFrameRate(a, 20); bar.BeginAnimation(TranslateTransform.YProperty, a);
            }
            frozen = animate; int queued = 0;
            foreach (var k in people.Values.Where(x => x.Place.Spot == Spot.Passed && !x.Passing && x.Place.Visible))
            {
                var hopOffset = k.Part<TranslateTransform>("Hop");
                if (!animate) { hopOffset.BeginAnimation(TranslateTransform.YProperty, null); continue; }
                var a = new DoubleAnimationUsingKeyFrames { Duration = Milliseconds(5200), RepeatBehavior = RepeatBehavior.Forever, BeginTime = TimeSpan.FromMilliseconds(2600 + queued++ * 420) };
                Jump(a, 0, 7); Timeline.SetDesiredFrameRate(a, 24);
                hopOffset.BeginAnimation(TranslateTransform.YProperty, a, HandoffBehavior.Compose);
            }
        }

        static Duration Milliseconds(int ms) { return new Duration(TimeSpan.FromMilliseconds(ms)); }

        internal static void Animate(IAnimatable o, DependencyProperty p, double target, int ms, int delay = 0, IEasingFunction easing = null)
        {
            var d = (DependencyObject)o;
            if (!IsAnimated) { o.BeginAnimation(p, null); d.SetValue(p, target); return; }
            o.BeginAnimation(p, new DoubleAnimation(target, Milliseconds(ms)) { BeginTime = TimeSpan.FromMilliseconds(delay), EasingFunction = easing ?? new CubicEase { EasingMode = EasingMode.EaseOut } });
        }
    }
}
