// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace Underpass
{
    static class UnitTest
    {
        static int failures;
        static void Equal(object expected, object incoming, string name)
        {
            bool ok = Equals(expected, incoming);
            if (!ok) failures++;
            Console.WriteLine((ok ? "passed " : "FAILED ") + name + (ok ? "" : "  expected=" + expected + " actual=" + incoming));
        }

        static byte[] Reply(string name, byte[] ip)
        {
            var m = new List<byte> { 0x12, 0x34, 0x81, 0x80, 0, 1, 0, 1, 0, 0, 0, 0 };
            foreach (string e in name.Split('.')) { m.Add((byte)e.Length); m.AddRange(Encoding.ASCII.GetBytes(e)); }
            byte recordType = (byte)(ip.Length == 4 ? 1 : 28);
            m.AddRange(new byte[] { 0, 0, recordType, 0, 1, 0xC0, 0x0C, 0, recordType, 0, 1, 0, 0, 0, 60, 0, (byte)ip.Length });
            m.AddRange(ip);
            return m.ToArray();
        }

        static byte[] ClientHello(bool tls13)
        {
            var u = new List<byte> { 0, 0, 0, 10, 0, 8, 0, 0, 5 }; u.AddRange(Encoding.ASCII.GetBytes("a.com"));
            if (tls13) u.AddRange(new byte[] { 0, 43, 0, 5, 4, 3, 4, 3, 3 });
            var g = new List<byte> { 3, 3 }; g.AddRange(new byte[32]); g.AddRange(new byte[] { 0, 0, 2, 0x13, 1, 1, 0, 0, (byte)u.Count }); g.AddRange(u);
            var m = new List<byte> { 0x16, 3, 1, 0, (byte)(g.Count + 4), 1, 0, 0, (byte)g.Count }; m.AddRange(g);
            return m.ToArray();
        }

        static byte[] TcpPacket(bool v6, byte[] data, uint sequence)
        {
            int ip = v6 ? 40 : 20;
            var p = new byte[ip + 20 + data.Length];
            if (v6) { p[0] = 0x60; p[6] = 6; Packet.Write16(p, 4, 20 + data.Length); }
            else { p[0] = 0x45; p[9] = 6; Packet.Write16(p, 2, p.Length); p[4] = p[5] = 0xFF; }
            Packet.Write16(p, ip, 50000); Packet.Write16(p, ip + 2, 443);
            for (int i = 0; i < 4; i++) p[ip + 4 + i] = (byte)(sequence >> (24 - 8 * i));
            p[ip + 12] = 0x50; p[ip + 13] = 0x18;
            Buffer.BlockCopy(data, 0, p, ip + 20, data.Length);
            return p;
        }

        static void SplitTest(bool v6, int length, int expectedCount, uint sequence)
        {
            var data = new byte[length]; new Random(1).NextBytes(data);
            byte[] p = TcpPacket(v6, data, sequence);
            string name = (v6 ? "v6 " : "v4 ") + length + ": ";
            int ip = Packet.IpLength(p, p.Length, 6), dataStart = Packet.TcpData(p, p.Length, ip);
            var segments = Packet.Split(p, p.Length, ip, dataStart);
            var total = new List<byte>(); uint delay = sequence; bool sorted = true, sizes = true, psh = true;
            for (int i = 0; i < segments.Count; i++)
            {
                byte[] y = segments[i];
                uint s = ((uint)y[ip + 4] << 24) | ((uint)y[ip + 5] << 16) | ((uint)y[ip + 6] << 8) | y[ip + 7];
                sorted &= s == delay; delay = unchecked(delay + (uint)(y.Length - dataStart));
                sizes &= v6 ? Packet.Read16(y, 4) == y.Length - 40 : Packet.Read16(y, 2) == y.Length;
                psh &= ((y[ip + 13] & 8) != 0) == (i == segments.Count - 1);
                for (int k = dataStart; k < y.Length; k++) total.Add(y[k]);
            }
            Equal(expectedCount, segments.Count, name + "segment count");
            Equal(1, segments[0].Length - dataStart, name + "first segment is 1 byte");
            Equal(true, sorted && sizes && psh, name + "sequence number, length, PSH");
            Equal(Convert.ToBase64String(data), Convert.ToBase64String(total.ToArray()), name + "same data when joined");
        }

        static void CutTest(byte[] startup)
        {
            const System.Reflection.BindingFlags G = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            foreach (bool v6 in new[] { false, true })
            {
                string name = v6 ? "v6 " : "v4 "; int b = v6 ? 40 : 20, data = b + 20;
                var m = new Engine(); byte[] p = TcpPacket(v6, startup, 1000), rst = Packet.Reset(p, b, true, Packet.Read32(p, b + 8), 6), late = Packet.Reset(p, b, true, Packet.Read32(p, b + 8) + 300, 6);
                Equal(b + 20 + " True " + (v6 ? 20 : 40) + " True True 6", rst.Length + " " + (Packet.IpLength(rst, rst.Length, 6) == b) + " " + Packet.Read16(rst, v6 ? 4 : 2) + " " + (Engine.ConnectionId(p, b, true) == Engine.ConnectionId(rst, b, false)) + " " + (Packet.Read32(rst, b + 4) == Packet.Read32(p, b + 8)) + " " + Packet.Read32(rst, b + 8), name + "reset packet goes back to the same connection");
                Func<string, object[], object> call = (y, a) => typeof(Engine).GetMethod(y, G).Invoke(m, a);
                Func<bool> nameOf = () => (bool)call("IsNameCut", new object[] { TcpPacket(false, startup, 1), 40, 40 + startup.Length });
                Func<string, int> count = f => (int)((dynamic)typeof(Engine).GetField(f, G).GetValue(m)).Count;
                call("OnReply", new object[] { IntPtr.Zero, rst, rst.Length, null }); Equal("False 0", nameOf() + " " + count("cutNames"), name + "a cut on a connection we did not touch is not counted");
                call("LeaveAlone", new object[] { p, p.Length, b, data, new App() }); Equal(false, nameOf(), name + "a hello that is not cut is not treated as blocked");
                call("OnReply", new object[] { IntPtr.Zero, late, late.Length, null }); Equal("False 0 0", nameOf() + " " + count("cutAddresses6") + " " + count("cutAddresses"), name + "a close after the server replied is not treated as blocked");
                call("LeaveAlone", new object[] { p, p.Length, b, data, new App() });
                call("OnReply", new object[] { IntPtr.Zero, rst, rst.Length, null }); Equal("1 " + (v6 ? "1 0" : "0 1") + " True", count("cutNames") + " " + count("cutAddresses6") + " " + count("cutAddresses") + " " + nameOf(), name + "the address and name of a cut hello are learned");
                int seenCount = 0; m.Seen += u => Interlocked.Increment(ref seenCount); typeof(Engine).GetField("running", G).SetValue(m, true);
                var sampleApp = new App(); call("LeaveAlone", new object[] { p, p.Length, b, data, sampleApp }); call("OnReply", new object[] { IntPtr.Zero, rst, rst.Length, null }); Thread.Sleep(2800); int trimmed = seenCount;
                for (int i = 0; i < 3; i++) call("LeaveAlone", new object[] { p, p.Length, b, data, sampleApp }); Thread.Sleep(2800);
                Equal("0 1", trimmed + " " + seenCount, name + "success is reported only when not cut, and only once");
            }
        }

        static void QuicTest()
        {
            const System.Reflection.BindingFlags G = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            uint me = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
            foreach (bool v6 in new[] { false, true })
                using (var s = new System.Net.Sockets.UdpClient(0, v6 ? System.Net.Sockets.AddressFamily.InterNetworkV6 : System.Net.Sockets.AddressFamily.InterNetwork))
                {
                    int port = ((IPEndPoint)s.Client.LocalEndPoint).Port, b = v6 ? 40 : 20; string name = v6 ? "v6 " : "v4 ";
                    Equal(me, Native.UdpOwner(port, v6), name + "the owner of a UDP port is found");
                    var p = new byte[b + 8 + 1200]; p[0] = (byte)(v6 ? 0x60 : 0x45); p[v6 ? 6 : 9] = 17; p[b] = (byte)(port >> 8); p[b + 1] = (byte)port; p[b + 2] = 1; p[b + 3] = 0xBB; p[b + 8] = 0xC0;
                    if (!v6) { p[16] = 9; p[17] = 9; p[18] = 9; p[19] = 9; }
                    var m = new Engine(); int seenCount = 0; m.Seen += u => seenCount++; typeof(Engine).GetField("running", G).SetValue(m, true);
                    Func<bool> send = () => (bool)typeof(Engine).GetMethod("OnQuic", G).Invoke(m, new object[] { IntPtr.Zero, p, p.Length, null });
                    var list = (System.Reflection.FieldInfo)typeof(Engine).GetField("apps", G);
                    Equal("False 0", send() + " " + seenCount, name + "QUIC of an unselected app is not reported");
                    list.SetValue(m, new[] { App.FromExe(System.Reflection.Assembly.GetExecutingAssembly().Location) });
                    Equal("False False 1", send() + " " + send() + " " + seenCount, name + "an app using QUIC is seen, reported once, and its traffic passes");
                    if (v6) continue;
                    ((System.Collections.Generic.HashSet<uint>)typeof(Engine).GetField("addresses", G).GetValue(m)).Add(0x09090909); Equal(true, send(), "QUIC to a blocked site stays closed");
                }
        }

        static int Main()
        {
            SplitTest(false, 517, 2, 100); SplitTest(true, 517, 2, 100);
            SplitTest(false, 1460, 3, 0xFFFFFFFF);
            SplitTest(false, 1900, 3, 0xFFFFFFF0);
            Equal(-1, Packet.IpLength(new byte[10], 10, 6), "a short packet is rejected");
            Equal(-1, Packet.TcpData(new byte[40], 40, 20), "a broken TCP header is rejected");
            byte[] old = ClientHello(false), added = ClientHello(true);
            Equal("a.com True a.com False", Packet.SiteName(old, 0, old.Length) + " " + Packet.IsOldTls(old, 0, old.Length) + " " + Packet.SiteName(added, 0, added.Length) + " " + Packet.IsOldTls(added, 0, added.Length), "TLS 1.2 and 1.3 are told apart");
            byte[] original = TcpPacket(false, old, 1000), decoy = Packet.Decoy(original, 20, 40, 10);
            Equal("www.w3.org 10 True True", Packet.SiteName(decoy, 40, decoy.Length) + " " + decoy[8] + " " + (Packet.Read16(decoy, 2) == decoy.Length) + " " + (Packet.Read32(decoy, 24) == Packet.Read32(original, 24)), "the decoy has a short TTL and the same connection");
            Equal("19 12 1", Packet.Distance(45) + " " + Packet.Distance(116) + " " + Packet.Distance(254), "distance");
            Equal(false, Packet.IsOldTls(added, 0, added.Length - 5), "a partial ClientHello is not treated as old TLS");
            Equal(null, Packet.SiteName(new byte[60], 0, 60), "a broken ClientHello does not crash");

            CutTest(old); QuicTest();
            Func<string, IPAddress[]> ad4 = x => x.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(IPAddress.Parse).ToArray();
            Func<string, string, string, string> common = (x, y, z) => string.Join(" ", Dns.CommonAddresses(ad4(x), ad4(y), ad4(z)));
            Equal("203.0.113.9 2a01::5", common("203.0.113.9 2a01::5", "2a01::5 203.0.113.9", "93.184.216.34"), "the common address of two blocked sites is the block page");
            Equal("|||", common("162.159.128.233", "128.116.44.3", "93.184.216.34") + "|" + common("203.0.113.9", "203.0.113.9", "203.0.113.9") + "|" + Dns.LearnBlockAddresses(x => new IPAddress[0]) + "|" +
                string.Join("", new[] { "0.0.0.0", "127.0.0.1", "10.0.0.1", "192.168.1.1", "172.20.0.1", "169.254.1.1", "100.64.0.1", "::1", "fe80::1", "fd00::1" }.Select(x => common(x, x, "93.184.216.34"))), "a real address, a login page, no connection and a home address are not treated as a block");
            byte[] other = Reply("discord.com", IPAddress.Parse("203.0.113.9").GetAddressBytes()); bool before = Dns.IsFake(other);
            Func<string, IPAddress[]> fakeAsk = x => ad4(x == "example.com" ? "93.184.216.34" : "203.0.113.9");
            Equal("False True True False", before + " " + Dns.LearnBlockAddresses(fakeAsk) + " " + Dns.IsFake(other) + " " + Dns.LearnBlockAddresses(fakeAsk), "the block address of another provider is learned");

            byte[] v4 = IPAddress.Parse("195.175.254.2").GetAddressBytes(), v6 = IPAddress.Parse("2a01:358:4014:a00::3").GetAddressBytes();
            Equal(true, Dns.IsFake(Reply("discord.com", v4)), "a fake IPv4 answer is recognized");
            Equal(true, Dns.IsFake(Reply("discord.com", v6)), "a fake IPv6 answer is recognized");
            Equal(false, Dns.IsFake(Reply("discord.com", new byte[] { 162, 159, 128, 233 })), "a real answer is left alone");
            byte[] complete = Reply("discord.com", v4); bool crashes = false;
            var rnd = new Random(7);
            try
            {
                for (int n = 0; n <= complete.Length; n++) { var k = new byte[n]; Buffer.BlockCopy(complete, 0, k, 0, n); Dns.IsFake(k); }
                for (int i = 0; i < 200000; i++) { var k = (byte[])complete.Clone(); for (int j = 0; j < 3; j++) k[rnd.Next(k.Length)] = (byte)rnd.Next(256); Dns.IsFake(k); }
            }
            catch (Exception e) { crashes = true; Console.WriteLine(e); }
            Equal(false, crashes, "broken DNS answers do not crash (200 thousand tries)");

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            byte[] d = Dns.AskTrusted(complete);
            Equal(true, d != null && d[0] == 0x12 && d[1] == 0x34 && !Dns.IsFake(d) && Packet.Read16(d, 6) > 0, "encrypted DNS returns the real address (" + sw.ElapsedMilliseconds + " ms)");
            d = Dns.AskTrusted(Reply("discord.com", v6));
            Equal(true, d != null && d[0] == 0x12 && Packet.Read16(d, 6) == 0 && Dns.QuestionName(d) == "discord.com", "an IPv6 question gets an empty answer");
            Equal("discord.com", Dns.QuestionName(Reply("DisCord.com", v4)), "question name");
            byte[] packet = TcpPacket(false, new byte[] { 1, 2, 3 }, 100); packet[12] = 10; packet[16] = 20;
            byte[] closing = Packet.Reset(packet, 20, true, 7, 103);
            Equal("20 10 443 50000 7 103", closing[12] + " " + closing[16] + " " + Packet.Read16(closing, 20) + " " + Packet.Read16(closing, 22) + " " + Packet.Read32(closing, 24) + " " + Packet.Read32(closing, 28), "the reset packet goes back to the program");

            var disc = Settings.Defaults().Apps[0]; string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Equal(true, disc.Covers(local + @"\discord\app-1.0.9\Discord.exe"), "Discord folder");
            Equal(false, disc.Covers(local + @"\DiscordFake\x.exe"), "a folder with a similar name is not covered");
            Equal(true, disc.Covers(@"D:\Incoming\DiscordSetup (1).exe"), "downloaded setup file");
            var gameApp = App.FromExe(@"C:\Game\app-1.0.9\game.exe");
            Equal(@"C:\Game\app-*\game.exe", gameApp.Paths[0], "a versioned folder becomes *");
            Equal("True False False", gameApp.Covers(@"C:\Game\app-2.0\game.exe") + " " + gameApp.Covers(@"C:\Game\app-2.0\other.exe") + " " + gameApp.Covers(@"C:\Game\app-2.0\sub\game.exe"), "an update is recognized, neighboring programs are not covered");
            Equal(@"C:\Incoming\*\tool.exe", App.FromExe(@"C:\Incoming\1.2-tool\tool.exe").Paths[0], "numbered folder");
            Equal(true, App.IsBroadFolder(local + "\\Programs") && App.IsBroadFolder(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads"), "Programs and Downloads are rejected");
            Equal(@"C:\Game\game.exe", App.FromExe(@"C:\Game\game.exe").Paths[0], "a plain exe is added by itself");
            Equal(true, App.IsBroadFolder(@"C:\") && App.IsBroadFolder(@"C:\Program Files") && App.IsBroadFolder(@"C:\Users") && App.IsBroadFolder(@"C:\Windows\System32"), "very broad folders are rejected");
            Equal(false, App.IsBroadFolder(@"C:\Program Files\Game"), "a normal folder is accepted");
            Equal(true, App.IsBroadFolder(@"C:\Program Files\WindowsApps"), "the whole WindowsApps folder is rejected");
            var storeApp = Discovery.StoreApp("WhatsApp", "5319275A.WhatsAppDesktop_cv1g1gvanyjgm!App", @"C:\Program Files\WindowsApps\5319275A.WhatsAppDesktop_2.2649.103.0_x64__cv1g1gvanyjgm").App;
            Equal(@"C:\Program Files\WindowsApps\5319275A.WhatsAppDesktop_*_cv1g1gvanyjgm\", storeApp.Paths[0], "a Store app is stored without its version");
            Equal(true, storeApp.Covers(@"C:\Program Files\WindowsApps\5319275A.WhatsAppDesktop_3.1.0.0_x64__cv1g1gvanyjgm\sub\WhatsApp.exe"), "still recognized after a Store update");
            Equal(false, storeApp.Covers(@"C:\Program Files\WindowsApps\Other_1.0.0.0_x64__cv1g1gvanyjgm\WhatsApp.exe") || storeApp.Covers(@"D:\C:\Program Files\WindowsApps\5319275A.WhatsAppDesktop_1_cv1g1gvanyjgm\a.exe"), "another package is not covered");
            Equal(null, Discovery.StoreApp("Calculator", "Microsoft.WindowsCalculator_8wekyb3d8bbwe!App", @"C:\Program Files\WindowsApps\Microsoft.WindowsCalculator_11.0.0.0_x64__8wekyb3d8bbwe"), "Windows tools are not listed");
            foreach (string h in new[] { "https://nodejs.org/", "steam://rungameid/1", Environment.SystemDirectory + "\\cmd.exe", @"C:\none\none.exe", null }) Equal(null, Discovery.DesktopApp("x", h), "not listed: " + (h ?? "empty"));
            var discoveryTime = System.Diagnostics.Stopwatch.StartNew(); var foundList = new System.Collections.Generic.List<FoundApp>(); var thread = new System.Threading.Thread(() => foundList = Discovery.Scan()); thread.SetApartmentState(System.Threading.ApartmentState.STA); thread.Start(); thread.Join();
            Console.WriteLine("       found " + foundList.Count + " apps, " + discoveryTime.ElapsedMilliseconds + " ms"); foreach (var x in foundList) Console.WriteLine("         " + x.App.Name + "  ->  " + x.App.Paths[0]);
            foreach (var u in Settings.Defaults().Apps) Console.WriteLine("       list: " + (u.Enabled ? "[x] " : "[ ] ") + u.Name + "  " + u.Paths[0]);

            var a = Settings.Defaults(); a.Apps.Add(App.FromFolder(@"C:\Games\Łódź Ñ")); a.IsOn = false;
            var b = Settings.Parse(a.ToJson());
            Equal("False " + a.Apps.Count + @" C:\Games\Łódź Ñ\", b.IsOn + " " + b.Apps.Count + " " + b.Apps[b.Apps.Count - 1].Paths[0], "save / read settings");
            foreach (string broken in new[] { "{broken", "", null, "[]", "{}", "5" }) Equal(null, Settings.Parse(broken), "broken settings: " + (broken ?? "empty"));
            Equal(1, Settings.Parse("{\"Apps\":[null,{\"Name\":\"\"},{\"Name\":\"x\",\"Paths\":[\"C:\\\\*\\\\*\\\\*\\\\*a.exe\"]},{\"Name\":\"y\",\"Paths\":[\"C:\\\\y.exe\"]}]}").Apps.Count, "broken entries and entries with many wildcards are dropped");
            var stm = App.FromExe(@"C:\Program Files (x86)\Steam\steam.exe");
            Equal(true, stm.Covers(@"C:\Program Files (x86)\Steam\bin\cef\cef.win64\steamwebhelper.exe") && !stm.Covers(@"C:\Program Files (x86)\Steam\steamapps\common\Game\game.exe"), "Steam's own browser is covered, its games are not");
            Equal(true, disc.Covers(@"C:\Users\someone\AppData\Local\Discord\app-1.0.1\Discord.exe"), "Discord is recognized in another account too");
            Func<byte, byte, byte, bool, byte[]> dnsp = (query, port, no, outgoing) => { var q = new byte[40]; q[0] = 0x45; q[9] = 17; int k = outgoing ? 16 : 12; q[k] = 8; q[k + 3] = query; q[outgoing ? 21 : 23] = port; q[outgoing ? 23 : 21] = 53; q[29] = no; return q; };
            string queryKey = Engine.QueryKey(dnsp(1, 7, 9, true), 40, true);
            Equal(queryKey, Engine.QueryKey(dnsp(1, 7, 9, false), 40, false), "a DNS answer matches its question");
            Equal(false, new[] { dnsp(2, 7, 9, false), dnsp(1, 8, 9, false), dnsp(1, 7, 8, false) }.Any(q => Engine.QueryKey(q, 40, false) == queryKey), "an unasked DNS answer does not match");
            var tor = new[] { new App { Name = "T", Paths = { @"C:\X\T\t.exe" } }, new App { Name = "Steam", Paths = { @"C:\X\Steam\steam.exe" } }, new App { Name = "Y", Paths = { @"C:\Games\Racer\Racer.exe" } }, new App { Name = "G", Paths = { @"C:\GOG Galaxy\GalaxyClient.exe" } } };
            Func<string, string, bool> startedBy = (exe, start) => App.Find(tor, exe, () => start) != null;
            Equal(true, startedBy(@"C:\X\T\helper\helper.exe", @"C:\X\T\t.exe"), "the app's own helper is covered");
            Equal(false, startedBy(@"C:\X\T\helper\helper.exe", @"C:\Windows\explorer.exe") || startedBy(@"C:\X\other.exe", @"C:\X\T\t.exe") || startedBy(@"C:\X\T\a\b\c\d\e.exe", @"C:\X\T\t.exe"), "an exe started by another program, outside, or too deep is not covered");
            Equal(false, startedBy(@"C:\X\Steam\steamapps\game.exe", @"C:\X\Steam\steam.exe") || startedBy(@"D:\Game\game.exe", @"C:\X\Steam\steam.exe") || startedBy(@"C:\t\a.exe", null), "a game started by Steam is not covered");
            Equal("True False False False", startedBy(@"C:\Games\Racer\Racer\Binaries\Win64\Racer-Win64-Shipping.exe", @"C:\Games\Racer\Racer.exe") + " " + startedBy(@"C:\Games\Racer\a\b\c\d\x.exe", @"C:\Games\Racer\Racer.exe") + " " + startedBy(@"C:\GOG Galaxy\Games\Game\game.exe", @"C:\GOG Galaxy\GalaxyClient.exe") + " " + startedBy(@"C:\Games\Other\other.exe", @"C:\Games\Racer\Racer.exe"), "the game's real exe deeper down is covered, games of the store are not");
            string operaFolder = Path.Combine(Path.GetTempPath(), "up-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(operaFolder); File.WriteAllText(operaFolder + "\\opera.exe", ""); File.WriteAllText(operaFolder + "\\launcher.exe", "");
            Equal(operaFolder + "\\opera.exe", App.FromExe(operaFolder + "\\launcher.exe").Paths[0], "the Opera launcher is turned into the browser itself"); Directory.Delete(operaFolder, true);
            var epc = App.FromExe(@"C:\Program Files (x86)\Epic Games\Launcher\Portal\Binaries\Win64\EpicGamesLauncher.exe");
            Equal(true, epc.Covers(@"C:\Program Files (x86)\Epic Games\Launcher\Engine\Binaries\Win64\EpicWebHelper.exe") && !epc.Covers(@"C:\Program Files (x86)\Epic Games\Game\game.exe"), "Epic's helper is covered, its games are not");
            string setup = Path.Combine(Path.GetTempPath(), "up-" + Guid.NewGuid().ToString("N"), "Game"); Directory.CreateDirectory(setup + "\\Bin\\Win64"); File.WriteAllText(setup + "\\uninstall.exe", "");
            Equal(null, Discovery.Installed("Game", setup, null), "a folder with only an uninstaller is not an app"); File.WriteAllText(setup + "\\Bin\\Win64\\game.exe", "");
            var kb = Discovery.Installed("Game 1.2.3 (x64)", "\"" + setup + "\"", "\"" + setup + "\\Bin\\Win64\\game.exe\",0"); Equal("Game " + setup + "\\ False True", kb.App.Name + " " + kb.App.Paths[0] + " " + kb.App.Enabled + " " + (kb.Icon != null), "a Control Panel entry comes with its folder and starts off");
            Equal(@"Left 4 Dead 2", Discovery.Installed("Left 4 Dead 2", setup, "").App.Name, "a number in the name is kept");
            File.WriteAllText(setup + "\\Bin\\Win64\\GameInstaller.exe", "large file"); Equal(setup + "\\Bin\\Win64\\game.exe", Discovery.Installed("Game", setup, "").Icon, "an entry without an icon (Discord) gets its logo from its exe, not from the installer");
            int asked = 0, incoming = 0; var done = new System.Threading.ManualResetEvent(false); Discovery.Start(x => { }, (name, g) => { incoming++; done.Set(); }, () => ++asked == 1 ? new[] { setup + "\\none.exe" } : new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe") });
            done.WaitOne(20000); Equal("2 1", asked + " " + incoming, "a missing logo is asked for again a little later");
            string dfl = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"); Equal("True True", (Discovery.ExeIcon(dfl, 64) != null) + " " + (Discovery.ExeIcon(setup + "\\uninstall.exe", 64) == null), "a logo is also read straight from the exe, and a broken exe does not crash");
            Equal(true, Discovery.Same(kb, new FoundApp { App = App.FromExe(setup + "\\Bin\\Win64\\game.exe"), Exe = setup + "\\Bin\\Win64\\game.exe" }), "the same program is not listed twice");
            foreach (string location in new[] { "\\\\server\\share", "C:\\", @"C:\Program Files", @"C:\Windows\System32", "", null, "broken:|", @"C:\none-" + "such" }) Equal(null, Discovery.Installed("X", location, location), "unsuitable install location is dropped: " + location);
            foreach (string at in new[] { "Microsoft Visual C++ 2022 Redistributable (x64)", "NVIDIA Grafik S\u00FCr\u00FCc\u00FCs\u00FC 610", "Python 3.12", " ", null }) Equal(null, Discovery.Installed(at, setup, null), "not an app, dropped: " + at);
            Directory.Delete(Path.GetDirectoryName(setup), true);
            Equal("EpicGames-Sugar,EpicGames-a56b,EpicGames-Solo,Steam App 578080,,,", string.Join(",", new[] { "com.epicgames.launcher://apps/97:53:Sugar?action=launch&silent=true", "com.epicgames.launcher://apps/65%3Ab4%3Aa56b?action=launch", "com.epicgames.launcher://apps/Solo", "steam://rungameid/578080", "https://example.test/apps/x", @"com.epicgames.launcher://apps/a:..\\b", null }.Select(x => Discovery.RegistryName(x))), "a game shortcut is turned into its install entry");
            string shortcutFolder = Path.Combine(Path.GetTempPath(), "up-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(shortcutFolder); File.WriteAllText(shortcutFolder + "\\o.url", "[InternetShortcut]\r\nURL=steam://rungameid/1\r\n");
            Equal("steam://rungameid/1 True", Discovery.ShortcutTarget(shortcutFolder + "\\o.url") + " " + (Discovery.ShortcutTarget(shortcutFolder + "\\none.lnk") == null), "the shortcut target is read");
            dynamic wsh = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")); dynamic lnk = wsh.CreateShortcut(shortcutFolder + "\\a.lnk"); lnk.TargetPath = Environment.SystemDirectory + "\\notepad.exe"; lnk.Save();
            Equal((Environment.SystemDirectory + "\\notepad.exe").ToLowerInvariant(), (Discovery.ShortcutTarget(shortcutFolder + "\\a.lnk") ?? "").ToLowerInvariant(), "the target of an exe shortcut is read"); Directory.Delete(shortcutFolder, true);
            foreach (string linkFile in Directory.GetFiles(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)).Where(x => x.EndsWith(".url") || x.EndsWith(".lnk"))) { var launcherGame = Discovery.LauncherGame(Discovery.ShortcutTarget(linkFile)); if (launcherGame != null) Console.WriteLine("       desktop shortcut: " + Path.GetFileName(linkFile) + " -> " + launcherGame.App.Paths[0]); }
            var w7 = new System.Collections.Generic.Dictionary<string, FoundApp>(StringComparer.OrdinalIgnoreCase); Discovery.AddStartMenu(w7);
            Console.WriteLine("       Windows 7 way: " + string.Join(", ", w7.Values.Select(x => x.App.Name).OrderBy(x => x)));
            Equal(true, w7.Count > 3 && w7.Values.All(x => File.Exists(x.Icon) && x.App.Covers(x.Exe)), "Start menu shortcuts are read");
            byte[] certificateNames = { 0x30, 0x0F, 0x82, 0x01, 0x61, 0x87, 0x04, 1, 1, 1, 1, 0x87, 0x04, 1, 0, 0, 1 };
            Equal("True True False False", string.Join(" ", new[] { "1.1.1.1", "1.0.0.1", "1.1.1.2", "97.135.4.1" }.Select(x => Dns.ListsAddress(certificateNames, System.Net.IPAddress.Parse(x).GetAddressBytes()))), "address listed in the certificate");
            Equal(false, Enumerable.Range(0, certificateNames.Length).Any(n => Dns.ListsAddress(certificateNames.Take(n).ToArray(), new byte[] { 1, 0, 0, 1 })), "a truncated certificate section is rejected");
            Equal("True False False", Dns.IsCertificateValid(null, System.Net.Security.SslPolicyErrors.None, "1.1.1.1") + " " + Dns.IsCertificateValid(null, System.Net.Security.SslPolicyErrors.RemoteCertificateNameMismatch, "1.1.1.1") + " " + Dns.IsCertificateValid(null, System.Net.Security.SslPolicyErrors.RemoteCertificateChainErrors, "1.1.1.1"), "any other certificate error is not accepted");
            foreach (string k in Language.Keys) for (int i = 0; i < Language.Codes.Length; i++) { Language.Select(Language.Codes[i]); if (string.IsNullOrWhiteSpace(Language.Text(k)) || Language.Text(k, "x") != Language.Text(k).Replace("{0}", "x")) { failures++; Console.WriteLine("FAILED text " + k + " " + Language.Code); } }
            Equal("de en tr en fa vi", string.Join(" ", new[] { Language.IndexOf(null, "de"), Language.IndexOf(null, "ja"), Language.IndexOf("tr", "de"), Language.IndexOf("xx", "sv"), Language.IndexOf(null, "fa"), Language.IndexOf(null, "vi") }.Select(i => Language.Codes[i])), "the system language is used, English if unknown"); Language.Select("tr");
            var donation = Donation.Parse("{\"Page\":\"https://example.test/b\",\"Amounts\":{\"5\":\"https://example.test/pl_5\",\"10\":\"\",\"20\":\"http://example.test/x\"}}");
            Equal("https://example.test/pl_5 https://example.test/b https://example.test/b https://example.test/b", string.Join(" ", new[] { "5", "10", "20", "500" }.Select(donation.AddressFor)), "the link of the amount opens, otherwise the page");
            foreach (string bad in new[] { "", "http://example.test", "file:///C:/x.exe", "calc.exe" }) Equal(false, Donation.Parse("{\"Page\":\"" + bad + "\"}").Exists, "a donation address without https is not used: " + bad);
            Equal("https://example.test/%22%20/x", Donation.Parse("{\"Page\":\"https://example.test/\\\" /x\"}").Page, "a quote in the address cannot reach the command");
            var withDay = Settings.Defaults(); withDay.LastSupport = "2026-12-30"; Equal("2026-12-30", Settings.Parse(withDay.ToJson()).LastSupport, "the day of the support screen is kept");
            Console.WriteLine(failures == 0 ? "ALL PASSED" : failures + " TESTS FAILED");
            return failures;
        }
    }
}
