// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Underpass
{
    static class LiveTest
    {
        static readonly StringBuilder report = new StringBuilder();
        static void Report(string s) { report.AppendLine(s); Console.WriteLine(s); }
        static readonly string[] sites = { "discord.com", "gateway.discord.gg", "cdn.discordapp.com", "updates.discord.com", "www.roblox.com" };

        static string Execute(string exe, string arg)
        {
            var b = new ProcessStartInfo(exe, arg) { UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true };
            using (var p = Process.Start(b)) { string s = p.StandardOutput.ReadToEnd(); p.WaitForExit(); return s.Trim(); }
        }
        static bool Connect(string exe, string site)
        {
            string s = Execute(exe, "-s -o NUL -m 8 -w \"%{http_code} %{ssl_verify_result} %{exitcode}\" https://" + site + "/");
            return s.EndsWith(" 0 0") && !s.StartsWith("000");
        }
        static void Try(string title, string exe, int repeat)
        {
            var handlers = sites.Select(s => Task.Run(() => s + " " + Enumerable.Range(0, repeat).Count(i => Connect(exe, s)) + "/" + repeat)).ToArray();
            Report(title + ": " + string.Join(", ", handlers.Select(t => t.Result)));
        }
        static string Measure()
        {
            var l = new List<long>();
            using (var p = new Ping()) for (int i = 0; i < 40; i++) { var r = p.Send("1.1.1.1", 1000); if (r.Status == IPStatus.Success) l.Add(r.RoundtripTime); System.Threading.Thread.Sleep(50); }
            l.Sort();
            return l.Count == 0 ? "no reply" : "median " + l[l.Count / 2] + " ms, average " + l.Average().ToString("0.0") + " ms, lost " + (40 - l.Count);
        }
        static string TlsTime(string exe)
        {
            var l = Enumerable.Range(0, 15).Select(i => double.Parse(Execute(exe, "-s -o NUL -m 8 -w \"%{time_appconnect}\" https://example.com/"), System.Globalization.CultureInfo.InvariantCulture) * 1000).OrderBy(x => x).ToArray();
            return "median " + l[7].ToString("0") + " ms";
        }

        static int Command(Engine engine, string folder, string[] a)
        {
            string lastCommand = null, reply = a[1] + ".reply"; var elapsed = Stopwatch.StartNew();
            try
            {
                engine.Start(folder);
                while (elapsed.Elapsed.TotalSeconds < 80)
                {
                    string s = null;
                    try { s = File.ReadAllText(a[1]).Trim(); } catch (IOException) { }
                    if (s == "finish") break;
                    if (s != null && s != lastCommand)
                    {
                        lastCommand = s;
                        engine.SetApps(s.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries).Select(App.FromExe));
                        File.WriteAllText(reply, s);
                    }
                    System.Threading.Thread.Sleep(50);
                }
            }
            catch (Exception e) { File.WriteAllText(reply, "ERROR " + e); }
            finally { engine.Stop(); File.WriteAllText(reply, "done"); }
            return 0;
        }

        static int Main(string[] a)
        {
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            var engine = new Engine();
            if (a[0] == "command") return Command(engine, folder, a);
            try
            {
                string curl = Path.Combine(Environment.SystemDirectory, "curl.exe"), outside = Path.Combine(folder, "outside.exe");
                File.Copy(curl, outside, true);
                var selected = App.FromExe(curl); var node = App.FromExe(a[1]);
                int events = 0; var names = new HashSet<string>();
                engine.Used += u => { lock (names) { events++; names.Add(u.Name); } };
                engine.StoppedUnexpectedly += s => Report("UNEXPECTED: " + s);

                Report("ping off           : " + Measure());
                Report("TLS off            : " + TlsTime(outside));
                string normal = "\"" + a[2] + "\" --normal";
                Report("large packet off   : " + Execute(a[1], normal));
                engine.SetApps(new[] { selected }); engine.Start(folder);
                Report("large packet on, node not listed : " + Execute(a[1], normal));
                engine.Stop();
                Try("1 off     selected ", curl, 1);
                engine.SetApps(new[] { selected, node }); engine.Start(folder);
                Report("ping on            : " + Measure());
                Report("TLS on, unselected : " + TlsTime(outside));
                Try("2 on      selected ", curl, 5);
                Report("3 on      large ClientHello (node): " + Execute(a[1], "\"" + a[2] + "\""));
                Report("large packet on, node listed : " + Execute(a[1], normal));
                Report("Discord setup address: " + Execute(curl, "-sIL -o NUL -m 15 -w \"%{http_code} %{size_header} %{url_effective}\" \"https://discord.com/api/downloads/distributions/app/installers/latest?channel=stable&platform=win&arch=x64\""));
                int before = events;
                Try("4 on      not listed", outside, 1);
                Report("  actions for the unlisted app: " + (events - before));
                engine.SetApps(new App[0]);
                Try("5 removed from list", curl, 1);
                engine.SetApps(new[] { selected });
                Try("6 added again     ", curl, 1);
                engine.Stop();
                Try("7 off     selected", curl, 1);
                engine.Start(folder); Try("8 on again        ", curl, 1); engine.Stop();
                engine.Start(folder);
                string tail = "-s -o NUL -m 8 -w \"%{http_code} %{remote_ip} %{exitcode}\" --resolve \"discord.com:443:[2606:4700:4700::1111],162.159.135.232\" https://discord.com/";
                for (int i = 1; i < 5; i++) Report("9 IPv6 selected " + i + ": " + Execute(curl, tail));
                Report("  not listed: " + Execute(outside, tail)); engine.Stop();
                Report("events: " + string.Join(" ", names));
                Report("example.com while off: " + Connect(curl, "example.com"));
            }
            catch (Exception e) { Report("ERROR " + e); }
            finally { engine.Stop(); Execute("sc.exe", "stop WinDivert"); File.WriteAllText(a[0], report.ToString()); }
            return 0;
        }
    }
}
