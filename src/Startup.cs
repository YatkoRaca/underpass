// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.Win32;

namespace Underpass
{
    class Startup
    {
        public const string LogonArg = "--logon", ElevatedArg = "--elevated", ShowEvent = @"Local\Underpass.Show";
        const string Prefix = "Underpass-";
        static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Underpass App");
        static readonly string Exe = Path.Combine(Folder, "Underpass.exe");
        static readonly string[] Files = { "WinDivert.dll", "WinDivert64.sys", "WinDivert-LICENSE.txt", "LICENSE.txt", "Underpass.exe" };

        [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int pid);
        [DllImport("wtsapi32.dll", CharSet = CharSet.Unicode)] static extern bool WTSQuerySessionInformationW(IntPtr server, int session, int info, out IntPtr value, out int size);
        [DllImport("wtsapi32.dll")] static extern void WTSFreeMemory(IntPtr p);

        static string SelfPath { get { return Assembly.GetExecutingAssembly().Location; } }
        static bool RunningFromCopy { get { return Path.GetDirectoryName(SelfPath).Equals(Folder, StringComparison.OrdinalIgnoreCase); } }

        static FileStream self;

        public static void Hold() { self = new FileStream(SelfPath, FileMode.Open, FileAccess.Read, FileShare.Read); }

        public static bool IsAdmin()
        {
            using (var k = WindowsIdentity.GetCurrent()) return new WindowsPrincipal(k).IsInRole(WindowsBuiltInRole.Administrator);
        }

        public static bool ShowRunning()
        {
            try
            {
                EventWaitHandle one;
                if (!EventWaitHandle.TryOpenExisting(ShowEvent, EventWaitHandleRights.Modify | EventWaitHandleRights.Synchronize, out one)) return false;
                using (one) { AllowSetForegroundWindow(-1); one.Set(); }
                return true;
            }
            catch (Exception e) { if (e is UnauthorizedAccessException || e is IOException || e is WaitHandleCannotBeOpenedException) return false; throw; }
        }

