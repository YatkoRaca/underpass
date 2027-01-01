// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace Underpass
{
    static class Log
    {
        public const string LogFileName = "Underpass-log.txt";
        const int MaxSize = 10 * 1024 * 1024, KeptSize = 5 * 1024 * 1024;
        class Connection { public int No, At; }

        static readonly object gate = new object();
        static readonly ConcurrentQueue<string> queue = new ConcurrentQueue<string>();
        static readonly AutoResetEvent signal = new AutoResetEvent(false);
        static readonly Dictionary<string, string> lastValues = new Dictionary<string, string>();
        static readonly Dictionary<string, int> counts = new Dictionary<string, int>(), sites = new Dictionary<string, int>();
        static readonly Dictionary<string, Connection> connections = new Dictionary<string, Connection>();
        static volatile List<App> apps = new List<App>();
        static FileStream file;
        static volatile object session;
        const string Browsers = @"^(chrome|brave|msedge|firefox|opera|vivaldi|browser|chromium)\.exe$";
        const string Interceptors = "(?i)goodbye|zapret|winws|windivert|vpn|wireguard|wintun|warp|tap0|adguard|proxy|avast|avg|aswt|kaspersky|^avp|klif|ekrn|eset|epfw|bitdefender|bdservice|mcafee|mfe|norton|symantec|nortonsvc|avira|sophos|panda|malwarebytes|mbam|drweb|360|comodo|gdata|fsecure|f-secure|netfilter|nfsdk|proxifier|opera";

        const string WindowsOwn = "(?i)^(WarpJITSvc|WinHttpAutoProxySvc|ndproxy|nsiproxy|RasAgileVpn|rhproxy|WindowsTrustedRTProxy)=";

        public static bool IsOn { get { return session != null; } }
        public static string FilePath { get; private set; }
        public static volatile bool EngineOn;

        public static void Write(string s)
        {
            if (session == null) return;
            queue.Enqueue(DateTime.Now.ToString("HH:mm:ss.fff ", System.Globalization.CultureInfo.InvariantCulture) + Redact(s)); signal.Set();
        }

        internal static string Redact(string s)
        {
            s = Regex.Replace(s, @"(?i)([\\/]Users[\\/])[^\\/""]+", "$1*").Replace("\r", " ").Replace("\n", " ");
            foreach (string name in new[] { Environment.UserName, Environment.MachineName })
                if (name.Length > 2) s = Regex.Replace(s, @"(?i)(?<![\p{L}\p{N}])" + Regex.Escape(name) + @"(?![\p{L}\p{N}])", "*");
            return s;
        }

        public static void WriteOnChange(string key, string s)
        {
            if (session == null) return;
            string old;
            lock (lastValues) { if (lastValues.TryGetValue(key, out old) && old == s) return; lastValues[key] = s; }
            Write(key + ": " + s);
        }

        public static void Tally(string name)
        {
            if (session == null) return;
            lock (counts) { int n; counts.TryGetValue(name, out n); counts[name] = n + 1; }
        }

        public static void Error(string where, Exception e)
        {
            if (session == null) return;
            WriteOnChange("ERROR " + where, e.GetType().Name + " 0x" + e.HResult.ToString("X8") + ": " + e.Message + " @ " + ((e.StackTrace ?? "").Split('\n')[0]).Trim());
        }

        public static void SetApps(IEnumerable<App> list)
        {
            var l = list.Select(x => x.Copy()).ToList(); apps = l;
            if (session != null) WriteApps();
        }

        static void WriteApps()
        {
            WriteOnChange("selected apps", string.Join("; ", apps.Where(x => x.Enabled).Select(x => x.Name + " [" + string.Join(" | ", x.Paths) + "]")));
        }

        public static void Hello(byte[] p, int length, int ip, int data, uint pid, string path, App u, string result)
        {
            if (session == null) return;
            string name = Packet.SiteName(p, data, length), address = Engine.ConnectionId(p, ip, true); int no;
            string who = name ?? address.Substring(0, address.IndexOf('/'));
            lock (sites)
            {
                if (sites.Count > 20000) sites.Clear();
                if (!sites.TryGetValue(who, out no)) sites[who] = no = sites.Count + 1;
                if (connections.Count > 4096) connections.Clear();
                connections[address] = new Connection { No = no, At = Environment.TickCount };
            }
            string exe = path == null ? "OWNER NOT FOUND (pid " + pid + ")" : path.Substring(path.LastIndexOf('\\') + 1);
            Tally("connections: " + exe + (u == null ? "" : " (selected: " + u.Name + ")") + " -> " + result);
            if (u != null || path == null || IsWatched(exe)) Write("CONNECTION " + exe + (u == null ? " (not selected)" : " (selected: " + u.Name + ")") + " IPv" + (p[0] >> 4) + " site " + no + (name == null ? " (name not in this packet)" : "") + ", " + (length - data) + " bytes" + (Packet.IsOldTls(p, data, length) ? ", TLS 1.2" : "") + " -> " + result);
        }

        public static void Quic(bool v6, string path, App u, bool close)
        {
            if (session == null) return;
            string s = (path == null ? "OWNER NOT FOUND" : Path.GetFileName(path)) + (u == null ? " (not selected)" : " (selected: " + u.Name + ")") + " IPv" + (v6 ? 6 : 4) + " -> " + (close ? "blocked site, QUIC closed so the app falls back to TCP" : "passed");
            Tally("QUIC: " + s); if (u != null) Write("QUIC " + s);
        }

        public static void Interrupted(byte[] p, int ip, string result)
        {
            if (session == null) return;
            Connection b; lock (sites) if (!connections.TryGetValue(Engine.ConnectionId(p, ip, false), out b)) return;
            int ms = unchecked(Environment.TickCount - b.At);
            if (ms < 10000) Write("RESET site " + b.No + " IPv" + (p[0] >> 4) + " after " + ms + " ms, distance " + Packet.Distance(p[p[0] >> 4 == 6 ? 7 : 8]) + " hops -> " + result);
        }

        public static void Open()
        {
            lock (gate)
            {
                if (session != null) return;
                Exception last = null;
                foreach (string k in new[] { AppDomain.CurrentDomain.BaseDirectory, Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) })
                    try { string y = Path.Combine(k, LogFileName); file = OpenFile(y); FilePath = y; break; }
                    catch (Exception e) { if (!(e is IOException || e is UnauthorizedAccessException || e is Win32Error || e is ArgumentException)) throw; last = e; }
                if (file == null) throw new IOException(last.Message, last);
                lock (lastValues) lastValues.Clear();
                lock (counts) counts.Clear();
                lock (sites) { sites.Clear(); connections.Clear(); }
                string dropped; while (queue.TryDequeue(out dropped)) { }
                var own = new object(); session = own;
                new Thread(() => { while (session == own) { signal.WaitOne(1000); Drain(); } }) { IsBackground = true }.Start();
                Write("======== Underpass " + typeof(Log).Assembly.GetName().Version.ToString(3) + ", log opened " + DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + ", UTC" + DateTimeOffset.Now.ToString("zzz", System.Globalization.CultureInfo.InvariantCulture) + " ========");
                Write("This file never contains the sites you visit, passwords or the Windows user name. It does contain app names. The only addresses in it are the ones Underpass tests itself.");
                new Thread(() => Watch(own)) { IsBackground = true, Priority = ThreadPriority.BelowNormal }.Start();
            }
        }

        public static void Close(string reason)
        {
            lock (gate)
            {
                if (session == null) return;
                lock (counts) foreach (var s in counts.OrderBy(x => x.Key)) Write("TOTAL " + s.Key + " = " + s.Value);
                Write("======== log closed: " + reason + " ========");
                session = null; signal.Set();
                Drain();
                try { file.Dispose(); } catch (IOException) { }
                file = null;
            }
        }

        public static void Crashed(Exception e) { Write("CRASH " + e); Drain(); }

        static void Drain()
        {
            lock (gate)
            {
                if (file == null) return;
                try
                {
                    string s; var b = new StringBuilder();
                    while (queue.TryDequeue(out s)) b.Append(s).Append("\r\n");
                    if (b.Length == 0) return;
                    byte[] v = Encoding.UTF8.GetBytes(b.ToString());
                    file.Write(v, 0, v.Length); file.Flush();
                    if (file.Length > MaxSize) TrimFile(file, KeptSize);
                }
                catch (Exception e) { if (!(e is IOException || e is UnauthorizedAccessException)) throw; }
            }
        }

        internal static void TrimFile(FileStream f, int remaining)
        {
            var v = new byte[remaining]; f.Position = f.Length - remaining;
            int n = 0, o; while (n < remaining && (o = f.Read(v, n, remaining - n)) > 0) n += o;
            int lineStart = Array.IndexOf(v, (byte)'\n', 0, n) + 1;
            f.SetLength(0); f.Write(v, lineStart, n - lineStart); f.Flush();
        }

        class Win32Error : System.ComponentModel.Win32Exception { public Win32Error(int e) : base(e) { } }

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern SafeFileHandle CreateFileW(string name, uint access, uint share, IntPtr security, uint mode, uint flags, IntPtr template);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GetFileInformationByHandle(SafeFileHandle h, [Out] uint[] info);
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern uint GetFinalPathNameByHandleW(SafeFileHandle h, StringBuilder name, uint length, uint flags);

        internal static FileStream OpenFile(string path)
        {
            path = Path.GetFullPath(path);
            const uint READ_WRITE = 0xC0000000, SHARE_READ = 1, OPEN_ALWAYS = 4, OPEN_REPARSE_POINT = 0x00200000, NORMAL_ATTRIBUTES = 0x80;
            var h = CreateFileW(path, READ_WRITE, SHARE_READ, IntPtr.Zero, OPEN_ALWAYS, OPEN_REPARSE_POINT | NORMAL_ATTRIBUTES, IntPtr.Zero);
            if (h.IsInvalid) throw new Win32Error(Marshal.GetLastWin32Error());
            try
            {
                var b = new uint[13];
                if (!GetFileInformationByHandle(h, b)) throw new Win32Error(Marshal.GetLastWin32Error());
                string original = FinalPath(h);
                const uint LINK_OR_FOLDER = 0x400 | 0x10;
                if ((b[0] & LINK_OR_FOLDER) != 0 || b[10] != 1 || original == null || !SamePath(original, path)) throw new IOException(path);
                var f = new FileStream(h, FileAccess.ReadWrite, 4096, false);
                f.Seek(0, SeekOrigin.End);
                return f;
            }
            catch { h.Dispose(); throw; }
        }

        internal static string FinalPath(SafeFileHandle h)
        {
            var name = new StringBuilder(1024); uint n = GetFinalPathNameByHandleW(h, name, 1024, 0);
            if (n == 0 || n >= 1024) return null;
            string s = name.ToString();
            return s.StartsWith(@"\\?\UNC\") ? @"\\" + s.Substring(8) : s.StartsWith(@"\\?\") ? s.Substring(4) : s;
        }

        static bool SamePath(string original, string path)
        {
            var longPath = new StringBuilder(1024);
            string y = GetLongPathNameW(path, longPath, 1024) > 0 ? longPath.ToString() : path;
            return original.Equals(y, StringComparison.OrdinalIgnoreCase);
        }
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern uint GetLongPathNameW(string shortPath, StringBuilder longPath, uint length);

        static void Watch(object own)
        {
            Try("system", WriteSystem); Try("protection", WriteProtection); Try("network", WriteNetwork); Try("list", WriteApps);
            Try("test", RunTest);
            bool tried = false; int openRound = 0;
            for (int i = 0; session == own; i++)
            {
                Try("status", WriteStatus); Try("files", WriteFiles);
                if (i % 30 == 0) Try("usage", WriteUsage);
                openRound = EngineOn ? openRound + 1 : 0;
                if (openRound == 3 && !tried) { tried = true; Try("test", RunTest); Try("site test", TestSites); }
                for (int s = 0; s < 20 && session == own; s++) Thread.Sleep(1000);
            }
        }

        static void Try(string name, Action a) { try { a(); } catch (Exception e) { Error("log/" + name, e); } }
        static bool IsWatched(string exe) { return Regex.IsMatch(exe, Browsers, RegexOptions.IgnoreCase) || Regex.IsMatch(exe, Interceptors); }
        static object ReadRegistry(RegistryKey hive, string path, string name) { using (var k = hive.OpenSubKey(path)) return k == null ? null : k.GetValue(name); }

        static IEnumerable<string> Wmi(string scope, string query, Func<System.Management.ManagementBaseObject, string> pick)
        {
            var l = new List<string>();
            try { using (var a = new System.Management.ManagementObjectSearcher(scope, query)) using (var c = a.Get()) foreach (var o in c) l.Add(pick(o)); }
            catch (Exception e) { l.Add("could not read: " + e.Message); }
            return l;
        }

        static void WriteSystem()
        {
            const string NT = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion", SETTINGS_KEY = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
            var lm = Registry.LocalMachine;
            int build; string name = "" + ReadRegistry(lm, NT, "ProductName");
            if (int.TryParse("" + ReadRegistry(lm, NT, "CurrentBuild"), out build) && build >= 22000) name = name.Replace("Windows 10", "Windows 11");
            Write("Windows: " + name + " " + ReadRegistry(lm, NT, "DisplayVersion") + ", build " + ReadRegistry(lm, NT, "CurrentBuild") + "." + ReadRegistry(lm, NT, "UBR") + ", .NET " + ReadRegistry(lm, @"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full", "Release") + ", language " + System.Globalization.CultureInfo.InstalledUICulture.Name + ", processors " + Environment.ProcessorCount + ", up " + (int)(Native.Uptime() / 60000) + " min");
            Write("program: " + System.Reflection.Assembly.GetExecutingAssembly().Location + ", running copies " + Process.GetProcessesByName("Underpass").Length + ", interface language " + Language.Code + ", engine " + (EngineOn ? "on" : "off"));
            object server = ReadRegistry(Registry.CurrentUser, SETTINGS_KEY, "ProxyServer");
            Write("proxy: enabled=" + (ReadRegistry(Registry.CurrentUser, SETTINGS_KEY, "ProxyEnable") ?? 0) + ", address=" + (server == null ? "none" : Regex.IsMatch("" + server, @"127\.0\.0\.1|localhost") ? "this computer" : "another computer") + ", automatic script=" + (ReadRegistry(Registry.CurrentUser, SETTINGS_KEY, "AutoConfigURL") == null ? "no" : "yes"));
        }

        static void WriteProtection()
        {
            Write("antivirus: " + string.Join(", ", Wmi(@"root\SecurityCenter2", "SELECT displayName, productState FROM AntiVirusProduct", o => o["displayName"] + " (" + Convert.ToInt64(o["productState"]).ToString("X") + ")")));
            Write("firewall: " + string.Join(", ", Wmi(@"root\SecurityCenter2", "SELECT displayName FROM FirewallProduct", o => "" + o["displayName"])));
            var ours = Wmi(@"root\Microsoft\Windows\Defender", "SELECT ThreatID, Resources, InitialDetectionTime, ActionSuccess FROM MSFT_MpThreatDetection", o =>
            {
                var r = (o["Resources"] as string[] ?? new string[0]).Where(x => Regex.IsMatch(x, "(?i)^(container)?file:.*(windivert|underpass)")).Select(x => x.Split('|')[0]).ToArray();
                return r.Length == 0 ? null : "threat " + o["ThreatID"] + " at " + o["InitialDetectionTime"] + ", acted " + o["ActionSuccess"] + ": " + string.Join(" | ", r);
            }).Where(x => x != null).ToList();
            Write("Windows Defender actions on Underpass files: " + (ours.Count == 0 ? "none" : string.Join("; ", ours)));
            var lm = Registry.LocalMachine;
            Write("kernel protection: memory integrity=" + (ReadRegistry(lm, @"SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Enabled") ?? "not set") + ", vulnerable driver blocklist=" + (ReadRegistry(lm, @"SYSTEM\CurrentControlSet\Control\CI\Config", "VulnerableDriverBlocklistEnable") ?? "not set") + ", secure boot=" + (ReadRegistry(lm, @"SYSTEM\CurrentControlSet\Control\SecureBoot\State", "UEFISecureBootEnabled") ?? "not set"));
            Write("Base Filtering Engine: " + string.Join(", ", Wmi(@"root\cimv2", "SELECT State, StartMode FROM Win32_Service WHERE Name='BFE'", o => o["State"] + ", " + o["StartMode"])));
            Write("services that could interfere: " + string.Join(", ", new[] { "Win32_Service", "Win32_SystemDriver" }.SelectMany(t => Wmi(@"root\cimv2", "SELECT Name, State FROM " + t, o => ("" + o["Name"]).Split('$')[0] + "=" + o["State"])).Where(x => Regex.IsMatch(x, Interceptors) && !Regex.IsMatch(x, WindowsOwn))));
            Write("WinDivert driver registered at: " + (ReadRegistry(lm, @"SYSTEM\CurrentControlSet\Services\WinDivert", "ImagePath") ?? "not registered"));
        }

        static void WriteFiles()
        {
            string k = AppDomain.CurrentDomain.BaseDirectory;
            foreach (string name in new[] { "WinDivert.dll", "WinDivert64.sys" })
            {
                var f = new FileInfo(Path.Combine(k, name));
                WriteOnChange("FILE " + name, f.Exists ? f.Length + " bytes, " + (Native.IsFileIntact(f.FullName) ? "original" : "ALTERED OR UNREADABLE") : "MISSING");
            }
        }

        static void WriteUsage()
        {
            using (var p = Process.GetCurrentProcess()) Write("usage: memory " + p.WorkingSet64 / 1048576 + " MB, private " + p.PrivateMemorySize64 / 1048576 + " MB, processor time " + (int)p.TotalProcessorTime.TotalSeconds + " s, handles " + p.HandleCount);
        }

        static void WriteNetwork()
        {
            foreach (var n in NetworkInterface.GetAllNetworkInterfaces().Where(x => x.OperationalStatus == OperationalStatus.Up && x.NetworkInterfaceType != NetworkInterfaceType.Loopback))
            {
                var o = n.GetIPProperties(); var gateways = o.GatewayAddresses.Select(g => g.Address).ToList();
                Write("network adapter: " + (n.NetworkInterfaceType == NetworkInterfaceType.Ppp ? "dial-up or VPN" : n.Description) + " (" + n.NetworkInterfaceType + "), IPv4 gateway " + gateways.Any(a => a.AddressFamily == AddressFamily.InterNetwork) + ", IPv6 gateway " + gateways.Any(a => a.AddressFamily == AddressFamily.InterNetworkV6) +
                    ", DNS " + string.Join(" ", o.DnsAddresses.Select(a => a.AddressFamily == AddressFamily.InterNetwork ? "" + a : a.IsIPv6LinkLocal ? "IPv6 local" : "IPv6")));
            }
        }

        static void RunTest()
        {
            string title = "TEST (engine " + (EngineOn ? "on" : "off") + ") ";
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            foreach (string name in new[] { "discord.com", "www.roblox.com", "example.com" })
            {
                var a = Dns.AskWindows(name);
                Write(title + "DNS " + name + ": " + (a.Length == 0 ? "no answer" : string.Join(" ", a.Select(x => x + (Dns.IsBlockAddress(x.GetAddressBytes()) ? " (BLOCK PAGE)" : "")))));
                var m = new List<byte> { 1, 2, 0x81, 0x80, 0, 1, 0, 0, 0, 0, 0, 0 };
                foreach (string b in name.Split('.')) { m.Add((byte)b.Length); m.AddRange(Encoding.ASCII.GetBytes(b)); }
                m.AddRange(new byte[] { 0, 0, 1, 0, 1 });
                var c = Dns.AskTrusted(m.ToArray());
                Write(title + "encrypted DNS " + name + ": " + (c == null ? "NO ANSWER" : string.Join(" ", Dns.Addresses(c).Select(x => new IPAddress(x)))));
                foreach (string address in new[] { "1.1.1.1", "2606:4700:4700::1111" }) Write(title + "block on the line " + name + (address[1] == '.' ? " IPv4: " : " IPv6: ") + Tls(address, name));
            }
        }

        static void TestSites()
        {
            foreach (string s in new[] { "https://discord.com/", "https://www.roblox.com/" }) for (int i = 1; i <= 2; i++) Try("site test", () => Write("TEST through Underpass " + s + " (" + i + "): " + TestSite(s)));
        }

        internal static volatile bool TestingSites;
        internal static readonly uint SelfPid = Native.CurrentPid();
        internal static readonly App TestApp = new App { Name = "log test", Enabled = true };

        static string TestSite(string address)
        {
            var elapsed = Stopwatch.StartNew(); TestingSites = true;
            try
            {
                var i = (HttpWebRequest)WebRequest.Create(address);
                i.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Safari/537.36";
                i.Accept = "text/html"; i.KeepAlive = false; i.Proxy = null; i.Timeout = i.ReadWriteTimeout = 10000;
                HttpWebResponse c;
                try { c = (HttpWebResponse)i.GetResponse(); } catch (WebException e) { c = e.Response as HttpWebResponse; if (c == null) return "DID NOT OPEN: " + e.Status + ", " + elapsed.ElapsedMilliseconds + " ms"; }
                using (c) using (var o = new StreamReader(c.GetResponseStream(), Encoding.UTF8))
                {
                    string g = o.ReadToEnd(); DateTime clock;
                    string offset = DateTime.TryParse(c.Headers["Date"], System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AdjustToUniversal, out clock) ? ", computer clock off by " + (int)Math.Round((DateTime.UtcNow - clock).TotalMinutes) + " min" : "";
                    return ((int)c.StatusCode < 400 ? "OPENED" : "REACHED, BUT THE SITE RETURNED AN ERROR") + ", code " + (int)c.StatusCode + ", " + g.Length + " characters, " + elapsed.ElapsedMilliseconds + " ms, server " + c.Server + offset;
                }
            }
            finally { TestingSites = false; }
        }

        static string Tls(string address, string name)
        {
            var elapsed = Stopwatch.StartNew(); string stage = "could not connect";
            try
            {
                var ip = IPAddress.Parse(address);
                using (var t = new TcpClient(ip.AddressFamily))
                {
                    if (!t.ConnectAsync(ip, 443).Wait(5000)) return "could not connect (timeout)";
                    stage = "connected, then CUT during the handshake"; t.ReceiveTimeout = t.SendTimeout = 5000;
                    using (var s = new SslStream(t.GetStream(), false, (g, x, z, h) => true)) { s.AuthenticateAsClient(name, null, SslProtocols.Tls12, false); return "PASSED, " + elapsed.ElapsedMilliseconds + " ms"; }
                }
            }
            catch (Exception e) { while (e.InnerException != null) e = e.InnerException; var k = e as SocketException; return stage + ": " + (k != null ? "" + k.SocketErrorCode : e.GetType().Name) + ", " + elapsed.ElapsedMilliseconds + " ms"; }
        }

        class Summary { public int Web, Other, Local, Pending, Blocked; public HashSet<string> Proxies = new HashSet<string>(); }

        static void WriteStatus()
        {
            var rows = new List<Tuple<byte[], int, int, bool, uint>>();
            foreach (bool v6 in new[] { false, true })
            {
                byte[] t = Native.TcpTable(v6); int length = v6 ? 56 : 24;
                for (int s = 4; s + length <= t.Length; s += length)
                {
                    var a = new byte[v6 ? 16 : 4]; Buffer.BlockCopy(t, s + (v6 ? 24 : 12), a, 0, a.Length);
                    rows.Add(Tuple.Create(a, Packet.Read16(t, s + (v6 ? 20 : 8)), Packet.Read16(t, s + (v6 ? 44 : 16)), t[s + (v6 ? 48 : 0)] == 3, BitConverter.ToUInt32(t, s + length - 4)));
                }
            }
            var paths = new Dictionary<uint, string>();
            Func<uint, string> path = pid => { string y; if (!paths.TryGetValue(pid, out y)) paths[pid] = y = Native.ProcessPath(pid); return y; };
            Func<uint, string> exe = pid => path(pid) == null ? "pid " + pid : Path.GetFileName(path(pid));
            var summaries = new SortedDictionary<string, Summary>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in rows.Where(x => x.Item5 > 4))
            {
                Summary o; string e = exe(r.Item5); if (!summaries.TryGetValue(e, out o)) summaries[e] = o = new Summary();
                var ip = new IPAddress(r.Item1); if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
                if (IPAddress.IsLoopback(ip)) { o.Local++; foreach (var k in rows) if (k.Item2 == r.Item3 && k.Item3 == r.Item2 && k.Item5 != r.Item5 && k.Item5 != 0) o.Proxies.Add(exe(k.Item5)); }
                else if (r.Item3 == 443) o.Web++; else o.Other++;
                if (r.Item4) o.Pending++;
                if (Dns.IsBlockAddress(r.Item1)) o.Blocked++;
            }
            Func<Summary, string> text = o => "web " + o.Web + ", other " + o.Other + ", inside this computer " + o.Local + (o.Proxies.Count > 0 ? " (" + string.Join(", ", o.Proxies) + ")" : "") + ", waiting " + o.Pending + (o.Blocked > 0 ? ", TO THE BLOCK PAGE " + o.Blocked : "");
            var working = new List<string>();
            foreach (var p in Process.GetProcesses()) using (p) { string y = p.Id > 4 ? path((uint)p.Id) : null; if (y != null) working.Add(y); }
            foreach (var g in working.Select(y => new { y, u = App.Find(apps.ToArray(), y) }).Where(x => (x.u != null && x.u.Enabled) || Regex.IsMatch(Path.GetFileName(x.y), Browsers, RegexOptions.IgnoreCase)).GroupBy(x => x.y, StringComparer.OrdinalIgnoreCase))
            {
                var u = g.First().u; Summary o; string e = Path.GetFileName(g.Key);
                WriteOnChange("RUNNING " + g.Key, g.Count() + " processes, " + (u == null ? "not selected" : "selected: " + u.Name) + "; " + (summaries.TryGetValue(e, out o) ? text(o) : "no connections"));
            }
            foreach (var x in summaries.Where(x => x.Value.Local > 0 && IsWatched(x.Key) || Regex.IsMatch(x.Key, Interceptors))) WriteOnChange("PROGRAM IN BETWEEN " + x.Key, text(x.Value));
            WriteOnChange("programs using the internet", string.Join(", ", summaries.Where(x => x.Value.Web > 0).Select(x => x.Key)));
        }
    }
}
