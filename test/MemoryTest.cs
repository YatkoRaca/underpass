// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Underpass
{
    static class MemoryTest
    {
        static void Wait(int ms)
        {
            var c = new System.Windows.Threading.DispatcherFrame(); var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) };
            t.Tick += delegate { t.Stop(); c.Continue = false; }; t.Start(); System.Windows.Threading.Dispatcher.PushFrame(c);
        }
        static void Report(string title, int durationMs = 3000)
        {
            using (var p = Process.GetCurrentProcess())
            using (var s = new PerformanceCounter("Process", "Working Set - Private", p.ProcessName))
            {
                var before = p.TotalProcessorTime; var elapsed = Stopwatch.StartNew(); Wait(durationMs); p.Refresh();
                Console.WriteLine("{0,-34} Task Manager {1,5:0.0} MB   total {2,4:0} MB   private {3,4:0} MB   .NET {4,4:0.0} MB   CPU {5:0.0}% (one core)", title, s.NextValue() / 1048576, p.WorkingSet64 / 1048576.0, p.PrivateMemorySize64 / 1048576.0, GC.GetTotalMemory(false) / 1048576.0, (p.TotalProcessorTime - before).TotalMilliseconds * 100 / elapsed.ElapsedMilliseconds);
            }
        }

        [STAThread]
        static void Main(string[] a)
        {
            var settings = Settings.Defaults(); settings.Language = "en";
            var p = new MainWindow(settings, x => { }, Donation.Parse("{\"Page\":\"https://example.test/\"}"));
            p.W.Show(); p.W.Activate();
            p.ShowFound(Discovery.Scan());
            foreach (AppRow s in ((System.Windows.Controls.ItemsControl)p.W.FindName("FoundList")).Items) if (s.IconName != null) s.Icon = Discovery.GetIcon(s.IconName, 64);
            p.ShowStatus(true); Wait(2500); Report("on, in front: " + p.W.IsActive);
            p.ShowUsed(settings.Apps[0].Copy()); p.ShowUsed(settings.Apps[1].Copy()); Report("while passing the gate");
            Wait(1000); settings.LastSupport = null; p.DailySupport(DateTime.Now); Report("while the support screen opens"); Report("while the support screen is open", 7000); ((System.Windows.Controls.Button)p.W.FindName("DonationContinue")).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Wait(1000);
            p.W.WindowState = WindowState.Minimized; Wait(2500); Report("minimized");
            p.W.WindowState = WindowState.Normal; Wait(500); p.W.Hide(); Wait(2500); Report("in the tray"); Wait(5000); Report("in the tray, 15 s average", 15000);
            var open = Stopwatch.StartNew(); p.W.Show(); p.W.Activate(); Wait(1); Console.WriteLine("reopening " + open.ElapsedMilliseconds + " ms"); Wait(1500); Report("open again");
            Environment.Exit(0);
        }
    }
}
