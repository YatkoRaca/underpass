// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using Microsoft.Win32;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
[assembly: AssemblyTitle("Underpass")]
[assembly: AssemblyProduct("Underpass")]
[assembly: AssemblyCompany("YatkoRaca")]
[assembly: AssemblyCopyright("Copyright © 2026-2027 YatkoRaca. May not be sold or redistributed in modified form.")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace Underpass
{
    static class Program
    {
        [STAThread]
        static void Main(string[] a)
        {
            AppDomain.CurrentDomain.UnhandledException += (g, e) => Crashed(e.ExceptionObject as Exception);
            if (!HasDotNet())
            {
                MessageBox.Show(Language.Text("dotNetRequired") + "\n\nhttps://dotnet.microsoft.com/download/dotnet-framework/net48", "Underpass", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (Startup.IsAdmin()) { Startup.Hold(); RunApp(Array.IndexOf(a, Startup.LogonArg) >= 0); return; }
            if (Array.IndexOf(a, Startup.LogonArg) >= 0) return;
            if (Startup.ShowRunning()) return;
            if (Array.IndexOf(a, Startup.ElevatedArg) >= 0) MessageBox.Show(Language.Text("adminRequired"), "Underpass", MessageBoxButton.OK, MessageBoxImage.Warning);
            else Startup.Elevate();
        }

        static bool HasDotNet()
        {
            using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full"))
                return k != null && k.GetValue("Release") is int && (int)k.GetValue("Release") >= 528040;
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        static void RunApp(bool silent)
        {
            bool isFirst;
            using (var one = new EventWaitHandle(false, EventResetMode.AutoReset, Startup.ShowEvent, out isFirst, Startup.ShowEventSecurity()))
            {
                if (!isFirst) { if (!silent) one.Set(); return; }
                var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
                var p = new MainWindow(Settings.Read(), a => a.Write());
                app.MainWindow = p.W; window = p;
                app.SessionEnding += delegate { p.Release(); };
                app.DispatcherUnhandledException += (g, e) => { e.Handled = true; Crashed(e.Exception); };
                ThreadPool.RegisterWaitForSingleObject(one, delegate { app.Dispatcher.BeginInvoke(new Action(p.BringToFront)); }, null, Timeout.Infinite, false);
                app.Startup += delegate { p.Begin(silent); };
                app.Run();
                Log.Close("Underpass closed");
            }
        }

        static MainWindow window;
        static int crashes;

        static void Crashed(Exception e)
        {
            if (Interlocked.Exchange(ref crashes, 1) == 1)
            {
                if (window == null || !window.W.Dispatcher.CheckAccess()) Thread.Sleep(Timeout.Infinite);
                return;
            }
            Log.Crashed(e);
            try { CleanUp(); } catch (Exception h) { Log.Error("closing", h); }
            string detail = e == null ? "" : "\n\n" + Log.Redact(e.GetType().Name + ": " + e.Message + " @ " + ((e.StackTrace ?? "").Split('\n')[0]).Trim());
            MessageBox.Show(Language.Text("unexpectedError") + detail, "Underpass " + Assembly.GetExecutingAssembly().GetName().Version.ToString(3), MessageBoxButton.OK, MessageBoxImage.Error);
            Log.Close("crash");
            Environment.Exit(1);
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        static void CleanUp()
        {
            if (window == null) return;
            var d = window.W.Dispatcher;
            Action collect = () => { window.Release(); window.W.IsEnabled = false; };
            if (d.CheckAccess()) collect();
            else d.Invoke(collect, System.Windows.Threading.DispatcherPriority.Send, CancellationToken.None, TimeSpan.FromSeconds(10));
        }
    }
}
