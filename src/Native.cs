// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Underpass
{
    static class Native
    {
        public const int AddressSize = 80;

        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern IntPtr WinDivertOpen(string filter, int layer, short priority, ulong flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool WinDivertRecv(IntPtr h, byte[] packet, uint size, out uint read, byte[] address);
        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool WinDivertSend(IntPtr h, byte[] packet, uint size, out uint outgoing, byte[] address);
        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool WinDivertShutdown(IntPtr h, int mode);
        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool WinDivertClose(IntPtr h);
        [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
        [DllImport("WinDivert.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool WinDivertHelperCalcChecksums(byte[] packet, uint size, byte[] address, ulong flags);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr LoadLibraryEx(string path, IntPtr unused, uint flags);
        [DllImport("kernel32.dll")]
        static extern bool SetProcessWorkingSetSize(IntPtr process, IntPtr minimum, IntPtr maximum);
        [DllImport("dnsapi.dll")]
        static extern bool DnsFlushResolverCache();
        [DllImport("iphlpapi.dll")]
        static extern uint GetExtendedTcpTable(IntPtr table, ref int size, bool sorted, int family, int infoClass, uint reserved);
        [DllImport("iphlpapi.dll")]
        static extern uint GetExtendedUdpTable(IntPtr table, ref int size, bool sorted, int family, int infoClass, uint reserved);
        [DllImport("iphlpapi.dll")]
        static extern uint SetTcpEntry(byte[] row);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr h);
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern bool QueryFullProcessImageName(IntPtr h, uint flags, StringBuilder name, ref int size);
        [DllImport("ntdll.dll")]
        static extern int NtQueryInformationProcess(IntPtr h, int infoClass, IntPtr[] info, int size, out int returned);

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr OpenSCManager(string machine, string database, uint access);
        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr OpenService(IntPtr manager, string name, uint access);
        [DllImport("advapi32.dll", SetLastError = true)]
        static extern bool ControlService(IntPtr service, uint request, int[] status);
        [DllImport("advapi32.dll", SetLastError = true)]
        static extern bool QueryServiceStatus(IntPtr service, int[] status);
        [DllImport("advapi32.dll")]
        static extern bool CloseServiceHandle(IntPtr h);

        const string DllHash = "C1E060EE19444A259B2162F8AF0F3FE8C4428A1C6F694DCE20DE194AC8D7D9A2";
        const string SysHash = "8DA085332782708D8767BCACE5327A6EC7283C17CFB85E40B03CD2323A90DDC2";
        static readonly List<FileStream> lockedFiles = new List<FileStream>();
        static bool loaded;

        public static void LoadWinDivert(string folder)
        {
            if (loaded) return;
            Check(folder);
            string dll = Path.Combine(realFolder, "WinDivert.dll");
            const uint LOAD_LIBRARY_SEARCH_SYSTEM32 = 0x800, LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR = 0x100; const int INVALID_PARAMETER = 87;
            if (LoadLibraryEx(dll, IntPtr.Zero, LOAD_LIBRARY_SEARCH_SYSTEM32 | LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR) == IntPtr.Zero
                && (Marshal.GetLastWin32Error() != INVALID_PARAMETER || LoadLibraryEx(dll, IntPtr.Zero, 0) == IntPtr.Zero))
                throw new EngineError(Language.Text("dllLoadFailed", Marshal.GetLastWin32Error()));
            loaded = true;
        }

        public static void Check(string folder)
        {
            if (lockedFiles.Count == 2) return;
            foreach (var f in lockedFiles) f.Dispose();
            lockedFiles.Clear();
            string dll = Path.Combine(folder, "WinDivert.dll"), sys = Path.Combine(folder, "WinDivert64.sys");
            if (!File.Exists(dll) && !File.Exists(sys) && !File.Exists(Path.Combine(folder, "LICENSE.txt")) && folder.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase))
                throw new EngineError(Language.Text("zipNotExtracted"));
            Verify(dll, DllHash);
            realFolder = Path.GetDirectoryName(Log.FinalPath(lockedFiles[0].SafeFileHandle) ?? dll);
            Verify(Path.Combine(realFolder, "WinDivert64.sys"), SysHash);
        }

        internal static string realFolder;

        static void Verify(string path, string expected)
        {
            string name = Path.GetFileName(path), hash;
            FileStream f = null;
            try
            {
                f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                using (var sha = SHA256.Create()) hash = BitConverter.ToString(sha.ComputeHash(f)).Replace("-", "");
            }
            catch (Exception e)
            {
                if (f != null) f.Dispose();
                if (!(e is IOException || e is UnauthorizedAccessException)) throw;
                Log.Error("file " + name, e);
                if (e is FileNotFoundException) throw new EngineError(Language.Text("fileMissing", name), true);
                int h = e.HResult & 0xFFFF;
                if (h == 225 || h == 226 || e is UnauthorizedAccessException) throw new EngineError(Language.Text("fileBlocked", name), true);
                throw new EngineError(name + ": " + e.Message);
            }
            if (hash != expected) { f.Dispose(); throw new EngineError(Language.Text("fileChanged", name)); }
            lockedFiles.Add(f);
        }

        public static bool IsFileIntact(string path)
        {
            try
            {
                using (var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) using (var sha = SHA256.Create())
                    return BitConverter.ToString(sha.ComputeHash(f)).Replace("-", "") == (path.EndsWith(".sys", StringComparison.OrdinalIgnoreCase) ? SysHash : DllHash);
            }
            catch (Exception e) { if (e is IOException || e is UnauthorizedAccessException) return false; throw; }
        }

        [DllImport("kernel32.dll")] static extern ulong GetTickCount64();
        [DllImport("kernel32.dll")] static extern uint GetCurrentProcessId();
        public static ulong Uptime() { return GetTickCount64(); }
        public static uint CurrentPid() { return GetCurrentProcessId(); }

        public static void RemoveDriver(string folder)
        {
            if (!IsOurDriver(folder)) return;
            const uint STOP = 1, SERVICE_QUERY_STATUS = 0x4, SERVICE_STOP = 0x20; const int STOPPED = 1;
            IntPtr manager = OpenSCManager(null, null, 1), service = IntPtr.Zero;
            if (manager == IntPtr.Zero) return;
            try
            {
                service = OpenService(manager, "WinDivert", SERVICE_QUERY_STATUS | SERVICE_STOP);
                if (service == IntPtr.Zero) return;
                var status = new int[7];
                ControlService(service, STOP, status);
                for (int i = 0; i < 60 && QueryServiceStatus(service, status) && status[1] != STOPPED; i++) System.Threading.Thread.Sleep(50);
            }
            finally
            {
                if (service != IntPtr.Zero) CloseServiceHandle(service);
                CloseServiceHandle(manager);
            }
        }

        static bool IsOurDriver(string folder)
        {
            try
            {
                using (var k = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\WinDivert"))
                {
                    string path = k == null ? null : k.GetValue("ImagePath") as string;
                    if (path == null) return false;
                    if (path.StartsWith(@"\??\")) path = path.Substring(4);
                    string location = Path.GetDirectoryName(path);
                    return location.Equals((realFolder ?? folder).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)
                        || File.Exists(Path.Combine(location, "Underpass.exe"));
                }
            }
            catch (Exception) { return false; }
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern uint RegisterWindowMessageW(string name);
        [DllImport("user32.dll")] static extern bool ChangeWindowMessageFilter(uint message, uint process);

        public static void AllowTaskbarMessage() { ChangeWindowMessageFilter(RegisterWindowMessageW("TaskbarCreated"), 1); }

        public static void ReleaseMemory() { SetProcessWorkingSetSize(new IntPtr(-1), new IntPtr(-1), new IntPtr(-1)); }

        public static void FlushDnsCache()
        {
            try { DnsFlushResolverCache(); } catch (EntryPointNotFoundException) { }
        }

        public static uint TcpOwner(int localPort, int remotePort, byte[] remoteAddress)
        {
            bool ipv6 = remoteAddress.Length == 16;
            uint pid = SearchTable(localPort, remotePort, remoteAddress, ipv6);
            return pid != 0 || ipv6 ? pid : SearchTable(localPort, remotePort, remoteAddress, true);
        }

        static uint SearchTable(int localPort, int remotePort, byte[] address, bool ipv6)
        {
            byte[] t = TcpTable(ipv6);
            int row = ipv6 ? 56 : 24, yp = ipv6 ? 20 : 8, up = ipv6 ? 44 : 16, pp = ipv6 ? 52 : 20;
            int ua = (ipv6 ? 40 : 16) - address.Length;
            for (int s = 4; s + row <= t.Length; s += row)
            {
                if (Packet.Read16(t, s + yp) != localPort || Packet.Read16(t, s + up) != remotePort) continue;
                int k = 0;
                while (k < address.Length && t[s + ua + k] == address[k]) k++;
                uint pid = BitConverter.ToUInt32(t, s + pp);
                if (k == address.Length && pid != 0) return pid;
            }
            return 0;
        }

        public static HashSet<uint> ConnectionOwners(Func<byte[], bool, bool> condition)
        {
            var l = new HashSet<uint>();
            foreach (bool ipv6 in new[] { false, true })
            {
                byte[] t = TcpTable(ipv6), a = new byte[ipv6 ? 16 : 4];
                int row = ipv6 ? 56 : 24;
                for (int s = 4; s + row <= t.Length; s += row)
                {
                    Buffer.BlockCopy(t, s + (ipv6 ? 24 : 12), a, 0, a.Length);
                    uint pid = BitConverter.ToUInt32(t, s + row - 4);
                    if (pid != 0 && condition(a, t[s + (ipv6 ? 48 : 0)] == 5)) l.Add(pid);
                }
            }
            return l;
        }

        public static void CutConnections(Func<uint, uint, bool> condition)
        {
            byte[] t = TcpTable(false);
            for (int s = 4; s + 24 <= t.Length; s += 24)
            {
                uint pid = BitConverter.ToUInt32(t, s + 20);
                if (pid == 0 || !condition(Packet.Read32(t, s + 12), pid)) continue;
                var row = new byte[20];
                Buffer.BlockCopy(t, s, row, 0, 20);
                row[0] = 12; row[1] = row[2] = row[3] = 0;
                SetTcpEntry(row);
            }
        }

        internal static byte[] TcpTable(bool ipv6) { return Table(ipv6, false); }

        public static uint UdpOwner(int port, bool ipv6)
        {
            byte[] t = Table(ipv6, true);
            int row = ipv6 ? 28 : 12;
            for (int s = 4; s + row <= t.Length; s += row)
                if (Packet.Read16(t, s + (ipv6 ? 20 : 4)) == port) return BitConverter.ToUInt32(t, s + (ipv6 ? 24 : 8));
            return ipv6 ? 0 : UdpOwner(port, true);
        }

        static byte[] Table(bool ipv6, bool udp)
        {
            const int TCP_OWNER_PID_CONNECTIONS = 4, UDP_OWNER_PID = 1;
            int size = 32768;
            for (int attempt = 0; attempt < 5; attempt++)
            {
                IntPtr t = Marshal.AllocHGlobal(size);
                try
                {
                    int family = ipv6 ? 23 : 2;
                    uint r = udp ? GetExtendedUdpTable(t, ref size, false, family, UDP_OWNER_PID, 0) : GetExtendedTcpTable(t, ref size, false, family, TCP_OWNER_PID_CONNECTIONS, 0);
                    if (r == 122) { size += 4096; continue; }
                    if (r != 0) break;
                    var result = new byte[4 + Marshal.ReadInt32(t) * (udp ? (ipv6 ? 28 : 12) : ipv6 ? 56 : 24)];
                    Marshal.Copy(t, result, 0, result.Length);
                    return result;
                }
                finally { Marshal.FreeHGlobal(t); }
            }
            return new byte[4];
        }

        public static uint ParentPid(uint pid)
        {
            IntPtr h = pid > 4 ? OpenProcess(0x1000, false, pid) : IntPtr.Zero;
            if (h == IntPtr.Zero) return 0;
            try { var b = new IntPtr[6]; int d; return NtQueryInformationProcess(h, 0, b, IntPtr.Size * 6, out d) == 0 ? (uint)b[5].ToInt64() : 0; }
            finally { CloseHandle(h); }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern uint GetFinalPathNameByHandle(Microsoft.Win32.SafeHandles.SafeFileHandle h, StringBuilder name, uint size, uint flags);

        public static string RealPath(string path)
        {
            try
            {
                if (path.Length < 4 || path[1] != ':' || path[2] != '\\' || !path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return null;
                using (var f = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite | System.IO.FileShare.Delete))
                using (var o = new System.IO.BinaryReader(f))
                {
                    if (f.Length < 256 || o.ReadUInt16() != 0x5A4D) return null;
                    f.Position = 60; uint sectionStart = o.ReadUInt32();
                    if (sectionStart > f.Length - 24) return null;
                    f.Position = sectionStart; if (o.ReadUInt32() != 0x4550) return null;
                    f.Position = sectionStart + 6; int sections = o.ReadUInt16(); f.Position = sectionStart + 20; int extra = o.ReadUInt16(), machineType = o.ReadUInt16();
                    if ((machineType & 0x2002) != 2) return null;
                    for (int i = 0; i < sections; i++)
                    {
                        long certificateOffset = (long)sectionStart + 24 + extra + i * 40 + 16;
                        if (certificateOffset + 8 > f.Length) return null;
                        f.Position = certificateOffset; long size = o.ReadUInt32(), where = o.ReadUInt32();
                        if (size > 0 && where + size > f.Length) return null;
                    }
                    var name = new StringBuilder(32768);
                    uint n = GetFinalPathNameByHandle(f.SafeFileHandle, name, (uint)name.Capacity, 0);
                    string original = n == 0 || n >= name.Capacity ? path : name.ToString();
                    if (original.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase)) return null;
                    return original.StartsWith(@"\\?\", StringComparison.Ordinal) ? original.Substring(4) : original;
                }
            }
            catch (System.IO.IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
            catch (ArgumentException) { return null; }
            catch (NotSupportedException) { return null; }
        }

        public static string ProcessPath(uint pid)
        {
            string path = null;
            for (int i = 0; i < 5 && pid > 4; i++)
            {
                IntPtr h = OpenProcess(0x1000, false, pid);
                if (h == IntPtr.Zero) return path;
                try
                {
                    var name = new StringBuilder(520); int size = name.Capacity;
                    if (!QueryFullProcessImageName(h, 0, name, ref size))
                    {
                        name = new StringBuilder(32768); size = name.Capacity;
                        if (!QueryFullProcessImageName(h, 0, name, ref size)) return path;
                    }
                    path = name.ToString();
                    if (!path.EndsWith("\\msedgewebview2.exe", StringComparison.OrdinalIgnoreCase)) return path;
                    var b = new IntPtr[6]; int d;
                    if (NtQueryInformationProcess(h, 0, b, IntPtr.Size * 6, out d) != 0) return path;
                    pid = (uint)b[5].ToInt64();
                }
                finally { CloseHandle(h); }
            }
            return path;
        }
    }

    class EngineError : Exception
    {
        public readonly bool Antivirus;
        public EngineError(string m, bool antivirus = false) : base(m) { Antivirus = antivirus; }
    }
}
