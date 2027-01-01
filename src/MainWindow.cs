// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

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
    class AppRow : INotifyPropertyChanged
    {
        public readonly App App;
        public readonly string Exe;
        public string IconName;
        readonly Action<AppRow> changed;
        ImageSource icon;
        public AppRow(App u, Action<AppRow> changed, string exe = null) { App = u; this.changed = changed; Exe = exe; }

        public string Name { get { return App.Name; } }
        public string Letter { get { return Name.Substring(0, 1).ToUpper(); } }
        public string FilePath { get { return App.Paths.Count > 0 ? App.Paths[0] : ""; } }
        public string RemoveLabel { get { return Language.Text("removeName", Name); } }
        public Visibility RemoveVisibility { get { return Selected && (Missing || !App.Preset) ? Visibility.Visible : Visibility.Collapsed; } }
        public Visibility LetterVisibility { get { return icon == null ? Visibility.Visible : Visibility.Collapsed; } }
        public ImageSource Icon { get { return icon; } set { icon = value; Notify("Icon"); Notify("LetterVisibility"); } }
        public string Status { get { return Missing ? Language.Text("notDetected") : !Enabled ? Language.Text("off") : Connected ? Language.Text("connected") : restarting ? Language.Text("restarting") : Language.Text(Seen ? "working" : "ready"); } }
        public string StatusDetail { get { return Missing ? Language.Text("notDetectedDetail") : !Enabled ? "" : Language.Text(Connected ? "connectedDetail" : Seen ? "workingDetail" : "readyDetail"); } }
        public string StatusHint { get { return Enabled || Missing ? StatusDetail : null; } }
        public bool Selected { get; private set; }
        public bool IsNew { get; private set; }
        public bool Waiting { get { return Checked && !Connected && !Seen; } }
        public bool Working { get { return Enabled && !Connected && Seen; } }
        bool notFound;
        public bool NotFound { set { if (notFound == value) return; notFound = value; StatusChanged(); } }
        public bool Missing { get { return notFound && !Connected && !Seen; } }
        public bool Detected { get { return !Missing; } }
        public bool Through { get { return Checked && (Connected || Seen); } }
        public bool Checked { get { return Enabled && !Missing; } set { if (!Missing) Enabled = value; } }
        public bool Seen { get; private set; }
        public void MarkSeen() { if (Seen || !Enabled) return; Seen = true; StatusChanged(); }
        public bool Connected { get; private set; }
        public DateTime LastConnected { get; private set; }
        public DateTime? StuckSince;
        AppProcess stuck; bool restarting;
        public AppProcess Stuck { get { return stuck; } set { if (stuck == value) return; stuck = value; StatusChanged(); } }
        public bool Restarting { get { return restarting; } set { restarting = value; StatusChanged(); } }
        public Visibility StuckVisibility { get { return stuck != null ? Visibility.Visible : Visibility.Collapsed; } }
        public Visibility StatusVisibility { get { return stuck == null ? Visibility.Visible : Visibility.Collapsed; } }
        public string RestartLabel { get { return Name + ": " + Language.Text("restart"); } }
        public string RestartHint { get { return Language.Text("restartHint", Name); } }
        void ForgetStuck() { stuck = null; StuckSince = null; restarting = false; }
        public bool Enabled
        {
            get { return App.Enabled; }
            set { if (App.Enabled == value) return; App.Enabled = value; Connected = Seen = false; ForgetStuck(); Notify("Enabled"); StatusChanged(); changed(this); }
        }
        public void SetConnected(bool d) { if (d) LastConnected = DateTime.UtcNow; bool wasSeen = Seen; if (!d) Seen = false; if (Seen == wasSeen && Connected == d && stuck == null && !restarting) return; Connected = d; ForgetStuck(); StatusChanged(); }
        public void StatusChanged() { if (Selected && Log.IsOn) Log.WriteOnChange("SCREEN " + Name, (Missing ? "not detected" : !Enabled ? "off" : Connected ? "connected" : restarting ? "restarting" : Seen ? "active" : "ready") + (stuck != null ? " (stuck, restart button shown)" : "")); foreach (string a in new[] { "Checked", "Detected", "Through", "Connected", "Waiting", "Working", "Status", "StatusDetail", "StatusHint", "RemoveVisibility", "RemoveLabel", "StuckVisibility", "StatusVisibility", "RestartLabel", "RestartHint" }) Notify(a); }
        public void Select(bool selected, bool added)
        {
            Selected = selected; IsNew = added;
            if (!selected) { App.Enabled = false; Connected = Seen = false; ForgetStuck(); }
            Notify("RemoveVisibility");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void Notify(string name) { var o = PropertyChanged; if (o != null) o(this, new PropertyChangedEventArgs(name)); }
    }

    class MainWindow
    {
        public readonly Window W;
        readonly Settings settings;
        readonly Action<Settings> save;
        readonly Engine engine = new Engine();
        readonly ObservableCollection<AppRow> rows = new ObservableCollection<AppRow>(), foundRows = new ObservableCollection<AppRow>();
        List<AppRow> allFound = new List<AppRow>();
        List<AppRow> unselected = new List<AppRow>();
        readonly CheckBox mainSwitch;
        readonly TextBlock status, statusDetail, errorText, foundEmpty;
        readonly TextBox search;
        readonly Scene scene;
        readonly Donation donation;
        readonly DonationScreen donationScreen;
        readonly UserPreferenceChangedEventHandler themeChanged;
        readonly DispatcherTimer stuckTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        int stuckRound;
        bool checkingStuck;
        readonly HashSet<AppRow> attempted = new HashSet<AppRow>();
        DateTime lastDiscovery;
        bool searching, isOn;
        readonly Border errorBox;
        Forms.NotifyIcon tray;
        bool exiting, trayExplained, openedByHand, silent;
        readonly Startup startup;
        readonly DispatcherTimer versionTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
        internal Func<Version> LatestVersion = () => Updates.LatestVersion();
        static readonly Version CurrentVersion = Assembly.GetExecutingAssembly().GetName().Version;
        Version newVersion, announced;

        public MainWindow(Settings settings, Action<Settings> save, Donation donation = null, Startup startup = null)
        {
            this.startup = startup ?? new Startup();
            this.donation = donation ?? ReadDonation();
            this.settings = settings; this.save = save;
            Language.Select(settings.Language);
            RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
            W = LoadWindow();
            Theme.Apply(W, Theme.IsDark(settings.Theme));
            double scale = Theme.TextScale();
            if (scale > 1)
            {
                ((FrameworkElement)W.Content).LayoutTransform = new ScaleTransform(scale, scale);
                Find<FrameworkElement>("SettingsBox").LayoutTransform = new ScaleTransform(scale, scale);
                W.MinHeight = Math.Min(W.MinHeight * scale, SystemParameters.WorkArea.Height);
                W.MinWidth *= scale; W.Width *= scale; W.Height = Math.Min(W.Height * scale, SystemParameters.WorkArea.Height);
            }
            using (var s = Resource("Underpass.ico")) W.Icon = BitmapFrame.Create(s, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            mainSwitch = Find<CheckBox>("MainSwitch"); status = Find<TextBlock>("Status"); statusDetail = Find<TextBlock>("StatusDetail");
            errorBox = Find<Border>("ErrorBox"); errorText = Find<TextBlock>("ErrorText");
            search = Find<TextBox>("Search"); foundEmpty = Find<TextBlock>("FoundEmpty");
            scene = new Scene(W); donationScreen = new DonationScreen(W);
            var list = Find<ItemsControl>("AppList");
            list.ItemsSource = rows; Find<ItemsControl>("FoundList").ItemsSource = foundRows;

            foreach (var u in settings.Apps) rows.Add(NewRow(u, null, false));
            engine.SetApps(settings.Apps);
            engine.Used += u => W.Dispatcher.BeginInvoke(new Action(() => ShowUsed(u)));
            engine.Seen += u => W.Dispatcher.BeginInvoke(new Action(() => ShowSeen(u)));
            engine.StoppedUnexpectedly += h => W.Dispatcher.BeginInvoke(new Action(() => DriverStopped(h)));

            stuckTimer.Tick += delegate { CheckStuck(); };
            versionTimer.Tick += delegate { versionTimer.Interval = TimeSpan.FromHours(24); CheckVersion(); };
            Find<Button>("UpdateOpen").Click += delegate { OpenPage(Updates.Page); };
            Find<Button>("UpdateSkip").Click += delegate { settings.SkippedVersion = newVersion.ToString(); ShowVersion(null, CurrentVersion); mainSwitch.Focus(); Save(); };
            W.SizeChanged += delegate { UpdateTileColumns(); };
            list.Loaded += delegate { UpdateTileColumns(); };
            mainSwitch.Click += delegate { Toggle(mainSwitch.IsChecked == true, true); };
            list.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(RowClicked));
            Find<Button>("AddExe").Click += delegate { ChooseExe(); };
            search.TextChanged += delegate { Find<TextBlock>("SearchHint").Visibility = search.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed; ApplyFilter(); };
            search.PreviewKeyDown += (g, e) => { if (e.Key == System.Windows.Input.Key.Escape) { search.Clear(); e.Handled = true; } };
            var supportButton = Find<Button>("OpenSupport"); supportButton.Visibility = this.donation.Exists ? Visibility.Visible : Visibility.Collapsed;
            supportButton.Click += delegate { openedByHand = true; donationScreen.Show(false); };
            donationScreen.Chosen += OpenDonationPage;
            donationScreen.Closed += delegate { if (openedByHand) supportButton.Focus(); else mainSwitch.Focus(); };
            W.Closing += OnClosing;
            W.IsVisibleChanged += delegate { ReleaseMemory(); };
            W.StateChanged += delegate { ReleaseMemory(); };
            W.SourceInitialized += delegate { Theme.Apply(W, Theme.IsDark(settings.Theme)); };
            W.Activated += delegate { if (lastDiscovery != default(DateTime) && DateTime.UtcNow - lastDiscovery > TimeSpan.FromSeconds(30)) StartDiscovery(); };
            themeChanged = (g, e) => { if (e.Category == UserPreferenceCategory.General || e.Category == UserPreferenceCategory.Accessibility || e.Category == UserPreferenceCategory.Color) W.Dispatcher.BeginInvoke(new Action(() => Theme.Apply(W, Theme.IsDark(settings.Theme)))); };
            SystemEvents.UserPreferenceChanged += themeChanged;
            SetUpLanguages();
            SetUpSettings();
            ApplyLanguage();
        }

        static Window LoadWindow()
        {
            using (var o = new StreamReader(Resource("MainWindow.xaml")))
            {
                string x = o.ReadToEnd();
                if (!Scene.IsAnimated) x = System.Text.RegularExpressions.Regex.Replace(x, "Duration=\"0:0:[0-9.]+\"", "Duration=\"0:0:0\"");
                return (Window)XamlReader.Parse(x);
            }
        }

        AppRow NewRow(App u, string exe, bool added)
        {
            var s = new AppRow(u, RowChanged, exe);
            if (exe == null) s.Select(true, added);
            return s;
        }

        T Find<T>(string name) { return (T)W.FindName(name); }
        static Stream Resource(string name) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(name); }

        static Donation ReadDonation() { using (var o = new StreamReader(Resource("donation.json"))) return Donation.Parse(o.ReadToEnd()); }

        void SetUpLanguages()
        {
            var window = Find<Popup>("LanguagePopup"); var box = Find<UniformGrid>("LanguageList"); var open = Find<Button>("OpenLanguages");
            var closed = DateTime.MinValue;
            for (int i = 0; i < Language.Codes.Length; i++)
            {
                string code = Language.Codes[i];
                var d = new RadioButton { Style = (Style)W.FindResource("FlagButton"), Tag = code, ToolTip = Language.Names[i], Content = new Image { Source = (ImageSource)W.FindResource("Flag." + code), Width = 39, Height = 26 } };
                System.Windows.Automation.AutomationProperties.SetName(d, Language.Names[i]);
                d.Click += delegate { window.IsOpen = false; SelectLanguage(code); open.Focus(); };
                box.Children.Add(d);
            }
            window.Closed += delegate { closed = DateTime.UtcNow; };
            open.Click += delegate { if ((DateTime.UtcNow - closed).TotalMilliseconds > 250) window.IsOpen = true; };
            window.Opened += delegate { foreach (RadioButton d in box.Children) if (d.IsChecked == true) d.Focus(); };
            box.PreviewKeyDown += (g, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Escape) { window.IsOpen = false; open.Focus(); e.Handled = true; }
                var d = e.OriginalSource as RadioButton;
                if (e.Key == System.Windows.Input.Key.Enter && d != null) { d.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, d)); e.Handled = true; }
            };
        }

        void SetUpSettings()
        {
            var window = Find<Popup>("SettingsPopup"); var open = Find<Button>("OpenSettings");
            CheckBox session = Find<CheckBox>("SettingLogon"), permission = Find<CheckBox>("SettingPermission");
            var closed = DateTime.MinValue;
            Action refresh = () => { session.IsChecked = startup.Exists(true); permission.IsChecked = startup.Exists(false); };
            window.Closed += delegate { closed = DateTime.UtcNow; };
            open.Click += delegate { if ((DateTime.UtcNow - closed).TotalMilliseconds > 250) { refresh(); window.IsOpen = true; } };
            window.Opened += delegate { foreach (string name in new[] { "ThemeAuto", "ThemeLight", "ThemeDark" }) { var d = Find<RadioButton>(name); if (d.IsChecked == true) d.Focus(); } };
            Action close = () => { window.IsOpen = false; open.Focus(); };
            Find<FrameworkElement>("SettingsBox").PreviewKeyDown += (g, e) => { if (e.Key == System.Windows.Input.Key.Escape) { close(); e.Handled = true; } };
            RoutedEventHandler changed = (g, e) =>
            {
                var k = (CheckBox)g;
                try { startup.Set(k == session, k.IsChecked == true); ShowError(null); }
                catch (Exception h) { close(); ShowError(Language.Text("settingFailed", h.Message)); }
                refresh();
            };
            session.Click += changed; permission.Click += changed;
            var notice = Find<CheckBox>("SettingUpdates"); notice.IsChecked = !settings.NoUpdateCheck;
            notice.Click += delegate { settings.NoUpdateCheck = notice.IsChecked != true; ShowVersion(newVersion, CurrentVersion); Save(); CheckVersion(); };
            foreach (string name in new[] { "ThemeAuto", "ThemeLight", "ThemeDark" })
            {
                var d = Find<RadioButton>(name); string choice = d.Tag as string;
                d.IsChecked = choice == (settings.Theme == "light" || settings.Theme == "dark" ? settings.Theme : "");
                d.Click += delegate { settings.Theme = choice == "" ? null : choice; Theme.Apply(W, Theme.IsDark(settings.Theme)); Save(); };
            }
            var log = Find<CheckBox>("SettingLog"); log.IsChecked = settings.KeepLog;
            log.Click += delegate
            {
                bool keep = log.IsChecked == true;
                ShowError(null);
                if (keep && !OpenLog()) { log.IsChecked = false; close(); return; }
                if (!keep) Log.Close("turned off in Settings");
                settings.KeepLog = keep; Save();
            };
            Find<Button>("ShowLog").Click += delegate { close(); OpenWithExplorer("/select,\"" + Log.FilePath + "\""); };
            Find<Button>("Report").Click += delegate { close(); OpenPage("https://github.com/YatkoRaca/underpass/issues/new/choose"); };
            Find<Button>("ErrorButton").Click += delegate { OpenPage("windowsdefender://history"); };
            Find<TextBlock>("Version").Text = "Underpass " + CurrentVersion.ToString(3);
        }

        bool OpenLog()
        {
            try { Log.Open(); }
            catch (IOException e) { ShowError(Language.Text("logFailed", e.Message)); return false; }
            Find<Button>("ShowLog").Visibility = Visibility.Visible;
            return true;
        }

        internal void SelectLanguage(string code)
        {
            settings.Language = code; Language.Select(code);
            ShowError(null);
            ApplyLanguage();
            Save();
        }

        void ApplyLanguage()
        {
            foreach (string a in Language.Keys) W.Resources["Text." + a] = Language.Text(a);
            W.Language = XmlLanguage.GetLanguage(Language.Code);
            Find<FrameworkElement>("Root").FlowDirection = Language.RightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            Find<FrameworkElement>("SettingsBox").FlowDirection = Find<FrameworkElement>("Root").FlowDirection;
            Find<Image>("LanguageFlag").Source = (ImageSource)W.FindResource("Flag." + Language.Code);
            foreach (RadioButton d in Find<UniformGrid>("LanguageList").Children) d.IsChecked = Language.Code.Equals(d.Tag);
            string name = Language.Text("language") + ": " + Language.Names[Array.IndexOf(Language.Codes, Language.Code)];
            foreach (string t in new[] { "1", "5", "10", "20", "50", "100", "500" }) System.Windows.Automation.AutomationProperties.SetName(Find<Button>("Donate" + t), Language.Text("support") + ": $" + t);
            var open = Find<Button>("OpenLanguages"); open.ToolTip = name; System.Windows.Automation.AutomationProperties.SetName(open, name);
            foreach (var s in rows.Concat(allFound)) s.StatusChanged();
            if (tray != null) UpdateTray();
            if (newVersion != null) Find<TextBlock>("UpdateText").Text = Language.Text("newVersion", newVersion);
            ApplyFilter();
            UpdateStatus();
        }

        void UpdateTileColumns()
        {
            var list = Find<ItemsControl>("AppList");
            var p = list.Items.Count > 0 ? VisualTreeHelper.GetParent(list.ItemContainerGenerator.ContainerFromIndex(0) ?? list) as UniformGrid : null;
            if (p != null) p.Columns = Math.Max(2, (int)(list.ActualWidth / 210));
        }

        static void SlideIn(FrameworkElement e, double x, double y)
        {
            if (!Scene.IsAnimated) return;
            var t = new TranslateTransform(x, y); e.RenderTransform = t; e.Opacity = 0;
            Scene.Animate(t, TranslateTransform.XProperty, 0, 320); Scene.Animate(t, TranslateTransform.YProperty, 0, 320); Scene.Animate(e, UIElement.OpacityProperty, 1, 260);
        }

        internal void DailySupport(DateTime day)
        {
            string today = day.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            if (!donation.Exists || !W.IsVisible || settings.LastSupport == today || errorBox.Visibility == Visibility.Visible) return;
            settings.LastSupport = today;
            if (settings.ReadError == null) Save();
            if (errorBox.Visibility == Visibility.Visible) return;
            openedByHand = false; donationScreen.Show(true);
        }

        void CheckVersion()
        {
            if (settings.NoUpdateCheck) return;
            ThreadPool.QueueUserWorkItem(delegate
            {
                Version v = null;
                try { v = LatestVersion(); } catch (Exception) { }
                if (v != null) W.Dispatcher.BeginInvoke(new Action(() => ShowVersion(v, CurrentVersion)));
            });
        }

        internal void ShowVersion(Version v, Version own)
        {
            newVersion = v != null && v > own && !settings.NoUpdateCheck && v.ToString() != settings.SkippedVersion ? v : null;
            Find<Border>("UpdateBox").Visibility = newVersion == null ? Visibility.Collapsed : Visibility.Visible;
            if (newVersion == null) return;
            string m = Language.Text("newVersion", newVersion);
            Find<TextBlock>("UpdateText").Text = m;
            if (W.IsVisible || tray == null || announced == newVersion) return;
            announced = newVersion;
            tray.ShowBalloonTip(5000, "Underpass", m, Forms.ToolTipIcon.Info);
        }

        void OpenDonationPage(string amount) { OpenPage(donation.AddressFor(amount)); }

        void OpenPage(string address) { OpenWithExplorer("\"" + address + "\""); }

        void OpenWithExplorer(string argument)
        {
            try { using (System.Diagnostics.Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"), argument)) { } }
            catch (Exception e) { ShowError(Language.Text("pageFailed", e.Message)); }
        }

        public void Begin(bool silent)
        {
            this.silent = silent;
            string logFailed = null;
            if (settings.KeepLog && !OpenLog()) { logFailed = errorText.Text; Find<CheckBox>("SettingLog").IsChecked = false; }
            SetUpTray();
            if (silent) ReleaseMemory(); else { W.Show(); StartDiscovery(); }
            versionTimer.Start();
            try { startup.Refresh(); } catch (Exception) { }
            if (settings.EngineOn) StopEngine();
            if (settings.IsOn) Toggle(true, false);
            else try { Native.Check(AppDomain.CurrentDomain.BaseDirectory); } catch (EngineError e) { ShowError(e.Message, e.Antivirus); }
            if (settings.ReadError != null && errorBox.Visibility != Visibility.Visible) ShowError(settings.ReadError);
            if (logFailed != null && errorBox.Visibility != Visibility.Visible) ShowError(logFailed);
        }

        void Toggle(bool open, bool remember)
        {
            ShowError(null);
            try
            {
                if (open) { engine.Start(AppDomain.CurrentDomain.BaseDirectory); settings.EngineOn = true; if (settings.ReadError == null) Save(); } else StopEngine();
            }
            catch (EngineError e) { ShowError(e.Message, e.Antivirus); remember = false; }
            catch (Exception e) { ShowError(Language.Text("openFailed", e.Message)); remember = false; }
            UpdateStatus();
            attempted.Clear(); WatchStuck();
            if (remember) { settings.IsOn = open; Save(); }
            if (open && engine.IsRunning) { DailySupport(DateTime.Now); FindSimilarTools(); }
        }

        void DriverStopped(string h)
        {
            StopEngine();
            string removedName = new[] { "WinDivert.dll", "WinDivert64.sys" }.FirstOrDefault(name => !File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name)));
            if (removedName != null) ShowError(Language.Text("fileMissing", removedName), true); else ShowError(Language.Text("openAgain", h));
            UpdateStatus();
        }

        void FindSimilarTools()
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                string name = null;
                foreach (string b in new[] { "goodbyedpi", "winws", "winws2" })
                    foreach (var p in System.Diagnostics.Process.GetProcessesByName(b)) using (p) name = b == "goodbyedpi" ? "GoodbyeDPI" : "zapret";
                if (name != null) W.Dispatcher.BeginInvoke(new Action(() => { if (isOn && errorBox.Visibility != Visibility.Visible) ShowError(Language.Text("conflict", name)); }));
            });
        }

        void StopEngine()
        {
            engine.Stop();
            if (!settings.EngineOn) return;
            settings.EngineOn = false; settings.LastStop = DateTime.UtcNow;
            if (settings.ReadError == null) Save();
        }

        void WatchStuck() { stuckRound = 0; stuckTimer.Interval = TimeSpan.FromSeconds(0.5); if (engine.IsRunning) stuckTimer.Start(); else stuckTimer.Stop(); }

        void CheckStuck()
        {
            foreach (var s in rows) if (s.Stuck != null && !Restarter.IsAlive(s.Stuck)) s.Stuck = null;
            if (++stuckRound == 1) stuckTimer.Interval = TimeSpan.FromSeconds(2);
            if (stuckRound == 15) stuckTimer.Interval = TimeSpan.FromSeconds(5);
            if (stuckRound > 70) { if (!engine.IsRunning || !rows.Any(s => s.Stuck != null)) stuckTimer.Stop(); return; }
            if (checkingStuck) return;
            checkingStuck = true;
            bool waiting = rows.Any(s => s.Waiting);
            ThreadPool.QueueUserWorkItem(delegate
            {
                List<StuckApp> l = new List<StuckApp>(); var connected = new List<App>();
                try { l = engine.StuckApps(); if (waiting) connected = engine.ConnectedApps(); } catch (Exception) { }
                W.Dispatcher.BeginInvoke(new Action(() => { checkingStuck = false; foreach (var u in connected) ShowSeen(u); ShowStuck(l, DateTime.UtcNow); }));
            });
        }

        internal void ShowStuck(List<StuckApp> l, DateTime now)
        {
            if (!isOn) return;
            foreach (var t in l)
            {
                var s = FindRow(t.App);
                if (s != null) Log.WriteOnChange("stuck decision " + s.Name, "selected " + s.Enabled + ", connected " + s.Connected + ", restarting " + s.Restarting + ", button " + (s.Stuck != null) + ", main process " + (t.Root != null) + ", has other connections " + t.Alive +
                    (t.Root == null ? "" : ", opened before Underpass was last turned off " + (t.Root.Started <= settings.LastStop) + ", had connected in this session " + (s.LastConnected >= t.Root.Started) + ", may restart by itself " + t.Automatic(now) + ", already tried " + attempted.Contains(s)));
                if (s == null || !s.Enabled || s.Connected || s.Restarting || s.Stuck != null || t.Root == null) continue;
                if (s.StuckSince == null) s.StuckSince = now;
                if (now - s.StuckSince < TimeSpan.FromSeconds(6)) continue;
                if (s.LastConnected < t.Root.Started && !(t.Root.Started <= settings.LastStop) && t.Automatic(now) && attempted.Add(s)) RestartApp(s, t.Root, s.App.Preset && s.Name == "Discord", true);
                else s.Stuck = t.Root;
            }
        }

        void RestartApp(AppRow s, AppProcess root, bool force, bool automatic)
        {
            var u = s.App.Copy();
            s.Stuck = null; s.Restarting = true;
            ThreadPool.QueueUserWorkItem(delegate
            {
                bool succeeded = false;
                Log.Write("RESTARTING " + u.Name + (automatic ? " (automatically)" : " (button)"));
                try { succeeded = Restarter.Start(u, root, force); } catch (Exception e) { Log.Error("restart", e); }
                Log.Write("restart result " + u.Name + ": " + succeeded);
                W.Dispatcher.BeginInvoke(new Action(() =>
                {
                    s.StuckSince = null;
                    if (!succeeded && automatic && Restarter.IsAlive(root)) { s.Restarting = false; s.Stuck = root; return; }
                    if (!succeeded) { s.Restarting = false; ShowError(Language.Text("restartFailed", s.Name)); return; }
                    var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(20) };
                    t.Tick += delegate { t.Stop(); if (s.Restarting) s.Restarting = false; };
                    t.Start();
                    WatchStuck();
                }));
            });
        }

        void StartDiscovery()
        {
            if (searching) return;
            searching = true; ApplyFilter();
            Discovery.Start(l => W.Dispatcher.Invoke(new Action(() => ShowFound(l))),
                (name, g) => W.Dispatcher.BeginInvoke(new Action(() => { foreach (var s in rows.Concat(allFound)) if (s.IconName == name && s.Icon == null) s.Icon = g; }), DispatcherPriority.Background),
                () => (IEnumerable<string>)W.Dispatcher.Invoke(new Func<IEnumerable<string>>(() => rows.Concat(allFound).Where(s => s.Icon == null && s.IconName != null).Select(s => s.IconName).Distinct().ToList())));
        }

        internal void ShowFound(List<FoundApp> l)
        {
            searching = false; lastDiscovery = DateTime.UtcNow;
            var old = allFound;
            foreach (var u in Settings.Defaults().Apps.Where(u => !rows.Any(s => s.App.Preset && s.Name == u.Name)))
            {
                var b = l.FirstOrDefault(x => u.Covers(x.Exe)); string exe = b != null ? b.Exe : Discovery.LocationOf(u);
                if (string.IsNullOrEmpty(exe)) continue;
                u.Enabled = false;
                l = l.Where(x => !u.Covers(x.Exe)).Concat(new[] { new FoundApp { App = u, Exe = exe, Icon = b != null ? b.Icon : exe } }).OrderBy(x => x.App.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
            }
            allFound = l.Select(b => old.FirstOrDefault(s => s.FilePath == b.App.Paths[0]) ?? new AppRow(b.App, RowChanged, b.Exe) { IconName = b.Icon }).ToList();
            foreach (var s in rows)
            {
                var b = l.FirstOrDefault(x => s.App.Covers(x.Exe));
                string place = b != null ? b.Exe : Discovery.LocationOf(s.App);
                if (s.Icon == null) s.IconName = b != null ? b.Icon : string.IsNullOrEmpty(place) ? Discovery.IconSource(s.FilePath) : place;
                s.NotFound = place == null;
            }
            ApplyFilter();
            ShowStatus(isOn);
        }

        void ApplyFilter()
        {
            string a = search.Text.Trim();
            var remaining = allFound.Where(s => !s.Selected && !rows.Any(x => x.App.Covers(s.Exe))).ToList();
            var matching = remaining.Where(s => MatchesSearch(s.Name, a)).ToList();
            if (!remaining.SequenceEqual(unselected)) { unselected = remaining; UpdateScene(); }
            if (!matching.SequenceEqual(foundRows)) { foundRows.Clear(); foreach (var s in matching) foundRows.Add(s); }
            foundEmpty.Text = matching.Count > 0 ? "" : allFound.Count == 0 && searching ? Language.Text("searching")
                            : remaining.Count > 0 ? Language.Text("noMatch", a)
                            : allFound.Count > 0 ? Language.Text("allAdded") : Language.Text("noApps");
            foundEmpty.Visibility = matching.Count > 0 ? Visibility.Collapsed : Visibility.Visible;
        }

        void UpdateScene()
        {
            scene.Update(rows.Where(s => !s.Missing).Concat(unselected), isOn);
        }

        internal static bool MatchesSearch(string name, string wanted)
        {
            const CompareOptions o = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
            return CultureInfo.InvariantCulture.CompareInfo.IndexOf(name, wanted, o) >= 0 || CultureInfo.CurrentCulture.CompareInfo.IndexOf(name, wanted, o) >= 0;
        }

        void RowChanged(AppRow s)
        {
            if (!s.Selected)
            {
                s.Select(true, true);
                rows.Add(s);
                ApplyFilter();
                FocusRow(s);
            }
            ListChanged();
        }

        void FocusRow(AppRow s)
        {
            var last = System.Windows.Input.InputManager.Current.MostRecentInputDevice;
            if (last is System.Windows.Input.MouseDevice || last is System.Windows.Input.TouchDevice || last is System.Windows.Input.StylusDevice) return;
            W.Dispatcher.BeginInvoke(new Action(() =>
            {
                var k = Find<ItemsControl>("AppList").ItemContainerGenerator.ContainerFromItem(s) as FrameworkElement;
                var key = k == null ? null : FindSwitch(k);
                if (key != null) key.Focus();
            }), DispatcherPriority.Loaded);
        }

        static CheckBox FindSwitch(DependencyObject o)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++)
            {
                var c = VisualTreeHelper.GetChild(o, i);
                var b = c as CheckBox ?? FindSwitch(c);
                if (b != null) return b;
            }
            return null;
        }

        void UpdateStatus() { ShowStatus(engine.IsRunning); }

        internal void ShowStatus(bool isOn)
        {
            bool changed = this.isOn != isOn;
            this.isOn = isOn;
            int n = rows.Count(s => s.Checked);
            mainSwitch.IsChecked = isOn;
            status.Text = Language.Text(isOn ? "on" : "off");
            if (changed) SlideIn(Find<FrameworkElement>("StatusArea"), 0, 14);
            statusDetail.Text = !isOn ? Language.Text("offDetail")
                          : n == 0 ? Language.Text("onDetail0")
                          : n == 1 ? Language.Text("onDetail1") : Language.Text("onDetailN", n);
            if (!isOn) foreach (var s in rows) s.SetConnected(false);
            UpdateScene();
            UpdateTileColumns();
            if (tray != null) UpdateTray();
        }

        internal void ReportError(string m, bool antivirus) { ShowError(m, antivirus); }
        void ShowError(string m, bool antivirus = false)
        {
            if (m != null) Log.Write("ERROR SHOWN: " + m);
            Find<Button>("ErrorButton").Visibility = antivirus ? Visibility.Visible : Visibility.Collapsed;
            if (m != null) donationScreen.Close();
            errorBox.Visibility = m == null ? Visibility.Collapsed : Visibility.Visible;
            errorText.Text = m ?? "";
            if (m != null && tray != null && !W.IsVisible) tray.ShowBalloonTip(5000, "Underpass", m, Forms.ToolTipIcon.Warning);
        }

        AppRow FindRow(App u) { return rows.FirstOrDefault(x => x.Name == u.Name && x.App.Paths.SequenceEqual(u.Paths)); }

        internal void ShowUsed(App u)
        {
            var s = FindRow(u);
            if (s == null || !isOn || !s.Enabled) return;
            bool added = !s.Connected;
            s.SetConnected(true);
            if (added) ShowStatus(isOn);
        }

        internal void ShowSeen(App u)
        {
            var s = FindRow(u);
            if (s == null || !isOn) return;
            bool wasConnected = s.Through;
            s.MarkSeen();
            if (s.Through != wasConnected) ShowStatus(isOn);
        }

        void ListChanged()
        {
            settings.Apps = rows.Select(s => s.App).ToList();
            engine.SetApps(settings.Apps);
            UpdateStatus();
            WatchStuck();
            Save();
        }

        void Save()
        {
            try { save(settings); }
            catch (Exception e) { ShowError(Language.Text("saveFailed", e.Message)); }
        }

        void RowClicked(object g, RoutedEventArgs e)
        {
            var d = e.OriginalSource as Button;
            if (d == null || !(d.DataContext is AppRow)) return;
            var s = (AppRow)d.DataContext;
            if ("Restart".Equals(d.Tag) && s.Stuck != null) { ShowError(null); RestartApp(s, s.Stuck, false, false); }
            if (!"Remove".Equals(d.Tag)) return;
            int sequence = rows.IndexOf(s);
            rows.Remove(s);
            s.Select(false, false);
            ShowError(null);
            ApplyFilter();
            if (rows.Count > 0) FocusRow(rows[Math.Min(sequence, rows.Count - 1)]);
            ListChanged();
        }

        void ChooseExe()
        {
            var d = new Microsoft.Win32.OpenFileDialog
            {
                Title = Language.Text("chooseExeTitle"),
                Filter = Language.Text("exeFileType") + " (*.exe; *.lnk; *.url)|*.exe;*.lnk;*.url",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                DereferenceLinks = false, CheckFileExists = true,
            };
            if (d.ShowDialog(W) == true) AddExe(d.FileName);
        }

        internal void AddExe(string path)
        {
            if (path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".url", StringComparison.OrdinalIgnoreCase))
            {
                path = Discovery.ShortcutTarget(path) ?? "";
                var game = Discovery.LauncherGame(path);
                if (game != null) { game.App.Enabled = true; AddApp(game.App, game.Exe); return; }
                Uri file;
                if (path.StartsWith("file:", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(path, UriKind.Absolute, out file)) path = file.LocalPath;
                if (!System.Text.RegularExpressions.Regex.IsMatch(path, @"^[A-Za-z]:\\") || !File.Exists(path)) path = "";
            }
            if (path == "") { ShowError(Language.Text("badShortcut")); return; }
            string original = Native.RealPath(path);
            if (original == null) { ShowError(Language.Text("notExe")); return; }
            var added = App.FromExe(original);
            if (App.IsSystemExe(original)) { ShowError(Language.Text("exeNotAllowed")); return; }
            AddApp(added, original);
        }

        void AddApp(App added, string chosen)
        {
            ShowError(null);
            if (!added.Covers(chosen)) chosen = added.Paths[0];
            var var = rows.FirstOrDefault(s => s.App.Covers(chosen));
            if (var != null) { var.Enabled = true; ShowError(Language.Text("alreadyListed", var.Name)); return; }
            var foundPanel = allFound.FirstOrDefault(s => !s.Selected && (s.FilePath.Equals(added.Paths[0], StringComparison.OrdinalIgnoreCase) || (added.Covers(s.Exe) && s.App.Covers(chosen))));
            if (foundPanel != null) { foundPanel.Enabled = true; return; }
            var row = NewRow(added, null, true);
            rows.Add(row);
            string logo = Discovery.IconSource(chosen);
            if (logo != null) { row.IconName = logo; row.Icon = Discovery.GetIcon(logo, 64); }
            ApplyFilter();
            ListChanged();
            FocusRow(row);
        }

        void SetUpTray()
        {
            Native.AllowTaskbarMessage();
            var menu = new Forms.ContextMenuStrip();
            menu.Items.Add("", null, delegate { BringToFront(); });
            menu.Items.Add("", null, delegate { exiting = true; W.Close(); });
            tray = new Forms.NotifyIcon { Visible = true, Text = "Underpass", ContextMenuStrip = menu };
            using (var s = Resource("Underpass.ico")) tray.Icon = new System.Drawing.Icon(s, Forms.SystemInformation.SmallIconSize);
            tray.DoubleClick += delegate { BringToFront(); };
            tray.BalloonTipClicked += delegate { BringToFront(); };
            UpdateTray();
        }

        void UpdateTray()
        {
            tray.Text = "Underpass: " + Language.Text(isOn ? "on" : "off");
            tray.ContextMenuStrip.Items[0].Text = Language.Text("show"); tray.ContextMenuStrip.Items[1].Text = Language.Text("exit");
        }

        public void BringToFront()
        {
            W.Show();
            if (silent) { silent = false; StartDiscovery(); if (engine.IsRunning) DailySupport(DateTime.Now); }
            if (W.WindowState == WindowState.Minimized) W.WindowState = WindowState.Normal;
            W.Activate();
        }

        void ReleaseMemory()
        {
            if (W.IsVisible && W.WindowState != WindowState.Minimized) return;
            var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
            t.Tick += delegate
            {
                t.Stop();
                if (W.IsVisible && W.WindowState != WindowState.Minimized) return;
                GC.Collect();
                Native.ReleaseMemory();
            };
            t.Start();
        }

        void OnClosing(object g, CancelEventArgs e)
        {
            if (!exiting && engine.IsRunning && tray != null)
            {
                e.Cancel = true;
                W.Hide();
                if (!trayExplained)
                {
                    trayExplained = true;
                    tray.ShowBalloonTip(5000, Language.Text("stillRunning"), Language.Text("stillRunningDetail"), Forms.ToolTipIcon.Info);
                }
                return;
            }
            Release();
        }

        public void Release()
        {
            SystemEvents.UserPreferenceChanged -= themeChanged;
            stuckTimer.Stop(); versionTimer.Stop();
            StopEngine();
            if (tray != null) { tray.Visible = false; tray.Dispose(); tray = null; }
        }
    }
}
