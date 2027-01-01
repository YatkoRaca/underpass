// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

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
    static class ScreenTest
    {
        static int failures;
        static void Equal(object b, object g, string name) { bool ok = Equals(b, g); if (!ok) failures++; Console.WriteLine((ok ? "passed " : "FAILED ") + name + (ok ? "" : " expected=" + b + " actual=" + g)); }
        static void Capture(Window w, string file)
        {
            w.UpdateLayout(); w.Dispatcher.Invoke(new Action(() => { }), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            var k = (FrameworkElement)w.Content; const double o = 1.5;
            var drawing = new DrawingVisual(); double e = k.ActualWidth, b = k.ActualHeight;
            using (var c = drawing.RenderOpen()) { c.DrawRectangle(w.Background, null, new Rect(0, 0, e, b)); c.DrawRectangle(new VisualBrush(k) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top }, null, new Rect(k.Margin.Left, k.Margin.Top, k.ActualWidth, k.ActualHeight)); }
            var r = new RenderTargetBitmap((int)(e * o), (int)(b * o), 96 * o, 96 * o, PixelFormats.Pbgra32); r.Render(drawing);
            var p = new PngBitmapEncoder(); p.Frames.Add(BitmapFrame.Create(r)); using (var f = File.Create(file)) p.Save(f);
        }
        static T First<T>(DependencyObject o, Func<T, bool> s) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++) { var c = VisualTreeHelper.GetChild(o, i); if (c is T && s((T)c)) return (T)c; var x = First(c, s); if (x != null) return x; }
            return null;
        }

        static Settings English() { var a = Settings.Defaults(); a.Language = "en"; return a; }

        static void CheckFits(DependencyObject o, string spot)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++)
            {
                var c = VisualTreeHelper.GetChild(o, i); var t = c as TextBlock; var g = c as UIElement;
                if (g != null && g.Visibility != Visibility.Visible) continue;
                if (t != null && t.Text != "" && t.TextTrimming == TextTrimming.None)
                {
                    var y = new FormattedText(t.Text, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(t.FontFamily, t.FontStyle, t.FontWeight, t.FontStretch), t.FontSize, Brushes.Black, VisualTreeHelper.GetDpi(t).PixelsPerDip);
                    bool trimmed = t.TextWrapping == TextWrapping.NoWrap ? y.Width > t.ActualWidth + 2 : LayoutInformation.GetLayoutClip(t) != null;
                    var parent = VisualTreeHelper.GetParent(t) as FrameworkElement;
                    if (!trimmed && parent != null) trimmed = LayoutInformation.GetLayoutClip(parent) != null;
                    if (trimmed) { failures++; Console.WriteLine("FAILED does not fit (" + spot + "): " + t.Text); }
                }
                CheckFits(c, spot);
            }
        }

        static void LanguageTest(string folder)
        {
            var settings = English(); settings.Apps.Add(new App { Name = "Absent", Enabled = true, Paths = new System.Collections.Generic.List<string> { @"C:\no-such\x.exe" } }); string saved = null; var p = new MainWindow(settings, x => saved = x.Language, Donation.Parse(SampleDonation));
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            p.ShowFound(Discovery.Scan().Take(3).ToList()); LoadIcons(p); p.ShowStatus(true); p.ShowUsed(settings.Apps[0].Copy()); Wait(2200);
            var box = (Panel)p.W.FindName("LanguageList"); Equal(12, box.Children.Count, "twelve flags"); Equal(1, box.Children.Cast<RadioButton>().Count(x => x.IsChecked == true), "one flag is selected");
            foreach (RadioButton b in box.Children)
            {
                string code = (string)b.Tag; b.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, b)); Wait(120);
                Equal(code, saved, "the language is saved (" + code + ")"); p.ShowStatus(true); var tk = (AppRow)((ItemsControl)p.W.FindName("AppList")).Items[1]; tk.Stuck = new AppProcess(); p.ShowVersion(new Version(1, 10, 2), new Version(1, 0)); Equal(Visibility.Visible, tk.StuckVisibility, "the restart button is measured (" + code + ")"); Equal(Language.Text("on"), ((TextBlock)p.W.FindName("Status")).Text, "the text changes (" + code + ")"); Equal(Language.Text("notDetected"), ((AppRow)((ItemsControl)p.W.FindName("AppList")).Items[2]).Status, "a missing app is measured (" + code + ")");
                Capture(p.W, folder + "\\language-" + code + ".png");
                p.W.Width = 500; p.W.Height = 560; Wait(50); CheckFits(p.W, code + " narrow"); Capture(p.W, folder + "\\language-" + code + "-narrow.png");
                settings.LastSupport = null; p.DailySupport(DateTime.Now); Wait(1500); CheckFits(p.W, code + " support"); Capture(p.W, folder + "\\language-" + code + "-support.png"); ((UIElement)p.W.FindName("DonationScreen")).Visibility = Visibility.Collapsed; p.W.Width = 556; p.W.Height = 790; Wait(350);
            }
            var popup = (System.Windows.Controls.Primitives.Popup)p.W.FindName("LanguagePopup"); popup.IsOpen = true; Wait(300);
            var content = (FrameworkElement)popup.Child; var r = new RenderTargetBitmap((int)(content.ActualWidth * 2), (int)(content.ActualHeight * 2), 192, 192, PixelFormats.Pbgra32); r.Render(content);
            var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(r)); using (var f = File.Create(folder + "\\language-picker.png")) e.Save(f);
            popup.IsOpen = false; p.W.Close(); Language.Select("en");
        }

        static void MissingTest(string folder)
        {
            string k = Path.Combine(Path.GetTempPath(), "up-" + Guid.NewGuid().ToString("N")) + "\\"; Directory.CreateDirectory(k + "someone\\AppData");
            try
            {
                var settings = English(); int entry = 0; settings.Apps[0].Paths = new System.Collections.Generic.List<string> { k + "*\\Discord\\" };
                settings.Apps[1] = new App { Name = "Notes", Enabled = true, Paths = new System.Collections.Generic.List<string> { MakeFake(k + "Notes\\Notes.exe") } };
                var p = new MainWindow(settings, x => entry++); p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show(); p.ShowStatus(true);
                var list = (ItemsControl)p.W.FindName("AppList"); var s = list.Items.Cast<AppRow>().ToList(); var unused = new System.Collections.Generic.List<FoundApp>();
                Func<int, CheckBox> key = i => { p.W.UpdateLayout(); return First<CheckBox>(list.ItemContainerGenerator.ContainerFromIndex(i), x => true); };
                Func<string> state = () => { Wait(80); var c = key(0); return s[0].Status + " " + c.IsChecked + " " + c.IsEnabled; };
                Equal("ready True True", state(), "nothing is called missing before the scan ends");
                p.ShowFound(unused); Equal("not detected False False", state(), "a missing app is shown as such and cannot be selected"); Equal("Visible", "" + s[0].RemoveVisibility, "a missing preset app can be removed too"); Equal("ready True", s[1].Status + " " + key(1).IsEnabled, "an installed app is not affected");
                Equal(Language.Text("onDetail1"), ((TextBlock)p.W.FindName("StatusDetail")).Text, "a missing app is not counted"); Equal(Language.Text("notDetectedDetail"), s[0].StatusHint, "says what to do"); Wait(1500); Capture(p.W, folder + "\\10-missing.png");
                s[0].Checked = false; Equal("True 0", settings.Apps[0].Enabled + " " + entry, "its selection does not change"); Equal(true, App.Find(settings.Apps.ToArray(), @"C:\x\DiscordSetup.exe") != null, "the setup file is still covered");
                MakeFake(k + "someone\\Discord\\Update.exe"); p.ShowFound(unused); Equal("not detected False False", state(), "leftovers of an uninstalled app do not count as installed");
                MakeFake(k + "someone\\Discord\\app-1.0\\Discord.exe"); File.WriteAllBytes(k + "someone\\Discord\\app-1.0\\updater_bootstrap.exe", new byte[9000000]); p.ShowFound(unused); Equal("ready True True", state(), "comes back selected once installed"); Equal("Collapsed", "" + s[0].RemoveVisibility, "an installed preset app cannot be removed"); Equal(k + "someone\\Discord\\app-1.0\\Discord.exe", s[0].IconName, "its logo is found even without a Start menu entry");
                Directory.Delete(k + "someone\\Discord", true); p.ShowFound(unused); Equal("not detected False False", state(), "shown as missing again once uninstalled");
                p.ShowSeen(settings.Apps[0].Copy()); Equal("active True True", state(), "an app whose connection is seen counts as installed"); Equal(Language.Text("onDetailN", 2), ((TextBlock)p.W.FindName("StatusDetail")).Text, "it is counted too");
                p.ShowStatus(false); Equal("not detected False False", state(), "goes back to its old state when switched off"); p.ShowStatus(true); p.ShowUsed(settings.Apps[0].Copy()); Equal("connected True True", state(), "an app that got past the block counts as installed");
                File.Delete(k + "Notes\\Notes.exe"); p.ShowFound(unused); Equal("not detected Visible", s[1].Status + " " + s[1].RemoveVisibility, "a manually added app can be removed once it is gone");
                Equal("", Discovery.LocationOf(new App { Paths = new System.Collections.Generic.List<string> { "\\\\server\\share\\x.exe" } }), "a network path is not checked and not called missing");
                p.W.Close();
                settings = English(); settings.Apps[1].Paths = new System.Collections.Generic.List<string> { k + "*\\Roblox\\" }; entry = 0;
                p = new MainWindow(settings, x => entry++); p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show(); p.ShowStatus(true); p.ShowFound(unused); Wait(300);
                list = (ItemsControl)p.W.FindName("AppList"); p.W.UpdateLayout(); Func<Button> removeButton = () => First<Button>(list.ItemContainerGenerator.ContainerFromIndex(1), x => "Remove".Equals(x.Tag) && x.IsVisible);
                Equal(true, removeButton() != null, "the remove button shows for an undetected Roblox"); Capture(p.W, folder + "\\10-missing-remove.png"); Press(removeButton()); Wait(200);
                Equal("0 1", settings.Apps.Count(x => x.Name == "Roblox") + " " + entry, "the removed Roblox leaves the list and this is saved");
                Equal(0, Settings.Parse(new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(settings)).Apps.Count(x => x.Name == "Roblox"), "it does not come back after reopening");
                var rb = Settings.Defaults().Apps[1]; string rexe = rb.Paths[0].Replace("*", "someone") + "Versions\\version-1\\RobloxPlayerBeta.exe";
                p.ShowFound(new System.Collections.Generic.List<FoundApp> { new FoundApp { App = App.FromExe(rexe), Exe = rexe, Icon = "x" } }); Wait(100);
                var restored = ((ItemsControl)p.W.FindName("FoundList")).Items.Cast<AppRow>().Where(x => x.Name.StartsWith("Roblox")).ToList(); Equal("1 True False", restored.Count + " " + (restored.Count > 0 && restored[0].App.Preset) + " " + (restored.Count > 0 && restored[0].Checked), "once installed later it is offered as a preset, unselected");
                p.W.Close();
            }
            finally { Directory.Delete(k, true); }
        }

        static void Wait(int ms)
        {
            var c = new System.Windows.Threading.DispatcherFrame(); var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) };
            t.Tick += delegate { t.Stop(); c.Continue = false; }; t.Start(); System.Windows.Threading.Dispatcher.PushFrame(c);
        }
        static void LoadIcons(MainWindow p)
        {
            foreach (string l in new[] { "AppList", "FoundList" }) foreach (AppRow s in ((ItemsControl)p.W.FindName(l)).Items) if (s.IconName != null) s.Icon = Discovery.GetIcon(s.IconName, 64);
        }

        static int Showcase(string folder)
        {
            var settings = English(); var p = new MainWindow(settings, x => { });
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            string[] show = { "Discord", "Microsoft Edge", "Roblox Player", "Steam", "Spotify", "Epic Games Launcher", "Brave", "WhatsApp", "XBOX", "Microsoft Teams", "Outlook", "OneDrive", "Microsoft Clipchamp", "Copilot" };
            p.ShowFound(Discovery.Scan().Where(b => show.Contains(b.App.Name)).ToList()); LoadIcons(p);
            p.SelectLanguage("en"); p.ShowStatus(true); p.ShowUsed(settings.Apps[0].Copy()); Theme.Apply(p.W, true); Wait(1500); Capture(p.W, folder + "\\underpass.png");
            Theme.Apply(p.W, false); p.ShowStatus(false); Wait(600); p.ShowStatus(true); p.ShowUsed(settings.Apps[0].Copy()); Wait(1500); Capture(p.W, folder + "\\underpass-light.png"); p.W.Close(); return 0;
        }

        static void DiagnosisTest(string folder)
        {
            var settings = English(); int entry = 0; settings.IsOn = false; var p = new MainWindow(settings, x => entry++, Donation.Parse(SampleDonation), new FakeStartup());
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show(); p.ShowFound(Discovery.Scan().Where(b => App.Find(settings.Apps.ToArray(), b.Exe ?? "") != null).ToList()); LoadIcons(p); p.ShowStatus(true);
            Func<string, RadioButton> select = name => (RadioButton)p.W.FindName(name); Action<ButtonBase> click = b => b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, b));
            Func<double> brightness = () => { var r = new RenderTargetBitmap(500, 120, 96, 96, PixelFormats.Pbgra32); var g = new DrawingVisual(); using (var c = g.RenderOpen()) { c.DrawRectangle((Brush)p.W.FindResource("Sky"), null, new Rect(0, 0, 500, 120)); c.DrawRectangle((Brush)p.W.FindResource("Horizon"), null, new Rect(0, 0, 500, 120)); } r.Render(g); var b = new byte[500 * 120 * 4]; r.CopyPixels(b, 2000, 0); return b.Where((x, i) => i % 4 != 3).Average(x => (double)x); };
            Equal("True False False", select("ThemeAuto").IsChecked + " " + select("ThemeLight").IsChecked + " " + select("ThemeDark").IsChecked, "the Windows theme is selected at first");
            select("ThemeLight").IsChecked = true; click(select("ThemeLight")); double a = brightness(); Equal("light 1", settings.Theme + " " + entry, "the light choice is saved"); Wait(1500); Capture(p.W, folder + "\\t1-light.png");
            select("ThemeDark").IsChecked = true; click(select("ThemeDark")); double k = brightness(); Equal("dark 2", settings.Theme + " " + entry, "the dark choice is saved"); Wait(1500); Capture(p.W, folder + "\\t2-dark.png");
            Equal(true, a > 150 && k < 80, "the scene is light in light mode (" + (int)a + ") and dark in dark mode (" + (int)k + ")");
            Equal("dark True", Settings.Parse(settings.ToJson()).Theme + " " + (Settings.Parse("{\"Apps\":[],\"Theme\":\"nonsense\"}") != null), "the choice is kept and a broken value does no harm"); select("ThemeAuto").IsChecked = true; click(select("ThemeAuto")); Equal(null, settings.Theme, "goes back to the Windows theme");

            var group = (GroupBox)((FrameworkElement)((FrameworkElement)p.W.FindName("ThemeList")).Parent).Parent; Equal(Language.Text("appearance"), System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(group).GetName(), "the name of the appearance group is readable");
            foreach (string t in new[] { "1", "500" }) Equal("Support: $" + t, System.Windows.Automation.AutomationProperties.GetName((DependencyObject)p.W.FindName("Donate" + t)), "the support button says what it does");

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Log.LogFileName); File.Delete(path); var checkBox = (CheckBox)p.W.FindName("SettingLog"); var show = (Button)p.W.FindName("ShowLog");
            Log.Write("while off"); Equal("False False Collapsed", Log.IsOn + " " + File.Exists(path) + " " + show.Visibility, "no file is made while off");
            checkBox.IsChecked = true; click(checkBox); Log.Write("first"); Wait(1500); Equal("True True Visible", Log.IsOn + " " + settings.KeepLog + " " + show.Visibility, "the check box opens the log");
            checkBox.IsChecked = false; click(checkBox); Equal("False False True", Log.IsOn + " " + settings.KeepLog + " " + File.Exists(path), "the file stays when switched off"); long size = new FileInfo(path).Length; Log.Write("between"); Wait(1200); Equal(size, new FileInfo(path).Length, "nothing is written while off");
            checkBox.IsChecked = true; click(checkBox); Log.Write("second C:\\Users\\" + Environment.UserName + "\\x.exe " + Environment.MachineName + " D:\\" + Environment.UserName + "_backup\\x.exe"); Wait(1500); Log.Close("test"); string m = File.ReadAllText(path);
            Equal("True True False False", m.Contains("first") + " " + (m.IndexOf("second") > m.IndexOf("first")) + " " + m.Contains("between") + " " + m.Contains("while off"), "appends when opened again");
            Equal(false, m.IndexOf(Environment.UserName, StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf(Environment.MachineName, StringComparison.OrdinalIgnoreCase) >= 0, "user and computer names are not written");
            Equal(false, System.Text.RegularExpressions.Regex.Replace(m, @"[A-Za-z]:\\[^;\r\n]*", "").Where(c => "\u00E7\u011F\u0131\u00F6\u015F\u00FC\u00C7\u011E\u0130\u00D6\u015E\u00DC".IndexOf(c) >= 0).Any() && !m.Contains("could not read"), "the log is in English");

            string d = Path.Combine(Path.GetTempPath(), "underpass-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(d); d = Native.RealPath(MakeFake(d + "\\a.exe")).Replace("\\a.exe", ""); File.WriteAllText(d + "\\target.txt", "protected");
            Func<string, string> attempt = y => { try { using (Log.OpenFile(y)) return "opened"; } catch (Exception) { return "rejected"; } };
            Shell("mklink /H \"" + d + "\\hard.txt\" \"" + d + "\\target.txt\""); Equal("True rejected", File.Exists(d + "\\hard.txt") + " " + attempt(d + "\\hard.txt"), "a file with a second name is not written to");
            Directory.CreateDirectory(d + "\\real"); Shell("mklink /J \"" + d + "\\link\" \"" + d + "\\real\""); Equal("True rejected", Directory.Exists(d + "\\link") + " " + attempt(d + "\\link\\g.txt"), "a path that leads to another folder is not written to"); Equal("opened rejected", attempt(d + "\\new.txt") + " " + attempt(d + "\\real"), "a normal file opens, a folder does not"); Equal("protected", File.ReadAllText(d + "\\target.txt"), "the target did not change");
            using (var f = Log.OpenFile(d + "\\long.txt")) { var v = System.Text.Encoding.ASCII.GetBytes(string.Concat(Enumerable.Range(0, 1000).Select(i => "line " + i.ToString("0000") + "\r\n"))); f.Write(v, 0, v.Length); Log.TrimFile(f, 100); }
            string longText = File.ReadAllText(d + "\\long.txt"); Equal("True True True", longText.StartsWith("line 0") + " " + longText.EndsWith("line 0999\r\n") + " " + (longText.Length <= 100), "when full only the last lines are kept");

            Func<string> check = () => { try { Native.Check(d); return "intact"; } catch (EngineError e) { return e.Antivirus + " " + e.Message; } }; string here = AppDomain.CurrentDomain.BaseDirectory;
            Equal("False " + Language.Text("zipNotExtracted"), check(), "opened from inside the zip"); File.WriteAllText(d + "\\LICENSE.txt", ""); Equal("True " + Language.Text("fileMissing", "WinDivert.dll"), check(), "deleted library");
            File.Copy(here + "WinDivert.dll", d + "\\WinDivert.dll"); Equal("True " + Language.Text("fileMissing", "WinDivert64.sys"), check(), "a driver deleted by the antivirus is named"); File.WriteAllText(d + "\\WinDivert64.sys", "broken"); Equal("False " + Language.Text("fileChanged", "WinDivert64.sys"), check(), "changed driver");
            File.Delete(d + "\\WinDivert64.sys"); File.Copy(here + "WinDivert64.sys", d + "\\WinDivert64.sys"); Shell("mklink /J \"" + d + "-b\" \"" + d + "\""); string actual = d; d = actual + "-b"; Equal("intact " + actual, check() + " " + Native.realFolder, "works again when the file is back, and the driver loads from its real place even through a link"); d = actual; Shell("rmdir \"" + d + "-b\""); bool removed = true; try { File.Delete(d + "\\WinDivert64.sys"); } catch (Exception) { removed = false; } Equal(false, removed, "the driver cannot be deleted while the program is open");
            foreach (string code in Language.Codes) { p.SelectLanguage(code); p.ReportError(Language.Text("fileMissing", "WinDivert64.sys"), true); Wait(120); CheckFits(p.W, code + " warning"); Equal(true, ((UIElement)p.W.FindName("ErrorButton")).IsVisible, "Windows Security button (" + code + ")"); if (code == "en" || code == "en" || code == "ar") Capture(p.W, folder + "\\t3-warning-" + code + ".png"); }
            p.ReportError("x", false); Equal(false, ((UIElement)p.W.FindName("ErrorButton")).IsVisible, "no button for other errors"); p.W.Close();
        }

        static int SceneTest(string folder)
        {
            var settings = English(); var p = new MainWindow(settings, x => { });
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            p.ShowFound(Discovery.Scan().Where(b => b.App.Name != "Discord").ToList()); LoadIcons(p); p.ShowStatus(true); Wait(900); Capture(p.W, folder + "\\s1-no-discord.png");
            var find = ((ItemsControl)p.W.FindName("FoundList")).Items; for (int i = 0; i < 7; i++) ((AppRow)find[1]).Enabled = true;
            p.ShowStatus(true); Wait(1700); Capture(p.W, folder + "\\s2-long-queue.png");
            foreach (var u in settings.Apps.Skip(2).Take(5).ToList()) p.ShowUsed(u.Copy()); Wait(600); Capture(p.W, folder + "\\s3-group-crossing.png"); Wait(2500); Capture(p.W, folder + "\\s3b-group-crossing.png"); Wait(6500); Capture(p.W, folder + "\\s4-crowd.png");
            p.W.Width = 476; Wait(1200); Capture(p.W, folder + "\\s5-narrow.png"); p.W.Width = 900; Wait(1200); Capture(p.W, folder + "\\s6-wide.png");
            p.ShowStatus(false); Wait(600); Capture(p.W, folder + "\\s7-off.png"); p.W.Close(); return 0;
        }

        const string SampleDonation = "{\"Page\":\"https://example.test/\"}";

        static int SupportFilm(string folder)
        {
            var p = new MainWindow(English(), x => { }, Donation.Parse(SampleDonation));
            p.W.ShowInTaskbar = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show(); p.W.Activate();
            p.ShowFound(Discovery.Scan()); LoadIcons(p); p.ShowStatus(true); Theme.Apply(p.W, true); Wait(600);
            var s = System.Diagnostics.Stopwatch.StartNew(); bool opened = false; Console.WriteLine("window in front: " + p.W.IsActive);
            while (s.ElapsedMilliseconds < 14500) { if (!opened && s.ElapsedMilliseconds > 7600) { opened = true; p.DailySupport(DateTime.Now); } Capture(p.W, folder + "\\" + s.ElapsedMilliseconds.ToString("00000") + ".png"); Wait(15); }
            p.W.Close(); return 0;
        }

        static string MakeFake(string path) { Directory.CreateDirectory(Path.GetDirectoryName(path)); File.Copy(System.Reflection.Assembly.GetExecutingAssembly().Location, path, true); return path; }
        static void Shell(string s) { using (var c = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c " + s) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true })) { c.StandardOutput.ReadToEnd(); c.WaitForExit(); } }

        static void ExeTest(MainWindow p, Settings settings, string d)
        {
            int n = settings.Apps.Count; string k = d + "-exe\\"; Directory.CreateDirectory(k); Func<string> errorMessage = () => ((TextBlock)p.W.FindName("ErrorText")).Text;
            string test = System.Reflection.Assembly.GetExecutingAssembly().Location, win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            File.WriteAllText(k + "empty.exe", ""); File.WriteAllText(k + "text.exe", new string('a', 5000)); File.WriteAllText(k + "MZ.exe", "MZ" + new string('\0', 3000)); File.WriteAllBytes(k + "half.exe", File.ReadAllBytes(test).Take(300).ToArray()); File.WriteAllBytes(k + "partial.exe", File.ReadAllBytes(test).Take((int)new FileInfo(test).Length / 2).ToArray());
            File.Copy(win + "\\System32\\version.dll", k + "dll.exe"); File.Copy(test, k + "picture.png"); Directory.CreateDirectory(k + "folder.exe");
            foreach (string s in new[] { "empty.exe", "text.exe", "MZ.exe", "half.exe", "partial.exe", "dll.exe", "picture.png", "folder.exe", "never-there.exe" }) { p.AddExe(k + s); Equal(n + " True", settings.Apps.Count + " " + (errorMessage() == Language.Text("notExe")), "a nonsense file is rejected: " + s); }
            foreach (string s in new[] { @"\\example.test\p\a.exe", "a.exe", @"C:a.exe", @"\\.\pipe\a.exe", @"C:\a|b.exe" }) { var elapsed = System.Diagnostics.Stopwatch.StartNew(); p.AddExe(s); Equal(n + " True True", settings.Apps.Count + " " + (errorMessage() == Language.Text("notExe")) + " " + (elapsed.ElapsedMilliseconds < 500), "a nonsense path is rejected: " + s); }
            foreach (string s in new[] { win + "\\System32\\svchost.exe", win + "\\explorer.exe", win.ToUpperInvariant() + "\\system32\\CMD.EXE", MakeFake(k + "Underpass.exe") }) { p.AddExe(s); Equal(n + " True", settings.Apps.Count + " " + (errorMessage() == Language.Text("exeNotAllowed")), "a system program is rejected: " + Path.GetFileName(s)); }
            Shell("mklink /J \"" + k + "link\" \"" + k + "real place\"");
            string[] places = { "pläin.exe", "Spaced Földer (2)\\Łódź & Ñandú [v2] 'x'.exe", "游戏\\игра.exe", "vérsion\\app-4.2.1\\current.exe", "dotted.na.me.exe", "LARGE.EXE", new string('u', 60) + "\\" + new string('z', 60) + ".exe" };
            var add = places.Select(y => new[] { MakeFake(k + y), k + y }).ToList(); string original = MakeFake(k + "real place\\hidden.exe"); add.Add(new[] { original, k + "link\\hidden.exe" });
            foreach (var e in add)
            {
                p.AddExe(e[1]); n++; var u = settings.Apps.Last();
                using (var c = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e[1], "x wait") { UseShellExecute = false, CreateNoWindow = true }))
                {
                    string path = Native.ProcessPath((uint)c.Id); c.WaitForExit();
                    Equal(n + " True True", settings.Apps.Count + " " + u.Enabled + " " + (App.Find(new[] { u }, path) == u), "an exe that was not found is added and recognized when it runs: " + e[1].Substring(k.Length));
                }
                p.AddExe(e[1]); Equal(n, settings.Apps.Count, "  is not added twice");
            }
            Shell("rmdir \"" + k + "link\"");
        }

        static int Film(string folder, bool all)
        {
            var settings = English(); var p = new MainWindow(settings, x => { });
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            string[] show = { "Discord", "Microsoft Edge", "Roblox Player", "Steam", "Spotify", "Epic Games Launcher", "Brave", "WhatsApp", "XBOX", "Microsoft Teams", "Outlook", "OneDrive", "Microsoft Clipchamp", "Copilot" };
            p.ShowFound(Discovery.Scan().Where(b => all || show.Contains(b.App.Name)).ToList()); LoadIcons(p); p.SelectLanguage("en"); p.ShowStatus(false); Theme.Apply(p.W, true); Wait(900);
            var s = System.Diagnostics.Stopwatch.StartNew(); int step = 0;
            while (s.ElapsedMilliseconds < 9800)
            {
                if (step == 0 && s.ElapsedMilliseconds > 400) { step++; ((ItemsControl)p.W.FindName("FoundList")).Items.Cast<AppRow>().First(x => x.Name == "Steam").Enabled = true; }
                if (step == 1 && s.ElapsedMilliseconds > 2300) { step++; p.ShowStatus(true); }
                if (step == 2 && s.ElapsedMilliseconds > 3800) { step++; p.ShowUsed(settings.Apps[0].Copy()); }
                if (step == 3 && s.ElapsedMilliseconds > 6300) { step++; p.ShowUsed(settings.Apps[1].Copy()); }
                Capture(p.W, folder + "\\" + s.ElapsedMilliseconds.ToString("00000") + ".png"); Wait(15);
            }
            p.W.Close(); return 0;
        }

        static int StuckProgram(string type)
        {
            if (type == "stuck-parent") using (System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(System.Reflection.Assembly.GetExecutingAssembly().Location, "x stuck-child") { UseShellExecute = false, CreateNoWindow = true })) { }
            if (type == "stuck-window") { var w = new Window { Title = "Save changes?", Width = 200, Height = 100, Left = -3000, ShowInTaskbar = false, ShowActivated = false, WindowStartupLocation = WindowStartupLocation.Manual }; w.Closing += (g, e) => e.Cancel = true; w.Show(); Wait(45000); return 0; }
            if (type == "stuck-save")
            {
                var w = new Window { Width = 200, Height = 100, Left = -3000, ShowInTaskbar = false, ShowActivated = false, WindowStartupLocation = WindowStartupLocation.Manual };
                w.Closing += (g, e) => { w.Hide(); System.Threading.Thread.Sleep(3000); File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saved.txt"), "complete"); Environment.Exit(0); }; w.Show(); Wait(45000); return 0;
            }
            if (type == "stuck-alive" || type == "stuck-linked") new System.Net.Sockets.TcpClient().Connect("1.1.1.1", 443);
            if (type == "stuck-child" || type == "stuck-alive") new System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, System.Net.Sockets.ProtocolType.Tcp).BeginConnect("195.175.254.2", 443, x => { }, null);
            System.Threading.Thread.Sleep(45000); return 0;
        }

        static System.Collections.Generic.List<System.Diagnostics.Process> MyProcesses(string folder)
        {
            return System.Diagnostics.Process.GetProcesses().Where(c => { string y = Native.ProcessPath((uint)c.Id); return y != null && y.StartsWith(folder, StringComparison.OrdinalIgnoreCase); }).ToList();
        }

        static void StuckTest(string folder)
        {
            string k = Path.Combine(Path.GetTempPath(), "underpass-" + Guid.NewGuid().ToString("N")); k = Path.GetDirectoryName(Native.RealPath(MakeFake(k + "\\root.exe"))) + "\\";
            Func<string, string, System.Diagnostics.Process> launch = (name, type) =>
            {
                string path = MakeFake(k + name + "\\" + name + ".exe"); using (var cmd = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c start \"\" /b \"" + path + "\" x " + type) { UseShellExecute = false, CreateNoWindow = true })) cmd.WaitForExit(5000);
                for (int i = 0; i < 40; i++) { Wait(100); var c = MyProcesses(k + name + "\\").OrderBy(x => x.StartTime).FirstOrDefault(); if (c != null) return c; }
                throw new Exception(name + " did not open");
            };
            Func<string, App> makeApp = name => App.FromExe(k + name + "\\" + name + ".exe");
            try
            {
                var engine = new Engine(); var c1 = launch("Stalled", "stuck-parent"); var u = makeApp("Stalled"); engine.SetApps(new[] { u }); Wait(1200);
                var l = engine.StuckApps(); Equal("False", string.Join(",", l.Select(x => x.Alive)), "an app that reaches nothing is stuck"); Equal("1 Stalled " + c1.Id, l.Count + " " + string.Join(",", l.Select(x => x.App.Name + " " + (x.Root == null ? 0 : x.Root.Pid))), "the program waiting for a fake address and its main process are found");
                u.Enabled = false; engine.SetApps(new[] { u }); Equal(0, engine.StuckApps().Count, "not checked when unselected"); u.Enabled = true;
                var root = Restarter.Root(u, (uint)c1.Id); Equal(2, Restarter.Tree(u, root).Count, "its child process counts too");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(MakeFake(k + "Neighbor\\Neighbor.exe"), "x stuck-wait") { UseShellExecute = false, CreateNoWindow = true }); Wait(400); var neighbor = MyProcesses(k + "Neighbor\\").First();
                Equal(true, Restarter.Close(u, root, false), "a program without a window is closed"); Equal("0 1", MyProcesses(k + "Stalled\\").Count + " " + MyProcesses(k + "Neighbor\\").Count, "closes with its child process, other programs are left alone");
                Equal(false, Restarter.IsAlive(root), "it is known to have closed"); Equal(false, Restarter.Start(u, root, true), "nothing is done for one that has closed");
                Equal(null, Restarter.Root(makeApp("Neighbor"), (uint)neighbor.Id), "one started by another program (a game) is not restarted");
                launch("Live", "stuck-alive"); Wait(1500); engine.SetApps(new[] { makeApp("Live") }); Equal("True", string.Join(",", engine.StuckApps().Select(x => x.Alive)), "one connected elsewhere counts as alive"); Equal(0, engine.ConnectedApps().Count, "one waiting for the block page does not count as working");
                launch("Linked", "stuck-linked"); Wait(1500); var linkedApp = makeApp("Linked"); engine.SetApps(new[] { linkedApp, makeApp("Neighbor") }); Equal("Linked", string.Join(",", engine.ConnectedApps().Select(x => x.Name)), "a connected app opened earlier is seen, an unconnected one is not");
                linkedApp.Enabled = false; engine.SetApps(new[] { linkedApp }); Equal(0, engine.ConnectedApps().Count, "an unselected one is not seen");
                Func<string, bool, string, int, bool> makeStuck = (name, preset, exe, minutes) => new StuckApp { App = new App { Name = name, Preset = preset }, Root = new AppProcess { FilePath = "C:\\x\\" + exe, Started = DateTime.UtcNow.AddMinutes(-minutes) } }.Automatic(DateTime.UtcNow);
                Equal("True True False True False", makeStuck("Discord", true, "Discord.exe", 90) + " " + makeStuck("Roblox", true, "RobloxPlayerBeta.exe", 90) + " " + makeStuck("Roblox", true, "RobloxStudioBeta.exe", 1) + " " + makeStuck("Notes", false, "Notes.exe", 2) + " " + makeStuck("Notes", false, "Notes.exe", 30), "Roblox and newly opened apps by themselves; Studio and long running ones after asking");
                var stuckBrowser = launch("librewolf", "stuck-wait"); Equal(null, Restarter.Root(makeApp("librewolf"), (uint)stuckBrowser.Id), "a browser is not restarted");
                var c2 = launch("Notes", "stuck-window"); Wait(1500); var pu = makeApp("Notes"); var k2 = Restarter.Root(pu, (uint)c2.Id);
                Equal("False False", Restarter.Close(pu, k2, false) + " " + c2.HasExited, "a program asking to save stays open");
                IntPtr environment, token = Restarter.GetToken(k2); Equal("True True", (token != IntPtr.Zero) + " " + (Restarter.CreateEnvironmentBlock(out environment, token, false) && environment != IntPtr.Zero && System.Runtime.InteropServices.Marshal.PtrToStringUni(environment).Contains("=")), "the environment of the app's own user is used");
                var c4 = launch("Saver", "stuck-save"); Wait(1500); Equal("True True", Restarter.Close(makeApp("Saver"), Restarter.Root(makeApp("Saver"), (uint)c4.Id), false) + " " + File.Exists(k + "Saver\\saved.txt"), "a program that saves a file while closing is not cut short");
                var settings = English(); settings.Apps.Add(pu); var p = new MainWindow(settings, x => { }); p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show(); p.ShowStatus(true);
                var row = ((ItemsControl)p.W.FindName("AppList")).Items.Cast<AppRow>().ToList(); var at = DateTime.UtcNow; var dc = settings.Apps[0];
                bool alive = true; Action<App, AppProcess, int> look = (x, y, seconds) => p.ShowStuck(new System.Collections.Generic.List<StuckApp> { new StuckApp { App = x.Copy(), Root = y, Alive = alive } }, at.AddSeconds(seconds));
                Action toggle = () => { p.ShowStatus(false); p.ShowStatus(true); };
                look(pu, k2, 0); Equal(null, row[2].Stuck, "no button at once, it may fix itself"); look(pu, k2, 7); Wait(300);
                var d = First<Button>((DependencyObject)p.W.FindName("AppList"), b => "Restart".Equals(b.Tag) && b.IsVisible); Equal("Notes: Restart", d == null ? "" : System.Windows.Automation.AutomationProperties.GetName(d), "a stuck tile gets a button"); Equal(false, c2.HasExited, "one with a connection is not closed by itself"); Capture(p.W, folder + "\\9-stuck.png");
                alive = false; toggle(); look(pu, k2, 0); look(pu, k2, 7); Equal(true, row[2].Restarting, "a newly opened stuck app is restarted by itself"); Wait(7500);
                Equal("False True Collapsed", c2.HasExited + " " + (row[2].Stuck != null) + " " + ((UIElement)p.W.FindName("ErrorBox")).Visibility, "if it does not want to close it stays open and a button shows instead of an error"); alive = true;
                p.ShowUsed(pu.Copy()); Wait(100); Equal("True False", row[2].Connected + " " + d.IsVisible, "the button goes away once connected");
                toggle(); look(pu, k2, 0); look(pu, k2, 7); Wait(100); Press(d); Wait(7500); Equal("False " + Language.Text("restartFailed", "Notes"), c2.HasExited + " " + ((TextBlock)p.W.FindName("ErrorText")).Text, "the user is told about one that does not close");
                toggle(); p.ShowUsed(dc.Copy()); toggle(); look(dc, k2, 0); look(dc, k2, 7); Equal("True False", (row[0].Stuck != null) + " " + row[0].Restarting, "a Discord that just worked is not closed by itself");
                toggle(); p.ShowUsed(dc.Copy()); var firstCrossing = row[0].LastConnected; Wait(50); p.ShowUsed(dc.Copy()); Equal(true, row[0].LastConnected > firstCrossing, "the last connection time is refreshed on every connection");
                var c3 = launch("Dc", "stuck-wait"); var k3 = Restarter.Root(makeApp("Dc"), (uint)c3.Id); settings.LastStop = DateTime.UtcNow; toggle(); look(dc, k3, 0); look(dc, k3, 7); Equal("True False", (row[0].Stuck != null) + " " + row[0].Restarting, "a Discord that worked before is not closed when Underpass reopens"); settings.LastStop = k3.Started.AddMinutes(-1);
                toggle(); string s0 = row[2].Status; p.ShowSeen(pu.Copy()); Wait(100); Equal("ready active True False " + Language.Text("workingDetail"), s0 + " " + row[2].Status + " " + row[2].Working + " " + row[2].Waiting + " " + row[2].StatusHint, "an app that works without meeting the block shows as working"); Equal(true, row[2].Through, "it passes the gate without visiting a blocked site"); Wait(2500); Capture(p.W, folder + "\\9-working.png");
                p.ShowUsed(pu.Copy()); string s1 = row[2].Status; p.ShowSeen(pu.Copy()); Equal("connected connected", s1 + " " + row[2].Status, "the connected text does not go back"); toggle(); Equal("ready", row[2].Status, "starts from ready when switched off and on");
                toggle(); look(dc, k3, 0); Equal(false, row[0].Restarting, "Discord is waited for first too");
                look(dc, k3, 7); Equal("True restarting", row[0].Restarting + " " + row[0].Status, "a stuck Discord is restarted by itself"); Wait(3500); Equal(true, c3.HasExited, "the stuck process is closed");
                p.W.Close();
            }
            finally { foreach (var c in MyProcesses(k)) try { c.Kill(); c.WaitForExit(2000); } catch (Exception) { } Wait(300); Directory.Delete(k, true); }
        }

        static void VersionTest(MainWindow p, Settings settings, string folder)
        {
            foreach (var x in new[] { "https://github.com/a/b/releases/tag/v1.2|1.2", "https://github.com/a/b/releases/tag/1.10.3|1.10.3", "https://github.com/a/b/releases|", "https://github.com/a/b/releases/tag/v1.2-beta|", "https://github.com/a/b/releases/tag/v1.2\n|", "https://github.com/a/b/releases/tag/99999.1|", "|" })
            { var b = x.Split('|'); Equal(b[1], "" + Updates.Parse(b[0]), "the version is read: " + b[0].Trim()); }
            Equal(null, Updates.Parse(null), "no version without a redirect");
            var actual = Updates.LatestVersion("https://github.com/basil00/WinDivert/releases/latest"); Equal(true, actual != null && actual >= new Version(2, 2, 2), "a real version is read from GitHub: " + actual);
            Equal(null, Updates.LatestVersion("https://github.com/basil00/no-such-repository-0/releases/latest"), "a missing page is skipped silently"); Equal(null, Updates.LatestVersion("https://127.0.0.1:9/"), "no connection is skipped silently");
            var box = (UIElement)p.W.FindName("UpdateBox"); Func<string, Version> v = s => new Version(s); Action<string, string> show = (y, linkedApp) => { p.ShowVersion(v(y), v(linkedApp)); Wait(50); };
            show("1.0", "1.0.0.0"); Equal(false, box.IsVisible, "no notice for the same version"); show("1.0", "1.1.0.0"); Equal(false, box.IsVisible, "no notice for an older version");
            show("1.10", "1.9.0.0"); Equal("True New version available: 1.10", box.IsVisible + " " + ((TextBlock)p.W.FindName("UpdateText")).Text, "1.10 is newer than 1.9"); Capture(p.W, folder + "\\update.png");
            Press((Button)p.W.FindName("UpdateSkip")); Equal("False 1.10", box.IsVisible + " " + settings.SkippedVersion, "the skipped version closes"); show("1.10", "1.9.0.0"); Equal(false, box.IsVisible, "the skipped version is not announced again"); show("1.11", "1.9.0.0"); Equal(true, box.IsVisible, "the next version is announced");
            ((System.Windows.Threading.DispatcherTimer)typeof(MainWindow).GetField("versionTimer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(p)).Stop();
            int checks = 0; p.LatestVersion = () => { checks++; return v("9.9"); }; var h = (CheckBox)p.W.FindName("SettingUpdates"); Action clickItem = () => { h.IsChecked = h.IsChecked != true; h.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, h)); Wait(300); };
            clickItem(); Equal("False True 0", box.IsVisible + " " + settings.NoUpdateCheck + " " + checks, "GitHub is not checked when notices are off"); clickItem(); Equal("True False 1", box.IsVisible + " " + settings.NoUpdateCheck + " " + checks, "checked at once when switched on");
            Equal("9.9 True", settings.SkippedVersion == "1.10" ? "9.9 " + Settings.Parse(new Settings { NoUpdateCheck = true, Apps = settings.Apps }.ToJson()).NoUpdateCheck : "", "the choice is kept"); p.ShowVersion(null, v("1.0"));
        }

        class FakeStartup : Startup
        {
            public bool Logon, Permission, Broken; public int Refreshed;
            public override bool Exists(bool session) { return session ? Logon : Permission; }
            public override void Set(bool session, bool launch) { if (Broken) throw new InvalidOperationException(Language.Text("settingNeedsAdmin")); if (session) Logon = launch; else Permission = launch; }
            public override void Refresh() { Refreshed++; }
        }

        static void SettingsTest(string folder)
        {
            foreach (bool session in new[] { true, false })
            {
                string result = "valid"; try { Startup.Call(Startup.Root(), "RegisterTask", "Underpass-Trial", Startup.Xml(session), 1, null, null, 3, null); } catch (Exception h) { result = h.Message; }
                Equal("valid", result, "Windows accepts the task definition (" + (session ? "logon" : "manual") + ")");
                Equal(session, Startup.Xml(session).Contains("LogonTrigger") && Startup.Xml(session).Contains(Startup.LogonArg), "only the logon task runs by itself");
            }
            bool remains = true; try { Startup.Call(Startup.Root(), "GetTask", "Underpass-Trial"); } catch (Exception) { remains = false; } Equal(false, remains, "no trial task is left behind");
            Func<string, bool> isProtected = s => Startup.IsProtected(s);
            Equal("True True False False False", isProtected("O:BAG:BAD:P(A;;FA;;;BA)(A;;FA;;;SY)(A;;GRGX;;;BU)") + " " + isProtected("O:SYG:SYD:(A;;0x1200a9;;;BU)") + " " + isProtected("O:BAG:BAD:P(A;;FA;;;BU)") + " " + isProtected("O:BAG:BAD:P(A;;GW;;;BU)") + " " + isProtected("O:BUG:BAD:P(A;;FA;;;BA)"), "a task that others can change is not accepted");
            string copyFolder = Path.GetTempPath() + "underpass-copy-" + Guid.NewGuid() + "\\"; foreach (var y in new[] { "a\\", "b\\" }) { Directory.CreateDirectory(copyFolder + y); foreach (var name in new[] { "Underpass.exe", "WinDivert.dll", "WinDivert64.sys" }) File.WriteAllText(copyFolder + y + name, name); }
            Func<bool> intact = () => Startup.IsCopyIntact(copyFolder + "a\\Underpass.exe", copyFolder + "b"); Equal(true, intact(), "an identical copy is intact"); File.WriteAllText(copyFolder + "b\\WinDivert.dll", "broken"); Equal(false, intact(), "a copy with a changed file is renewed"); File.WriteAllText(copyFolder + "b\\WinDivert.dll", "WinDivert.dll"); File.Delete(copyFolder + "b\\WinDivert64.sys"); Equal(false, intact(), "a copy with a deleted driver is renewed"); Directory.Delete(copyFolder, true);
            var stopped = Settings.Defaults(); stopped.EngineOn = true; stopped.LastStop = new DateTime(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc); var parsed = Settings.Parse(stopped.ToJson()); Equal("True True", parsed.EngineOn + " " + (parsed.LastStop.Value.ToUniversalTime() == stopped.LastStop), "the closing time is kept");
            Equal(new Version(0, 0), Startup.VersionOf(Path.GetTempPath() + "none-" + Guid.NewGuid() + ".exe"), "a missing copy is renewed"); string brokenFile = Path.GetTempFileName(); File.WriteAllText(brokenFile, "MZ half"); Equal(new Version(0, 0), Startup.VersionOf(brokenFile), "a half finished copy is renewed"); File.Delete(brokenFile);
            string heldExe = MakeFake(Path.Combine(Path.GetTempPath(), "underpass-" + Guid.NewGuid().ToString("N"), "Hold.exe")); using (var tc = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(heldExe, "x hold") { UseShellExecute = false, CreateNoWindow = true }))
            {
                Wait(1200); bool changed = true; try { File.Move(heldExe, heldExe + ".old"); } catch (IOException) { changed = false; } Equal(false, changed, "it cannot be replaced while running"); tc.WaitForExit(5000);
            }
            Directory.Delete(Path.GetDirectoryName(heldExe), true);
            var canWrite = Startup.FolderSecurity().GetAccessRules(true, true, typeof(System.Security.Principal.SecurityIdentifier)).Cast<System.Security.AccessControl.FileSystemAccessRule>()
                .Where(k => (k.FileSystemRights & (System.Security.AccessControl.FileSystemRights.Write | System.Security.AccessControl.FileSystemRights.Delete | System.Security.AccessControl.FileSystemRights.DeleteSubdirectoriesAndFiles | System.Security.AccessControl.FileSystemRights.ChangePermissions | System.Security.AccessControl.FileSystemRights.TakeOwnership)) != 0).Select(k => k.IdentityReference.Value).OrderBy(x => x);
            Equal("S-1-5-18 S-1-5-32-544", string.Join(" ", canWrite), "only administrators and Windows can write to the allowed copy");
            string me = System.Reflection.Assembly.GetExecutingAssembly().Location, d = Path.Combine(Path.GetTempPath(), "underpass-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(d);
            File.Copy(me, d + "\\a.exe"); var bytes = File.ReadAllBytes(me); bytes[bytes.Length / 2] ^= 1; File.WriteAllBytes(d + "\\b.exe", bytes);
            Equal("True False False", Startup.Same(me, d + "\\a.exe") + " " + Startup.Same(me, d + "\\b.exe") + " " + Startup.Same(me, d + "\\none.exe"), "another or changed program does not open without permission"); Directory.Delete(d, true);

            var settings = English(); settings.IsOn = false; var fakeStartup = new FakeStartup(); var p = new MainWindow(settings, x => { }, Donation.Parse(SampleDonation), fakeStartup);
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000;
            p.Begin(true); Wait(300); Equal("False 1", p.W.IsVisible + " " + fakeStartup.Refreshed, "no window when started with Windows"); p.ShowStatus(true); Wait(500);
            p.BringToFront(); Wait(1500); Equal(true, p.W.IsVisible, "the window opens from the tray icon"); Capture(p.W, folder + "\\settings-from-silent.png"); Equal(1.0, ((UIElement)p.W.FindName("StatusArea")).Opacity, "text that started while hidden is visible");
            var window = (System.Windows.Controls.Primitives.Popup)p.W.FindName("SettingsPopup"); var launch = (Button)p.W.FindName("OpenSettings"); CheckBox o = (CheckBox)p.W.FindName("SettingLogon"), i = (CheckBox)p.W.FindName("SettingPermission");
            Action<CheckBox> clickItem = k => { k.IsChecked = k.IsChecked != true; k.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, k)); };
            fakeStartup.Permission = true; Press(launch); Wait(200); Equal("True False True", window.IsOpen + " " + o.IsChecked + " " + i.IsChecked, "settings show the state in Windows");
            clickItem(o); Equal("True True", fakeStartup.Logon + " " + fakeStartup.Permission, "start with Windows turns on, the other does not change"); clickItem(i); Equal("True False", fakeStartup.Logon + " " + fakeStartup.Permission, "the permission setting turns off");
            foreach (string code in Language.Codes)
            {
                p.SelectLanguage(code); window.IsOpen = true; Wait(250); var ic = (FrameworkElement)window.Child;
                Equal(true, ic.ActualHeight > 150 && ic.ActualHeight < 700, "the settings fit (" + code + ") " + (int)ic.ActualHeight); Equal(code == "ar" || code == "fa" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight, ic.FlowDirection, "direction (" + code + ")");
                var r = new RenderTargetBitmap((int)(ic.ActualWidth * 1.5), (int)(ic.ActualHeight * 1.5), 144, 144, PixelFormats.Pbgra32); r.Render(ic); var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(r)); using (var f = File.Create(folder + "\\settings-" + code + ".png")) e.Save(f);
            }
            p.SelectLanguage("en"); VersionTest(p, settings, folder);
            window.IsOpen = true; Wait(150); fakeStartup.Broken = true; clickItem(i); Wait(100);
            Equal("False False " + Language.Text("settingFailed", Language.Text("settingNeedsAdmin")), window.IsOpen + " " + i.IsChecked + " " + ((TextBlock)p.W.FindName("ErrorText")).Text, "a setting that cannot change goes back and says why");
            p.Release(); Environment.ExitCode = failures;
        }

        static void Press(Button b) { b.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, b)); }

        static void SupportTest(string folder)
        {
            int entry = 0; var settings = English(); var p = new MainWindow(settings, x => entry++, Donation.Parse(SampleDonation));
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            var screen = (UIElement)p.W.FindName("DonationScreen"); var next = (Button)p.W.FindName("DonationContinue"); var counter = (UIElement)p.W.FindName("Counter"); var launch = (Button)p.W.FindName("OpenSupport");
            Func<string> focused = () => ((FrameworkElement)System.Windows.Input.FocusManager.GetFocusedElement(p.W)).Name;
            Action<System.Windows.Input.Key> press = k => screen.RaiseEvent(new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice, PresentationSource.FromVisual(p.W), 0, k) { RoutedEvent = UIElement.PreviewKeyDownEvent });
            Equal(Visibility.Visible, launch.Visibility, "the support icon is visible"); Press(launch); Wait(1400);
            Equal("Visible Collapsed True", screen.Visibility + " " + counter.Visibility + " " + next.IsEnabled, "no wait when opened by hand"); Capture(p.W, folder + "\\7-support.png");
            Theme.Apply(p.W, !Theme.IsDark(null)); p.W.Width = 500; p.W.Height = 520; Wait(100); Capture(p.W, folder + "\\8-support-small.png"); p.W.Width = 556; p.W.Height = 790; Capture(p.W, folder + "\\8-support-other-theme.png");
            Press(next); Equal("Collapsed OpenSupport", screen.Visibility + " " + focused(), "focus returns to the button when closed");
            var day = new DateTime(2026, 12, 30, 23, 59, 0); var s = System.Diagnostics.Stopwatch.StartNew(); p.DailySupport(day);
            Equal("Visible Visible False 5", screen.Visibility + " " + counter.Visibility + " " + next.IsEnabled + " " + ((TextBlock)p.W.FindName("CounterText")).Text, "counts down on the first opening of the day"); Equal(1, entry, "the day is saved");
            press(System.Windows.Input.Key.Escape); Equal(Visibility.Visible, screen.Visibility, "Esc does not close it during the countdown");
            while (!next.IsEnabled && s.ElapsedMilliseconds < 9000) Wait(50);
            Equal(true, s.ElapsedMilliseconds >= 4500 && s.ElapsedMilliseconds < 6500, "waits for 5 seconds (" + s.ElapsedMilliseconds + " ms)");
            press(System.Windows.Input.Key.Escape); Equal("Collapsed MainSwitch", screen.Visibility + " " + focused(), "then Esc closes it and focus returns to the main switch");
            p.DailySupport(day); Equal(Visibility.Collapsed, screen.Visibility, "does not show again on the same day");
            p.DailySupport(day.AddMinutes(1)); Equal(Visibility.Visible, screen.Visibility, "shows again the next day"); p.W.Close();
            var unused = new MainWindow(English(), x => { }, Donation.Parse("{\"Page\":\"\"}")); unused.W.ShowInTaskbar = false; unused.W.Left = -3000; unused.W.Show(); unused.DailySupport(day);
            Equal(Visibility.Collapsed, ((UIElement)unused.W.FindName("DonationScreen")).Visibility, "no daily screen without a link"); Equal(Visibility.Collapsed, ((UIElement)unused.W.FindName("OpenSupport")).Visibility, "no icon without a link"); unused.W.Close();
        }

        [STAThread]
        static int Main(string[] a)
        {
            if (a.Length > 1 && a[1] == "wait") { System.Threading.Thread.Sleep(400); return 0; }
            if (a.Length > 1 && a[1].StartsWith("stuck-")) return StuckProgram(a[1]);
            if (a.Length > 1 && a[1] == "stuck") { StuckTest(a[0]); Console.WriteLine(failures == 0 ? "ALL PASSED" : failures + " TESTS FAILED"); return failures; }
            if (a.Length > 1 && a[1] == "missing") { MissingTest(a[0]); Console.WriteLine(failures == 0 ? "ALL PASSED" : failures + " TESTS FAILED"); return failures; }
            if (a.Length > 1 && a[1] == "diagnosis") { DiagnosisTest(a[0]); Console.WriteLine(failures == 0 ? "ALL PASSED" : failures + " TESTS FAILED"); Environment.Exit(failures); }
            if (a.Length > 1 && a[1] == "hold") { Startup.Hold(); System.Threading.Thread.Sleep(2500); return 0; }
            if (a.Length > 1 && a[1] == "settings") { SettingsTest(a[0]); Console.WriteLine(failures == 0 ? "ALL PASSED" : failures + " TESTS FAILED"); return failures; }
            if (a.Length > 1 && a[1] == "showcase") return Showcase(a[0]);
            if (a.Length > 1 && a[1] == "scene") return SceneTest(a[0]);
            if (a.Length > 1 && a[1] == "support") return SupportFilm(a[0]);
            if (a.Length > 1 && a[1] == "film") return Film(a[0], a.Length > 2);
            if (a.Length > 1 && a[1] == "language") { LanguageTest(a[0]); Console.WriteLine(failures == 0 ? "ALL PASSED" : failures + " TESTS FAILED"); return failures; }
            var settings = English(); int entry = 0; settings.IsOn = false;
            string brv = @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe"; var brvU = App.FromExe(brv); brvU.Name = "Brave"; settings.Apps.Add(brvU);
            var p = new MainWindow(settings, x => entry++);
            p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -3000; p.W.Show();
            p.ShowFound(Discovery.Scan()); LoadIcons(p);
            Capture(p.W, a[0] + "\\1-off.png");
            int n = settings.Apps.Count;
            string d = Path.Combine(Path.GetTempPath(), "underpass-" + Guid.NewGuid().ToString("N"), "Sample"); Directory.CreateDirectory(d + "\\app-1.2.3"); d = Native.RealPath(MakeFake(d + "\\Update.exe")).Replace("\\Update.exe", ""); MakeFake(d + "\\app-1.2.3\\Sample.exe");
            p.AddExe(d + "\\Update.exe");
            Equal(d + "\\", settings.Apps.Last().Paths[0], "an Update.exe shortcut adds the folder"); Equal(n + 1, settings.Apps.Count, "added"); Equal(1, entry, "saved");
            p.AddExe(d + "\\app-1.2.3\\Sample.exe"); Equal(n + 1, settings.Apps.Count, "the same app is not added twice");
            ExeTest(p, settings, d); n = settings.Apps.Count - 1;
            Capture(p.W, a[0] + "\\2-error.png");
            foreach (string address in new[] { "https://example.test/a.exe", @"\\example.test\p\a.exe", "file://example.test/p/a.exe", @"C:\a|b.exe", "file:///C:/none/a.exe", "" })
            {
                File.WriteAllText(d + "\\k.url", "[InternetShortcut]\r\nURL=" + address + "\r\n"); var elapsed = System.Diagnostics.Stopwatch.StartNew(); p.AddExe(d + "\\k.url");
                Equal(n + 1 + " True True", settings.Apps.Count + " " + (((TextBlock)p.W.FindName("ErrorText")).Text == Language.Text("badShortcut")) + " " + (elapsed.ElapsedMilliseconds < 500), "an invalid shortcut is rejected: " + address);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(d) + "\\Opera"); foreach (string e in new[] { "launcher.exe", "opera.exe" }) MakeFake(Path.GetDirectoryName(d) + "\\Opera\\" + e);
            File.WriteAllText(d + "\\k.url", "[InternetShortcut]\r\nURL=" + new Uri(Path.GetDirectoryName(d) + "\\Opera\\launcher.exe").AbsoluteUri + "\r\n");
            p.AddExe(d + "\\k.url"); Equal(Path.GetDirectoryName(d) + "\\Opera\\opera.exe", settings.Apps.Last().Paths[0], "file: shortcut and the Opera launcher"); Equal(n + 2, settings.Apps.Count, "Opera is added");
            p.AddExe(Path.GetDirectoryName(d) + "\\Opera\\launcher.exe"); Equal(n + 2, settings.Apps.Count, "Opera is not added twice");
            var ms = Discovery.DesktopApp("Opera", Path.GetDirectoryName(d) + "\\Opera\\launcher.exe"); Equal(true, ms.App.Covers(ms.Exe), "the found Opera matches the listed one");
            p.W.UpdateLayout(); Wait(100);
            var os = First<Button>((DependencyObject)p.W.FindName("AppList"), b => System.Windows.Automation.AutomationProperties.GetName(b).IndexOf("opera", StringComparison.OrdinalIgnoreCase) >= 0);
            os.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, os));
            var box = First<CheckBox>((DependencyObject)p.W.FindName("AppList"), c => System.Windows.Automation.AutomationProperties.GetName(c) == "Brave");
            box.IsChecked = false; Equal(false, settings.Apps.First(u => u.Name == "Brave").Enabled, "Brave turns off when unselected"); box.IsChecked = true;
            var remove = First<Button>((DependencyObject)p.W.FindName("AppList"), b => System.Windows.Automation.AutomationProperties.GetName(b) == Language.Text("removeName", "Sample"));
            remove.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, remove)); Equal(n, settings.Apps.Count, "the remove button removes");
            Equal(true, settings.Apps.All(u => u.Name != "Sample"), "the right row was removed");
            var brave = settings.Apps.First(u => u.Name == "Brave");
            var find = (ItemsControl)p.W.FindName("FoundList"); int foundCount = find.Items.Count; Equal(true, foundCount > 0, "the apps on this computer are listed (" + foundCount + ")");
            Equal(false, find.Items.Cast<AppRow>().Any(s => s.Name == "Brave" || s.Name == "Discord"), "selected apps are not repeated below");
            var first = (AppRow)find.Items[0]; first.Enabled = true;
            Equal(n + 1, settings.Apps.Count, "joins the list when selected"); Equal(foundCount - 1, find.Items.Count, "leaves the lower list"); Equal(true, settings.Apps.Last().Enabled, "is added switched on");
            Wait(400); Equal(first.Name, System.Windows.Automation.AutomationProperties.GetName((DependencyObject)System.Windows.Input.FocusManager.GetFocusedElement(p.W)), "focus moves with the row");
            first.Enabled = false; Equal(n + 1, settings.Apps.Count, "stays in the list when unselected");
            remove = First<Button>((DependencyObject)p.W.FindName("AppList"), b => System.Windows.Automation.AutomationProperties.GetName(b) == Language.Text("removeName", first.Name));
            remove.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, remove));
            Equal(n, settings.Apps.Count, "is removed from the list"); Equal(foundCount, find.Items.Count, "goes back to the lower list");
            var search = (TextBox)p.W.FindName("Search"); Equal(true, MainWindow.MatchesSearch("Instagram", "instagram") && MainWindow.MatchesSearch("I\u015F\u0131k", "\u0131\u015F\u0131k") && !MainWindow.MatchesSearch("Steam", "insta"), "search handles the dotless i"); search.Text = "zzzz"; Equal(0, find.Items.Count, "search hides what does not match"); Equal(true, ((TextBlock)p.W.FindName("FoundEmpty")).Text.Contains("zzzz"), "an empty search is explained"); search.Text = "";
            Equal(foundCount, find.Items.Count, "the list returns when the search is cleared");
            p.ShowUsed(brave.Copy()); Equal(false, ((ItemsControl)p.W.FindName("AppList")).Items.Cast<AppRow>().Any(s => s.Connected), "no crossing is shown while off");
            p.ShowStatus(true); p.ShowUsed(brave.Copy()); Wait(550); Capture(p.W, a[0] + "\\3-crossing.png"); Wait(900); Capture(p.W, a[0] + "\\4-on.png");
            Theme.Apply(p.W, !Theme.IsDark(null)); Capture(p.W, a[0] + "\\5-other-theme.png"); Theme.Apply(p.W, Theme.IsDark(null));
            p.W.Width = 476; p.W.Height = 480; Capture(p.W, a[0] + "\\6-small.png");
            var mainSwitch = (CheckBox)p.W.FindName("MainSwitch"); mainSwitch.IsChecked = true; mainSwitch.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, mainSwitch));
            Equal(Language.Text("fileBlocked", "WinDivert64.sys"), ((TextBlock)p.W.FindName("ErrorText")).Text, "antivirus is named when the driver cannot be reached"); Equal(false, mainSwitch.IsChecked, "the switch turns off on an error");
            p.W.Close(); Directory.Delete(Path.GetDirectoryName(d), true);
            SupportTest(a[0]);
            Console.WriteLine(failures == 0 ? "ALL PASSED" : failures + " TESTS FAILED"); return failures;
        }
    }
}
