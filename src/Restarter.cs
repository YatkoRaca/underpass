// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Underpass
{
    class AppProcess { public uint Pid, ParentPid; public string FilePath; public DateTime Started; }

    class StuckApp
    {
        public App App; public AppProcess Root;
        public bool Alive;

        public bool Automatic(DateTime now)
        {
            if (App.Preset && App.Name == "Discord") return true;
            if (Alive || Path.GetFileName(Root.FilePath).StartsWith("RobloxStudio", StringComparison.OrdinalIgnoreCase)) return false;
            return App.Preset || now - Root.Started < TimeSpan.FromMinutes(10);
        }
    }

    static class Restarter
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct ProcessEntry
        {
            public int Size; public uint Usage, Pid; public UIntPtr HeapId; public uint ModuleId, Threads, ParentPid; public int Priority; public uint Flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string Name;
        }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct StartupInfo
        {
            public int Size; public string Reserved, Desktop, Title; public int X, Y, Width, Height, CharsX, CharsY, FillAttribute, Flags; public short Show, Extra; public IntPtr Extra2, Input, Output, Error;
        }
        [StructLayout(LayoutKind.Sequential)]
        struct StartedProcess { public IntPtr ProcessHandle, ThreadHandle; public uint Pid, Tid; }
        delegate bool WindowCallback(IntPtr h, IntPtr p);

        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint pid);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool Process32FirstW(IntPtr h, ref ProcessEntry k);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool Process32NextW(IntPtr h, ref ProcessEntry k);
        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
        [DllImport("kernel32.dll")] static extern bool GetProcessTimes(IntPtr h, out long startup, out long exitTime, out long kernelTime, out long userTime);
        [DllImport("kernel32.dll", SetLastError = true)] static extern bool TerminateProcess(IntPtr h, uint code);
        [DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr h, uint ms);
        [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
        [DllImport("advapi32.dll", SetLastError = true)] static extern bool OpenProcessToken(IntPtr h, uint access, out IntPtr token);
        [DllImport("advapi32.dll", SetLastError = true)] static extern bool DuplicateTokenEx(IntPtr k, uint access, IntPtr attribute, int level, int tokenType, out IntPtr duplicate);
        [DllImport("advapi32.dll", SetLastError = true)] static extern bool GetTokenInformation(IntPtr k, int infoClass, out int value, int size, out int returned);
        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern bool CreateProcessWithTokenW(IntPtr token, uint logonFlags, string path, StringBuilder command, uint flags, IntPtr environment, string folder, ref StartupInfo b, out StartedProcess a);
        [DllImport("userenv.dll", SetLastError = true)] internal static extern bool CreateEnvironmentBlock(out IntPtr environment, IntPtr token, bool inherit);
        [DllImport("userenv.dll")] static extern bool DestroyEnvironmentBlock(IntPtr environment);
        [DllImport("user32.dll")] static extern bool EnumWindows(WindowCallback b, IntPtr p);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, uint message, IntPtr w, IntPtr l);

        const uint QUERY_INFO = 0x1000, TERMINATE = 0x1, SYNCHRONIZE = 0x100000;
        static readonly IntPtr Invalid = new IntPtr(-1);
        const string Browsers = @"\\(chrome|brave|msedge|firefox|opera|vivaldi|browser|chromium|zen|librewolf|waterfox|iexplore)\.exe$";

        static DateTime StartTime(uint pid)
        {
            IntPtr h = pid > 4 ? OpenProcess(QUERY_INFO, false, pid) : IntPtr.Zero;
            if (h == IntPtr.Zero) return DateTime.MaxValue;
            try { long a, c, k, u; return GetProcessTimes(h, out a, out c, out k, out u) && c == 0 ? DateTime.FromFileTimeUtc(a) : DateTime.MaxValue; }
            finally { CloseHandle(h); }
        }

        static AppProcess Get(uint pid)
        {
            var at = StartTime(pid); string path = at == DateTime.MaxValue ? null : Native.ProcessPath(pid);
            return path == null ? null : new AppProcess { Pid = pid, ParentPid = Native.ParentPid(pid), FilePath = path, Started = at };
        }

        public static bool IsAlive(AppProcess i) { return StartTime(i.Pid) == i.Started; }

        public static AppProcess Root(App u, uint pid)
        {
            AppProcess root = null, parent = null;
            for (int i = 0; i < 8; i++)
            {
                var x = Get(pid);
                if (x == null || (root != null && x.Started > root.Started)) break;
                if (u.Covers(x.FilePath)) root = x;
                else if (root != null || i > 0) { parent = x; break; }
                pid = x.ParentPid;
            }
            if (root == null || Regex.IsMatch(root.FilePath, Browsers, RegexOptions.IgnoreCase) || root.FilePath.IndexOf("\\WindowsApps\\", StringComparison.OrdinalIgnoreCase) >= 0) { Log.WriteOnChange("no main process " + u.Name, root == null ? "already closed" : "browser or Store app"); return null; }
            if (parent != null && !parent.FilePath.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\", StringComparison.OrdinalIgnoreCase)) { Log.WriteOnChange("no main process " + u.Name, "started by another program: " + Path.GetFileName(parent.FilePath)); return null; }
            IntPtr k = GetToken(root);
            if (k == IntPtr.Zero) { Log.WriteOnChange("no main process " + u.Name, "runs as administrator or its identity could not be read"); return null; }
            CloseHandle(k);
            return root;
        }

        internal static IntPtr GetToken(AppProcess i)
        {
            const uint DUPLICATE = 0x2, READ_ACCESS = 0x8, LAUNCH_ACCESS = 0x18B; const int TOKEN_ELEVATION = 20;
            IntPtr h = OpenProcess(QUERY_INFO, false, i.Pid), k = IntPtr.Zero, duplicate;
            if (h == IntPtr.Zero) return IntPtr.Zero;
            try
            {
                int elevated, d;
                if (!OpenProcessToken(h, DUPLICATE | READ_ACCESS, out k) || !GetTokenInformation(k, TOKEN_ELEVATION, out elevated, 4, out d) || elevated != 0) return IntPtr.Zero;
                return DuplicateTokenEx(k, LAUNCH_ACCESS, IntPtr.Zero, 2, 1, out duplicate) ? duplicate : IntPtr.Zero;
            }
            finally { if (k != IntPtr.Zero) CloseHandle(k); CloseHandle(h); }
        }

        internal static List<AppProcess> Tree(App u, AppProcess root)
        {
            var entries = new List<ProcessEntry>();
            IntPtr h = CreateToolhelp32Snapshot(2, 0);
            if (h != Invalid)
            {
                var k = new ProcessEntry { Size = Marshal.SizeOf(typeof(ProcessEntry)) };
                for (bool var = Process32FirstW(h, ref k); var; var = Process32NextW(h, ref k)) entries.Add(k);
                CloseHandle(h);
            }
            var tree = new List<AppProcess>();
            if (IsAlive(root)) tree.Add(root);
            for (int i = 0; i < tree.Count; i++)
                foreach (var k in entries)
                {
                    if (k.ParentPid != tree[i].Pid || tree.Any(x => x.Pid == k.Pid)) continue;
                    var x2 = Get(k.Pid);
                    if (x2 != null && x2.Started >= tree[i].Started && u.Covers(x2.FilePath)) tree.Add(x2);
                }
            return tree;
        }

        static List<IntPtr> WindowsOf(List<AppProcess> tree)
        {
            var l = new List<IntPtr>();
            EnumWindows((w, p) => { uint pid; GetWindowThreadProcessId(w, out pid); if (IsWindowVisible(w) && tree.Any(x => x.Pid == pid)) l.Add(w); return true; }, IntPtr.Zero);
            return l;
        }

        internal static bool Close(App u, AppProcess root, bool force)
        {
            foreach (var w in WindowsOf(Tree(u, root))) PostMessage(w, 0x0010, IntPtr.Zero, IntPtr.Zero);
            for (int ms = 0; ms < (force ? 1500 : 6000); ms += 150)
            {
                Thread.Sleep(150);
                if (Tree(u, root).Count == 0) break;
            }
            var remaining = Tree(u, root);
            if (!force && WindowsOf(remaining).Count > 0) return false;
            foreach (var i in remaining)
            {
                IntPtr h = OpenProcess(TERMINATE | SYNCHRONIZE | QUERY_INFO, false, i.Pid);
                if (h == IntPtr.Zero) continue;
                long a, c, k, l;
                if (GetProcessTimes(h, out a, out c, out k, out l) && DateTime.FromFileTimeUtc(a) == i.Started) { TerminateProcess(h, 0); WaitForSingleObject(h, 3000); }
                CloseHandle(h);
            }
            return !remaining.Any(IsAlive);
        }

        public static bool Start(App u, AppProcess root, bool force)
        {
            IntPtr token = IsAlive(root) ? GetToken(root) : IntPtr.Zero;
            if (token == IntPtr.Zero) return false;
            IntPtr environment = IntPtr.Zero;
            try
            {
                if (!CreateEnvironmentBlock(out environment, token, false)) { environment = IntPtr.Zero; return false; }
                if (!Close(u, root, force)) return false;
                var b = new StartupInfo { Desktop = "winsta0\\default" }; b.Size = Marshal.SizeOf(b);
                StartedProcess a;
                if (!CreateProcessWithTokenW(token, 0, root.FilePath, new StringBuilder("\"" + root.FilePath + "\""), 0x400, environment, Path.GetDirectoryName(root.FilePath), ref b, out a)) return false;
                CloseHandle(a.ProcessHandle); CloseHandle(a.ThreadHandle);
                return true;
            }
            finally { if (environment != IntPtr.Zero) DestroyEnvironmentBlock(environment); CloseHandle(token); }
        }
    }
}