        public static EventWaitHandleSecurity ShowEventSecurity()
        {
            var i = new EventWaitHandleSecurity();
            i.AddAccessRule(new EventWaitHandleAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), EventWaitHandleRights.FullControl, AccessControlType.Allow));
            i.AddAccessRule(new EventWaitHandleAccessRule(Sid(), EventWaitHandleRights.Modify | EventWaitHandleRights.Synchronize, AccessControlType.Allow));
            return i;
        }

        public static void Elevate()
        {
            if (StartByTask()) return;
            try { using (Process.Start(new ProcessStartInfo(SelfPath, ElevatedArg) { Verb = "runas", UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(SelfPath) })) { } }
            catch (Win32Exception e) { if (e.NativeErrorCode != 1223) throw; }
        }

        static bool StartByTask()
        {
            try
            {
                if (!IsCopyIntact(SelfPath, Folder)) return false;
                object task = Call(Root(), "GetTask", TaskName(false));
                AllowSetForegroundWindow(-1);
                Call(task, "Run", new object[] { null });
            }
            catch (Exception) { return false; }
            for (int i = 0; i < 80; i++) { Thread.Sleep(100); if (IsShown()) return true; }
            return false;
        }

        static bool IsShown()
        {
            EventWaitHandle one;
            try { if (!EventWaitHandle.TryOpenExisting(ShowEvent, EventWaitHandleRights.Synchronize, out one)) return false; one.Dispose(); return true; }
            catch (UnauthorizedAccessException) { return true; }
        }

        internal static bool Same(string a, string b)
        {
            if (a.Equals(b, StringComparison.OrdinalIgnoreCase)) return File.Exists(a);
            return File.Exists(a) && File.Exists(b) && new FileInfo(a).Length == new FileInfo(b).Length && File.ReadAllBytes(a).SequenceEqual(File.ReadAllBytes(b));
        }

        internal static bool IsCopyIntact(string exe, string folder)
        {
            return Files.Where(name => !name.EndsWith(".txt")).All(name => Same(Path.Combine(Path.GetDirectoryName(exe), name), Path.Combine(folder, name)));
        }

        public virtual bool Exists(bool session)
        {
            try { object g = Call(Root(), "GetTask", TaskName(session)); return (bool)g.GetType().InvokeMember("Enabled", BindingFlags.GetProperty, null, g, null); }
            catch (Exception) { return false; }
        }

        public virtual void Set(bool session, bool open)
        {
            if (open)
            {
                if (!OwnsSession()) throw new InvalidOperationException(Language.Text("settingNeedsAdmin"));
                if (!SilentElevationAllowed()) throw new InvalidOperationException(Language.Text("settingNeedsUac"));
                CopyFiles();
                Remove(session);
                object task = Call(Root(), "RegisterTask", TaskName(session), Xml(session), 2, null, null, 3, Permissions());
                if (!IsProtected((string)Call(task, "GetSecurityDescriptor", 5))) { Remove(session); throw new SecurityException(TaskName(session)); }
            }
            else
            {
                Remove(session);
                if (!TaskRemains()) Clean();
            }
        }

        static void Remove(bool session)
        {
            object root = Root();
            try { Call(root, "GetTask", TaskName(session)); } catch (IOException) { return; }
            Call(root, "DeleteTask", TaskName(session), 0);
        }

        static bool SilentElevationAllowed()
        {
            using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"))
            {
                object d = k == null ? null : k.GetValue("ConsentPromptBehaviorAdmin");
                return d == null || 5.Equals(d) || 0.Equals(d);
            }
        }

        internal static bool IsProtected(string sddl)
        {
            const int WRITE_MASK = 0x2 | 0x4 | 0x10 | 0x40 | 0x100 | 0x10000 | 0x40000 | 0x80000 | 0x10000000 | 0x40000000;
            Func<SecurityIdentifier, bool> isTrusted = s => s != null && (s.IsWellKnown(WellKnownSidType.BuiltinAdministratorsSid) || s.IsWellKnown(WellKnownSidType.LocalSystemSid));
            var t = new RawSecurityDescriptor(sddl);
            return isTrusted(t.Owner) && t.DiscretionaryAcl != null && t.DiscretionaryAcl.Cast<GenericAce>().OfType<KnownAce>().All(a => a.AceType == AceType.AccessDenied || isTrusted(a.SecurityIdentifier) || (a.AccessMask & WRITE_MASK) == 0);
        }

        public virtual void Refresh()
        {
            if (RunningFromCopy || !Directory.Exists(Folder)) return;
            if (!TaskRemains()) Clean();
            else if (VersionOf(SelfPath) >= VersionOf(Exe) && !IsCopyIntact(SelfPath, Folder)) CopyFiles();
        }

        internal static Version VersionOf(string exe)
        {
            try { return AssemblyName.GetAssemblyName(exe).Version; }
            catch (Exception e) { if (e is IOException || e is BadImageFormatException) return new Version(0, 0); throw; }
        }

        static void CopyFiles()
        {
            if (RunningFromCopy) return;
            var d = new DirectoryInfo(Folder); var permission = FolderSecurity();
            if (d.Exists && (d.Attributes & FileAttributes.ReparsePoint) != 0) throw new IOException(Folder);
            if (d.Exists) d.SetAccessControl(permission); else d.Create(permission);
            string source = Path.GetDirectoryName(SelfPath), original = Path.GetDirectoryName(Log.FinalPath(self.SafeFileHandle));
            foreach (string name in Files)
            {
                string k = Path.Combine(source, name), h = Path.Combine(Folder, name);
                if (!File.Exists(k) && name.EndsWith(".txt")) continue;
                File.Delete(h + ".new");
                using (var added = new FileStream(h + ".new", FileMode.CreateNew, FileAccess.Write))
                    if (name == "Underpass.exe") { self.Position = 0; self.CopyTo(added); }
                    else using (var f = File.OpenRead(k))
                    {
                        if (original != null && !Path.Combine(original, name).Equals(Log.FinalPath(f.SafeFileHandle), StringComparison.OrdinalIgnoreCase)) throw new IOException(k);
                        f.CopyTo(added);
                    }
                File.Delete(h); File.Move(h + ".new", h);
            }
        }

        static void Clean()
        {
            if (RunningFromCopy) return;
            foreach (string name in Files) { File.Delete(Path.Combine(Folder, name)); File.Delete(Path.Combine(Folder, name + ".new")); }
            if (Directory.Exists(Folder) && !Directory.EnumerateFileSystemEntries(Folder).Any()) Directory.Delete(Folder);
        }

        internal static DirectorySecurity FolderSecurity()
        {
            var i = new DirectorySecurity();
            i.SetSecurityDescriptorSddlForm("O:BAG:BAD:P(A;OICI;FA;;;BA)(A;OICI;FA;;;SY)(A;OICI;0x1200a9;;;BU)");
            return i;
        }

        static string Permissions() { return "O:BAG:BAD:P(A;;FA;;;BA)(A;;FA;;;SY)(A;;GRGX;;;" + Sid().Value + ")"; }

        static SecurityIdentifier Sid() { using (var k = WindowsIdentity.GetCurrent()) return k.User; }
        static string TaskName(bool session) { return Prefix + (session ? "Logon-" : "Manual-") + Sid().Value; }

        internal static string Xml(bool session)
        {
            string sid = Sid().Value;
            return "<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">" +
                "<RegistrationInfo><Author>YatkoRaca</Author><Description>Underpass</Description></RegistrationInfo>" +
                "<Triggers>" + (session ? "<LogonTrigger><Enabled>true</Enabled><UserId>" + sid + "</UserId></LogonTrigger>" : "") + "</Triggers>" +
                "<Principals><Principal id=\"Author\"><UserId>" + sid + "</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>" +
                "<Settings><MultipleInstancesPolicy>Parallel</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>" +
                "<IdleSettings><StopOnIdleEnd>false</StopOnIdleEnd><RestartOnIdle>false</RestartOnIdle></IdleSettings><ExecutionTimeLimit>PT0S</ExecutionTimeLimit><Priority>5</Priority></Settings>" +
                "<Actions Context=\"Author\"><Exec><Command>" + SecurityElement.Escape(Exe) + "</Command>" + "<Arguments>" + (session ? LogonArg : ElevatedArg) + "</Arguments>" +
                "<WorkingDirectory>" + SecurityElement.Escape(Folder) + "</WorkingDirectory></Exec></Actions></Task>";
        }

        static bool OwnsSession()
        {
            using (var k = WindowsIdentity.GetCurrent()) return k.Name.Equals(SessionInfo(7) + "\\" + SessionInfo(5), StringComparison.OrdinalIgnoreCase);
        }

        static string SessionInfo(int info)
        {
            IntPtr p; int size;
            if (!WTSQuerySessionInformationW(IntPtr.Zero, -1, info, out p, out size)) return "";
            try { return Marshal.PtrToStringUni(p); } finally { WTSFreeMemory(p); }
        }

        static bool TaskRemains()
        {
            object l = Call(Root(), "GetTasks", 1);
            foreach (object g in (System.Collections.IEnumerable)l)
                if (((string)g.GetType().InvokeMember("Name", BindingFlags.GetProperty, null, g, null)).StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        internal static object Root()
        {
            object s = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("0F87369F-A4E5-4CFC-BD3E-73E6154572DD")));
            Call(s, "Connect");
            return Call(s, "GetFolder", "\\");
        }

        internal static object Call(object o, string name, params object[] d)
        {
            try { return o.GetType().InvokeMember(name, BindingFlags.InvokeMethod, null, o, d); }
            catch (TargetInvocationException e) { throw e.InnerException ?? e; }
        }
    }
}
