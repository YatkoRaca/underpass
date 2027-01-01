// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Underpass
{
    class Engine
    {
        const string TlsFilter = "outbound and !loopback and ip and tcp.DstPort == 443 and tcp.PayloadLength > 5 " +
                                  "and tcp.Payload[0] == 0x16 and tcp.Payload[1] == 0x03 and tcp.Payload[5] == 0x01";
        const string DnsFilter = "inbound and !loopback and udp.SrcPort == 53 and udp.PayloadLength > 12";
        const string QueryFilter = "outbound and !loopback and udp.DstPort == 53 and udp.PayloadLength > 12";
        const string QuicFilter = "outbound and !loopback and ip and udp.DstPort == 443 and udp.PayloadLength >= 1200 and udp.Payload[0] >= 0xC0";
        const string Quic6Filter = "outbound and !loopback and ipv6 and udp.DstPort == 443 and udp.PayloadLength >= 1200 and udp.Payload[0] >= 0xC0";
        const string ContinuationFilter = "outbound and !loopback and ip and tcp.DstPort == 443 and tcp.PayloadLength > 0 and tcp.PayloadLength < 1200 " +
                                    "and (tcp.Payload[0] < 0x14 or tcp.Payload[0] > 0x17 or tcp.Payload[1] != 0x03)";
        const string ReplyFilter = "inbound and !loopback and tcp.SrcPort == 443 and (tcp.Rst or (ip and tcp.Syn and tcp.Ack))";
        const string Tls6Filter = "outbound and !loopback and ipv6 and tcp.DstPort == 443 and tcp.PayloadLength > 5 " +
                                   "and tcp.Payload[0] == 0x16 and tcp.Payload[1] == 0x03 and tcp.Payload[5] == 0x01";
        const string Syn6Filter = "outbound and !loopback and ipv6 and tcp.DstPort == 443 and tcp.Syn and !tcp.Ack";
        const ulong SniffOnly = 0x0001 | 0x0004;
        const int MaxDnsTasks = 32, MaxEntries = 20000;
        const int DecoyTtl = 10;
        static readonly IntPtr Invalid = new IntPtr(-1);

        class Channel { public IntPtr H; public Thread Worker; }
        class Untouched { public int At; public uint Ack; public string Name; }
        class HalfHello { public byte[] P; public byte[] AddressFor; public int Ip, Data; public int At; }

        readonly object gate = new object();
        readonly List<Channel> channels = new List<Channel>();
        IntPtr tls = Invalid, dns = Invalid;
        volatile bool running;
        string engineFolder;
        volatile App[] apps = new App[0];
        int dnsTasks;

        readonly object siteLock = new object();
        readonly HashSet<string> sites = new HashSet<string>();
        readonly HashSet<uint> addresses = new HashSet<uint>();
        readonly HashSet<uint> cutAddresses = new HashSet<uint>();
        readonly HashSet<string> cutNames = new HashSet<string>(), cutAddresses6 = new HashSet<string>();
        readonly Dictionary<string, Untouched> untouched = new Dictionary<string, Untouched>();
        volatile object currentSession;
        volatile HashSet<App> seen = new HashSet<App>();
        readonly Dictionary<uint, int> distances = new Dictionary<uint, int>();
        readonly Dictionary<string, int> queries = new Dictionary<string, int>();
        readonly Dictionary<ulong, HalfHello> firstParts = new Dictionary<ulong, HalfHello>(), secondParts = new Dictionary<ulong, HalfHello>();

        public event Action<App> Used;
        public event Action<App> Seen;
        public event Action<string> StoppedUnexpectedly;
        public bool IsRunning { get { return running; } }

        public void SetApps(IEnumerable<App> list)
        {
            var enabled = new List<App>();
            foreach (var u in list) if (u.Enabled) enabled.Add(u.Copy());
            App[] old = apps, added = enabled.ToArray();
            apps = added;
            Log.SetApps(enabled);
            seen = new HashSet<App>();
            if (running) CutOpenConnections(old, added);
        }

        void CutOpenConnections(App[] old, App[] added)
        {
            Native.CutConnections((address, pid) =>
            {
                if (!IsBlocked(address)) return false;
                string path = Native.ProcessPath(pid);
                return path != null && Owner(old, path, pid) != null && Owner(added, path, pid) == null;
            });
        }

        public List<StuckApp> StuckApps()
        {
            var l = new List<StuckApp>(); var list = apps;
            HashSet<uint> alive = Native.ConnectionOwners(IsOutside);
            foreach (uint pid in Native.ConnectionOwners((a, established) => Dns.IsBlockAddress(a)))
            {
                string path = Native.ProcessPath(pid);
                var u = path == null ? null : Owner(list, path, pid);
                if (u == null || l.Exists(x => x.App == u)) continue;
                var root = Restarter.Root(u, pid);
                Log.WriteOnChange("STUCK " + u.Name, Path.GetFileName(path) + " keeps trying the block page, main process " + (root == null ? "NOT FOUND" : Path.GetFileName(root.FilePath)));
                l.Add(new StuckApp { App = u, Root = root, Alive = root != null && Restarter.Tree(u, root).Exists(x => alive.Contains(x.Pid)) });
            }
            return l;
        }

        public List<App> ConnectedApps()
        {
            var list = apps;
            Func<Func<byte[], bool, bool>, HashSet<App>> find = condition =>
            {
                var h = new HashSet<App>();
                foreach (uint pid in Native.ConnectionOwners(condition)) { string path = Native.ProcessPath(pid); var u = path == null ? null : Owner(list, path, pid); if (u != null) h.Add(u); }
                return h;
            };
            var connected = find(IsOutside);
            connected.ExceptWith(find((a, established) => Dns.IsBlockAddress(a)));
            return new List<App>(connected);
        }

        static bool IsOutside(byte[] a, bool established)
        {
            var ip = new IPAddress(a);
            return established && !Dns.IsBlockAddress(a) && !IPAddress.IsLoopback(ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4() : ip);
        }

        static App Owner(App[] list, string path, uint pid) { return App.Find(list, path, () => Native.ProcessPath(Native.ParentPid(pid))); }

        public void Start(string folder)
        {
            if (running) return;
            Native.LoadWinDivert(folder);
            engineFolder = folder;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.DefaultConnectionLimit = 8;
            try
            {
                tls = Open(TlsFilter, 100, 0); dns = Open(DnsFilter, 0, 0);
                Open(QuicFilter, 0, 0); Open(Syn6Filter, 0, 0);
                Open(ContinuationFilter, 0, SniffOnly); Open(ReplyFilter, 0, SniffOnly); Open(QueryFilter, 0, SniffOnly); Open(Tls6Filter, 0, SniffOnly); Open(Quic6Filter, 0, SniffOnly);
            }
            catch { Close(); throw; }
            running = true;
            Log.EngineOn = true; Log.Write("ENGINE STARTED, " + channels.Count + " channels");
            seen = new HashSet<App>();
            Handler[] handlers = { OnTls, OnDns, OnQuic, OnSyn6, OnContinuation, OnReply, OnQuery, OnTls6, OnQuic };
            for (int i = 0; i < handlers.Length; i++)
            {
                Channel channel = channels[i]; Handler handle = handlers[i]; bool sniff = i >= 4;
                channel.Worker = new Thread(() => Loop(channel.H, handle, sniff)) { IsBackground = true, Priority = ThreadPriority.AboveNormal };
                channel.Worker.Start();
            }
            Native.FlushDnsCache();
            LearnBlocks(currentSession = new object());
        }

        async void LearnBlocks(object session)
        {
            for (int i = 0; i < 30 && running && session == currentSession; i++)
            {
                bool? added = null;
                try { added = await Task.Run(() => Dns.LearnBlockAddresses(Dns.AskWindows)).ConfigureAwait(false); } catch (Exception) { }
                Log.Write("looking for the block page address: " + (added == null ? "no internet, will retry" : added == true ? "NEW ADDRESS LEARNED" : "nothing new"));
                if (added == true && running) Native.FlushDnsCache();
                if (added != null) return;
                await Task.Delay(10000).ConfigureAwait(false);
            }
        }

        public void Stop()
        {
            if (!running) return;
            running = false;
            Log.EngineOn = false; Log.Write("ENGINE STOPPED");
            const int INBOUND = 1;
            foreach (var h in channels) Native.WinDivertShutdown(h.H, INBOUND);
            foreach (var h in channels) h.Worker.Join(3000);
            Close();
            CutOpenConnections(apps, new App[0]);
            Native.FlushDnsCache();
            lock (siteLock)
            {
                sites.Clear(); addresses.Clear(); cutAddresses.Clear(); cutAddresses6.Clear(); cutNames.Clear(); untouched.Clear(); distances.Clear();
                firstParts.Clear(); secondParts.Clear(); queries.Clear();
            }
        }

        void Close()
        {
            lock (gate)
            {
                foreach (var h in channels) Native.WinDivertClose(h.H);
                channels.Clear();
                tls = dns = Invalid;
            }
            Native.RemoveDriver(engineFolder);
        }

        IntPtr Open(string filter, short priority, ulong flags)
        {
            IntPtr h = Native.WinDivertOpen(filter, 0, priority, flags);
            if (h != Invalid) { channels.Add(new Channel { H = h }); return h; }
            int e = Marshal.GetLastWin32Error();
            Log.Write("DRIVER COULD NOT START, error " + e);
            switch (e)
            {
                case 2: throw new EngineError(Language.Text("fileMissing", "WinDivert64.sys"), true);
                case 5: case 225: case 226:
                    throw new EngineError(Language.Text("fileBlocked", "WinDivert64.sys"), true);
                case 654: throw new EngineError(Language.Text("otherDriver"));
                case 1753: throw new EngineError(Language.Text("serviceOff"));
                case 577: if (Environment.OSVersion.Version.Major < 10) throw new EngineError(Language.Text("driverOutdated")); goto case 1275;
                case 1275: throw new EngineError(Language.Text("driverBlocked", e));
                default: throw new EngineError(Language.Text("driverOpenFailed", e));
            }
        }

        delegate bool Handler(IntPtr h, byte[] packet, int length, byte[] address);

        void Loop(IntPtr h, Handler handle, bool sniff)
        {
            var packet = new byte[65575];
            var address = new byte[Native.AddressSize];
            while (true)
            {
                uint n, g;
                if (!Native.WinDivertRecv(h, packet, (uint)packet.Length, out n, address))
                {
                    int e = Marshal.GetLastWin32Error();
                    if (e == 122) continue;
                    Log.WriteOnChange("driver reading", "ended, error " + e + (running ? ", UNEXPECTED" : ", normal when the engine stops"));
                    if (running && StoppedUnexpectedly != null) StoppedUnexpectedly(Language.Text("driverStopped", e));
                    return;
                }
                bool handled = false;
                try { handled = handle(h, packet, (int)n, address); }
                catch (Exception e) { Log.Error("packet/" + handle.Method.Name, e); }
                if (!handled && !sniff) Native.WinDivertSend(h, packet, n, out g, address);
            }
        }

        bool OnTls(IntPtr h, byte[] p, int length, byte[] address)
        {
            int ip = Packet.IpLength(p, length, 6), data = Packet.TcpData(p, length, ip);
            if (data < 0) return false;
            var remote = new byte[4];
            Buffer.BlockCopy(p, 16, remote, 0, 4);
            uint pid = Native.TcpOwner(Packet.Read16(p, ip), Packet.Read16(p, ip + 2), remote);
            string path = pid == 0 ? null : Native.ProcessPath(pid);
            if (path == null) { Log.Hello(p, length, ip, data, pid, null, null, "left alone"); return false; }
            App u = Owner(apps, path, pid);
            if (u == null && Log.TestingSites && pid == Log.SelfPid) u = Log.TestApp;
            if (u == null)
            {
                bool wasCut = IsUnchecked(p, length, address, ip, data);
                Log.Hello(p, length, ip, data, pid, path, null, wasCut ? "blocked site, closed because the app is not selected" : "left alone");
                return wasCut;
            }
            if (!IsBlocked(Packet.Read32(p, 16)) && !IsNameCut(p, data, length)) { Log.Hello(p, length, ip, data, pid, path, u, "not known as blocked, left alone"); LeaveAlone(p, length, ip, data, u); return false; }

            if (Packet.IsOldTls(p, data, length)) SendDecoy(h, p, address, ip, data);
            var segments = Packet.Split(p, length, ip, data);
            Log.Hello(p, length, ip, data, pid, path, u, "BLOCKED, split into " + segments.Count);
            foreach (byte[] segment in segments) Native.WinDivertHelperCalcChecksums(segment, (uint)segment.Length, address, 0);
            for (int i = 0; i < segments.Count; i++)
            {
                uint g;
                if (!Native.WinDivertSend(h, segments[i], (uint)segments[i].Length, out g, address) && i == 0) return false;
            }
            var events = Used;
            if (events != null) try { events(u); } catch (Exception) { }
            return true;
        }

        bool IsNameCut(byte[] p, int data, int length)
        {
            string name = Packet.SiteName(p, data, length);
            if (name == null) return false;
            lock (siteLock)
            {
                if (!cutNames.Contains(name.ToLowerInvariant())) return false;
                if (cutAddresses.Count > MaxEntries) cutAddresses.Clear();
                cutAddresses.Add(Packet.Read32(p, 16));
                return true;
            }
        }

        void LeaveAlone(byte[] p, int length, int ip, int data, App u)
        {
            string k = ConnectionId(p, ip, true), name = Packet.SiteName(p, data, length);
            var d = new Untouched { At = Environment.TickCount, Ack = Packet.Read32(p, ip + 8), Name = name == null ? null : name.ToLowerInvariant() };
            lock (siteLock)
            {
                if (untouched.Count > 1024) untouched.Clear();
                untouched[k] = d;
            }
            var g = seen;
            lock (g) if (g.Contains(u)) return;
            Task.Delay(2500).ContinueWith(t =>
            {
                Untouched x;
                lock (siteLock) if (!untouched.TryGetValue(k, out x) || x != d) return;
                lock (g) if (g != seen || !running || !g.Add(u)) return;
                var events = Seen;
                if (events != null) try { events(u); } catch (Exception) { }
            });
        }

        bool OnTls6(IntPtr h, byte[] p, int length, byte[] address)
        {
            int ip = Packet.IpLength(p, length, 6), data = Packet.TcpData(p, length, ip);
            if (data < 0) return true;
            var u = Owner6(p, ip);
            Log.Hello(p, length, ip, data, 0, u == null ? "another program" : u.Name, u, "IPv6, left alone");
            if (u != null) LeaveAlone(p, length, ip, data, u);
            return true;
        }

        bool OnSyn6(IntPtr h, byte[] p, int length, byte[] address)
        {
            int ip = Packet.IpLength(p, length, 6);
            if (Packet.TcpData(p, length, ip) < 0) return false;
            lock (siteLock) if (!cutAddresses6.Contains(BitConverter.ToString(p, 24, 16))) return false;
            if (Owner6(p, ip) == null) return false;
            Log.Write("IPv6 turned back, the app should switch to IPv4");
            uint g;
            var incoming = (byte[])address.Clone(); incoming[10] = (byte)(incoming[10] & ~0x02);
            byte[] reset = Packet.Reset(p, ip, true, 0, unchecked(Packet.Read32(p, ip + 4) + 1));
            Native.WinDivertHelperCalcChecksums(reset, (uint)reset.Length, incoming, 0);
            return Native.WinDivertSend(h, reset, (uint)reset.Length, out g, incoming);
        }

        App Owner6(byte[] p, int ip)
        {
            var remote = new byte[16];
            Buffer.BlockCopy(p, 24, remote, 0, 16);
            uint pid = Native.TcpOwner(Packet.Read16(p, ip), Packet.Read16(p, ip + 2), remote);
            string path = pid == 0 ? null : Native.ProcessPath(pid);
            return path == null ? null : Owner(apps, path, pid);
        }

        internal static string ConnectionId(byte[] p, int ip, bool outgoing)
        {
            bool v6 = p[0] >> 4 == 6;
            return BitConverter.ToString(p, v6 ? (outgoing ? 24 : 8) : (outgoing ? 16 : 12), v6 ? 16 : 4) + "/" + Packet.Read16(p, outgoing ? ip : ip + 2);
        }

        void SendDecoy(IntPtr h, byte[] p, byte[] address, int ip, int data)
        {
            int distance, ttl = DecoyTtl; uint g;
            lock (siteLock) if (distances.TryGetValue(Packet.Read32(p, 16), out distance)) ttl = Math.Min(ttl, distance - 2);
            if (ttl < 3) return;
            byte[] decoy = Packet.Decoy(p, ip, data, ttl);
            var a = (byte[])address.Clone();
            Native.WinDivertHelperCalcChecksums(decoy, (uint)decoy.Length, a, 0);
            Native.WinDivertSend(h, decoy, (uint)decoy.Length, out g, a);
        }

        bool OnReply(IntPtr h, byte[] p, int length, byte[] address)
        {
            int ip = Packet.IpLength(p, length, 6);
            if (ip < 0 || length < ip + 20) return true;
            bool v6 = p[0] >> 4 == 6;
            uint remote = v6 ? 0 : Packet.Read32(p, 12);
            lock (siteLock)
            {
                if ((p[ip + 13] & 0x04) == 0)
                {
                    if (!addresses.Contains(remote) && !cutAddresses.Contains(remote)) return true;
                    if (distances.Count > MaxEntries) distances.Clear();
                    distances[remote] = Packet.Distance(p[8]);
                    return true;
                }
                Untouched d; string k = ConnectionId(p, ip, false);
                if (!untouched.TryGetValue(k, out d)) { Log.Interrupted(p, ip, "was already split or not watched"); return true; }
                untouched.Remove(k);
                if (unchecked(Environment.TickCount - d.At) > 2000) return true;
                if (Packet.Read32(p, ip + 4) != d.Ack) { Log.Interrupted(p, ip, "the server had answered, not counted as a block"); return true; }
                Log.Interrupted(p, ip, "LEARNED AS BLOCKED, the next attempt will be split");
                if (cutAddresses.Count > MaxEntries) cutAddresses.Clear();
                if (cutAddresses6.Count > MaxEntries) cutAddresses6.Clear();
                if (cutNames.Count > MaxEntries) cutNames.Clear();
                if (d.Name != null) cutNames.Add(d.Name);
                if (v6) cutAddresses6.Add(BitConverter.ToString(p, 8, 16)); else cutAddresses.Add(remote);
            }
            return true;
        }

        bool IsUnchecked(byte[] p, int length, byte[] address, int ip, int data)
        {
            if (!HasAddress(Packet.Read32(p, 16))) return false;
            string name = Packet.SiteName(p, data, length);
            if (name != null)
            {
                if (!HasSite(name)) return false;
                Cut(p, ip, address, (uint)(length - data), 0);
                return true;
            }
            Pair(p, length, address, ip, data, firstParts, secondParts);
            return false;
        }

        bool OnContinuation(IntPtr h, byte[] p, int length, byte[] address)
        {
            int ip = Packet.IpLength(p, length, 6), data = Packet.TcpData(p, length, ip);
            if (data >= 0 && HasAddress(Packet.Read32(p, 16))) Pair(p, length, address, ip, data, secondParts, firstParts);
            return true;
        }

        void Pair(byte[] p, int length, byte[] address, int ip, int data, Dictionary<ulong, HalfHello> mine, Dictionary<ulong, HalfHello> others)
        {
            var y = new HalfHello { P = new byte[length], AddressFor = (byte[])address.Clone(), Ip = ip, Data = data, At = Environment.TickCount };
            Buffer.BlockCopy(p, 0, y.P, 0, length);
            ulong key = AddressKey(p, 16, ip);
            HalfHello pairedPart;
            lock (siteLock)
            {
                if (!others.TryGetValue(key, out pairedPart)) { Expire(mine, y.At); mine[key] = y; return; }
                others.Remove(key);
            }
            HalfHello first = mine == firstParts ? y : pairedPart, second = mine == firstParts ? pairedPart : y;
            int n1 = first.P.Length - first.Data, n2 = second.P.Length - second.Data;
            if (unchecked(Packet.Read32(first.P, first.Ip + 4) + (uint)n1) != Packet.Read32(second.P, second.Ip + 4)) return;
            var full = new byte[n1 + n2];
            Buffer.BlockCopy(first.P, first.Data, full, 0, n1);
            Buffer.BlockCopy(second.P, second.Data, full, n1, n2);
            string name = Packet.SiteName(full, 0, full.Length);
            if (name != null && HasSite(name)) Cut(second.P, second.Ip, second.AddressFor, (uint)n2, (uint)n2);
        }

        static void Expire(Dictionary<ulong, HalfHello> d, int now)
        {
            var old = new List<ulong>();
            foreach (var k in d) if (unchecked(now - k.Value.At) > 3000) old.Add(k.Key);
            foreach (ulong k in old) d.Remove(k);
            if (d.Count > 256) d.Clear();
        }

        void Cut(byte[] p, int ip, byte[] address, uint length, uint serverReceived)
        {
            uint sequence = Packet.Read32(p, ip + 4), ack = Packet.Read32(p, ip + 8), g;
            var outgoing = (byte[])address.Clone(); outgoing[10] = (byte)(outgoing[10] & ~0x01);
            var incoming = (byte[])outgoing.Clone(); incoming[10] = (byte)(incoming[10] & ~0x02);
            byte[] toProgram = Packet.Reset(p, ip, true, ack, unchecked(sequence + length));
            byte[] toServer = Packet.Reset(p, ip, false, unchecked(sequence + serverReceived), ack);
            Native.WinDivertHelperCalcChecksums(toProgram, 40, incoming, 0);
            Native.WinDivertHelperCalcChecksums(toServer, 40, outgoing, 0);
            lock (gate)
            {
                if (tls == Invalid) return;
                Native.WinDivertSend(tls, toProgram, 40, out g, incoming);
                Native.WinDivertSend(tls, toServer, 40, out g, outgoing);
            }
        }

        void MarkSeen(App u)
        {
            var g = seen;
            lock (g) if (!running || !g.Add(u)) return;
            var events = Seen;
            if (events != null) try { events(u); } catch (Exception) { }
        }

        bool OnQuic(IntPtr h, byte[] p, int length, byte[] address)
        {
            int ip = Packet.IpLength(p, length, 17);
            if (ip < 0 || length < ip + 8) return false;
            bool v6 = p[0] >> 4 == 6, close = !v6 && HasAddress(Packet.Read32(p, 16));
            uint pid = Native.UdpOwner(Packet.Read16(p, ip), v6);
            string path = pid == 0 ? null : Native.ProcessPath(pid);
            var u = path == null ? null : Owner(apps, path, pid);
            Log.Quic(v6, path, u, close);
            if (u != null && !close) MarkSeen(u);
            return close;
        }

        static ulong AddressKey(byte[] p, int remote, int port) { return ((ulong)Packet.Read32(p, remote) << 16) | (uint)Packet.Read16(p, port); }

        bool IsBlocked(uint a) { lock (siteLock) return addresses.Contains(a) || cutAddresses.Contains(a); }
        bool HasAddress(uint a) { lock (siteLock) return addresses.Contains(a); }
        bool HasSite(string name) { lock (siteLock) return sites.Contains(name.ToLowerInvariant()); }

        void AddSite(byte[] reply)
        {
            string name = Dns.QuestionName(reply);
            lock (siteLock)
            {
                if (sites.Count > MaxEntries || addresses.Count > MaxEntries) { sites.Clear(); addresses.Clear(); }
                sites.Add(name);
                foreach (byte[] a in Dns.Addresses(reply)) if (a.Length == 4) addresses.Add(Packet.Read32(a, 0));
            }
        }

        bool OnQuery(IntPtr h, byte[] p, int length, byte[] address)
        {
            string k = QueryKey(p, length, true);
            if (k == null) return true;
            lock (siteLock)
            {
                if (queries.Count > 4096) queries.Clear();
                queries[k] = Environment.TickCount;
            }
            return true;
        }

        bool WasAsked(string k)
        {
            int at;
            lock (siteLock) return queries.TryGetValue(k, out at) && unchecked(Environment.TickCount - at) < 10000;
        }

        internal static string QueryKey(byte[] p, int length, bool outgoing)
        {
            int ip = Packet.IpLength(p, length, 17);
            if (ip < 0 || length < ip + 10) return null;
            bool v6 = p[0] >> 4 == 6;
            int server = v6 ? (outgoing ? 24 : 8) : (outgoing ? 16 : 12);
            return BitConverter.ToString(p, server, v6 ? 16 : 4) + BitConverter.ToString(p, ip + (outgoing ? 0 : 2), 2) + BitConverter.ToString(p, ip + 8, 2);
        }

        bool OnDns(IntPtr h, byte[] p, int length, byte[] address)
        {
            if (apps.Length == 0) return false;
            int ip = Packet.IpLength(p, length, 17);
            if (ip < 0 || length < ip + 8) return false;
            var message = new byte[length - ip - 8];
            Buffer.BlockCopy(p, ip + 8, message, 0, message.Length);
            if (!Dns.IsFake(message)) { Log.Tally("DNS answers: clean"); return false; }
            if (Interlocked.Increment(ref dnsTasks) > MaxDnsTasks) { Interlocked.Decrement(ref dnsTasks); return false; }

            var packet = new byte[length]; Buffer.BlockCopy(p, 0, packet, 0, length);
            var a = (byte[])address.Clone();
            ThreadPool.QueueUserWorkItem(delegate
            {
                byte[] outgoing = packet;
                try
                {
                    string k = QueryKey(packet, packet.Length, false);
                    for (int i = 0; i < 10 && !WasAsked(k); i++) Thread.Sleep(5);
                    byte[] trusted = WasAsked(k) ? Dns.AskTrusted(message) : null;
                    Log.Tally("DNS answers: FORGED, " + (trusted == null ? "COULD NOT CORRECT" : "corrected"));
                    if (trusted != null)
                    {
                        AddSite(trusted);
                        outgoing = Packet.ReplaceUdp(packet, ip, trusted);
                        Native.WinDivertHelperCalcChecksums(outgoing, (uint)outgoing.Length, a, 0);
                    }
                }
                catch (Exception) { outgoing = packet; }
                finally { Interlocked.Decrement(ref dnsTasks); }
                lock (gate)
                {
                    uint g;
                    if (dns == h) Native.WinDivertSend(h, outgoing, (uint)outgoing.Length, out g, a);
                }
            });
            return true;
        }
    }
}
