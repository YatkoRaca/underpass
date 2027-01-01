// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Ücretsizdir. Dilediğiniz gibi kullanabilir, resmi paketi paylaşabilir ve kodu inceleyebilirsiniz.
// Satılması, başkasının eseri gibi gösterilmesi, sahibinin adının ya da destek bağlantısının kaldırılması veya değiştirilmesi yasaktır. Koşullar: LICENSE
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
    class Acilis
    {
        public const string OturumArg = "--oturum", YukseltArg = "--yukseltildi", OneGetir = @"Local\Underpass.OneGetir";
        const string OnEk = "Underpass-";
        static readonly string Klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Underpass App");
        static readonly string Exe = Path.Combine(Klasor, "Underpass.exe");
        static readonly string[] Dosyalar = { "WinDivert.dll", "WinDivert64.sys", "WinDivert-LICENSE.txt", "LICENSE.txt", "Underpass.exe" };

        [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int pid);
        [DllImport("wtsapi32.dll", CharSet = CharSet.Unicode)] static extern bool WTSQuerySessionInformationW(IntPtr sunucu, int oturum, int bilgi, out IntPtr deger, out int boy);
        [DllImport("wtsapi32.dll")] static extern void WTSFreeMemory(IntPtr p);

        static string Kendisi { get { return Assembly.GetExecutingAssembly().Location; } }
        static bool KopyadanCalisiyor { get { return Path.GetDirectoryName(Kendisi).Equals(Klasor, StringComparison.OrdinalIgnoreCase); } }

        static FileStream kendi;

        public static void Tut() { kendi = new FileStream(Kendisi, FileMode.Open, FileAccess.Read, FileShare.Read); }

        public static bool Yonetici()
        {
            using (var k = WindowsIdentity.GetCurrent()) return new WindowsPrincipal(k).IsInRole(WindowsBuiltInRole.Administrator);
        }

        public static bool AcikOlaniGetir()
        {
            try
            {
                EventWaitHandle one;
                if (!EventWaitHandle.TryOpenExisting(OneGetir, EventWaitHandleRights.Modify | EventWaitHandleRights.Synchronize, out one)) return false;
                using (one) { AllowSetForegroundWindow(-1); one.Set(); }
                return true;
            }
            catch (Exception e) { if (e is UnauthorizedAccessException || e is IOException || e is WaitHandleCannotBeOpenedException) return false; throw; }
        }

        public static EventWaitHandleSecurity OneGetirIzni()
        {
            var i = new EventWaitHandleSecurity();
            i.AddAccessRule(new EventWaitHandleAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), EventWaitHandleRights.FullControl, AccessControlType.Allow));
            i.AddAccessRule(new EventWaitHandleAccessRule(Sid(), EventWaitHandleRights.Modify | EventWaitHandleRights.Synchronize, AccessControlType.Allow));
            return i;
        }

        public static void Yukselt()
        {
            if (GorevleAc()) return;
            try { using (Process.Start(new ProcessStartInfo(Kendisi, YukseltArg) { Verb = "runas", UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(Kendisi) })) { } }
            catch (Win32Exception e) { if (e.NativeErrorCode != 1223) throw; }
        }

        static bool GorevleAc()
        {
            try
            {
                if (!KopyaSaglam(Kendisi, Klasor)) return false;
                object gorev = Cagir(Kok(), "GetTask", Ad(false));
                AllowSetForegroundWindow(-1);
                Cagir(gorev, "Run", new object[] { null });
            }
            catch (Exception) { return false; }
            for (int i = 0; i < 80; i++) { Thread.Sleep(100); if (AcikMi()) return true; }
            return false;
        }

        static bool AcikMi()
        {
            EventWaitHandle one;
            try { if (!EventWaitHandle.TryOpenExisting(OneGetir, EventWaitHandleRights.Synchronize, out one)) return false; one.Dispose(); return true; }
            catch (UnauthorizedAccessException) { return true; }
        }

        internal static bool Ayni(string a, string b)
        {
            if (a.Equals(b, StringComparison.OrdinalIgnoreCase)) return File.Exists(a);
            return File.Exists(a) && File.Exists(b) && new FileInfo(a).Length == new FileInfo(b).Length && File.ReadAllBytes(a).SequenceEqual(File.ReadAllBytes(b));
        }

        internal static bool KopyaSaglam(string exe, string klasor)
        {
            return Dosyalar.Where(ad => !ad.EndsWith(".txt")).All(ad => Ayni(Path.Combine(Path.GetDirectoryName(exe), ad), Path.Combine(klasor, ad)));
        }

        public virtual bool Var(bool oturum)
        {
            try { object g = Cagir(Kok(), "GetTask", Ad(oturum)); return (bool)g.GetType().InvokeMember("Enabled", BindingFlags.GetProperty, null, g, null); }
            catch (Exception) { return false; }
        }

        public virtual void Ayarla(bool oturum, bool ac)
        {
            if (ac)
            {
                if (!OturumunSahibi()) throw new InvalidOperationException(Dil.M("ayarYonetici"));
                if (!SessizYukseltmeSerbest()) throw new InvalidOperationException(Dil.M("ayarUac"));
                Kopyala();
                Sil(oturum);
                object gorev = Cagir(Kok(), "RegisterTask", Ad(oturum), Xml(oturum), 2, null, null, 3, Izinler());
                if (!Korumali((string)Cagir(gorev, "GetSecurityDescriptor", 5))) { Sil(oturum); throw new SecurityException(Ad(oturum)); }
            }
            else
            {
                Sil(oturum);
                if (!GorevKaldi()) Temizle();
            }
        }

        static void Sil(bool oturum)
        {
            object kok = Kok();
            try { Cagir(kok, "GetTask", Ad(oturum)); } catch (IOException) { return; }
            Cagir(kok, "DeleteTask", Ad(oturum), 0);
        }

        static bool SessizYukseltmeSerbest()
        {
            using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"))
            {
                object d = k == null ? null : k.GetValue("ConsentPromptBehaviorAdmin");
                return d == null || 5.Equals(d) || 0.Equals(d);
            }
        }

        internal static bool Korumali(string sddl)
        {
            const int YAZMA = 0x2 | 0x4 | 0x10 | 0x40 | 0x100 | 0x10000 | 0x40000 | 0x80000 | 0x10000000 | 0x40000000;
            Func<SecurityIdentifier, bool> yetkili = s => s != null && (s.IsWellKnown(WellKnownSidType.BuiltinAdministratorsSid) || s.IsWellKnown(WellKnownSidType.LocalSystemSid));
            var t = new RawSecurityDescriptor(sddl);
            return yetkili(t.Owner) && t.DiscretionaryAcl != null && t.DiscretionaryAcl.Cast<GenericAce>().OfType<KnownAce>().All(a => a.AceType == AceType.AccessDenied || yetkili(a.SecurityIdentifier) || (a.AccessMask & YAZMA) == 0);
        }

        public virtual void Yenile()
        {
            if (KopyadanCalisiyor || !Directory.Exists(Klasor)) return;
            if (!GorevKaldi()) Temizle();
            else if (Surum(Kendisi) >= Surum(Exe) && !KopyaSaglam(Kendisi, Klasor)) Kopyala();
        }

        internal static Version Surum(string exe)
        {
            try { return AssemblyName.GetAssemblyName(exe).Version; }
            catch (Exception e) { if (e is IOException || e is BadImageFormatException) return new Version(0, 0); throw; }
        }

        static void Kopyala()
        {
            if (KopyadanCalisiyor) return;
            var d = new DirectoryInfo(Klasor); var izin = KlasorIzni();
            if (d.Exists && (d.Attributes & FileAttributes.ReparsePoint) != 0) throw new IOException(Klasor);
            if (d.Exists) d.SetAccessControl(izin); else d.Create(izin);
            string kaynak = Path.GetDirectoryName(Kendisi), asil = Path.GetDirectoryName(Gunluk.SonYol(kendi.SafeFileHandle));
            foreach (string ad in Dosyalar)
            {
                string k = Path.Combine(kaynak, ad), h = Path.Combine(Klasor, ad);
                if (!File.Exists(k) && ad.EndsWith(".txt")) continue;
                File.Delete(h + ".yeni");
                using (var yeni = new FileStream(h + ".yeni", FileMode.CreateNew, FileAccess.Write))
                    if (ad == "Underpass.exe") { kendi.Position = 0; kendi.CopyTo(yeni); }
                    else using (var f = File.OpenRead(k))
                    {
                        if (asil != null && !Path.Combine(asil, ad).Equals(Gunluk.SonYol(f.SafeFileHandle), StringComparison.OrdinalIgnoreCase)) throw new IOException(k);
                        f.CopyTo(yeni);
                    }
                File.Delete(h); File.Move(h + ".yeni", h);
            }
        }

        static void Temizle()
        {
            if (KopyadanCalisiyor) return;
            foreach (string ad in Dosyalar) { File.Delete(Path.Combine(Klasor, ad)); File.Delete(Path.Combine(Klasor, ad + ".yeni")); }
            if (Directory.Exists(Klasor) && !Directory.EnumerateFileSystemEntries(Klasor).Any()) Directory.Delete(Klasor);
        }

        internal static DirectorySecurity KlasorIzni()
        {
            var i = new DirectorySecurity();
            i.SetSecurityDescriptorSddlForm("O:BAG:BAD:P(A;OICI;FA;;;BA)(A;OICI;FA;;;SY)(A;OICI;0x1200a9;;;BU)");
            return i;
        }

        static string Izinler() { return "O:BAG:BAD:P(A;;FA;;;BA)(A;;FA;;;SY)(A;;GRGX;;;" + Sid().Value + ")"; }

        static SecurityIdentifier Sid() { using (var k = WindowsIdentity.GetCurrent()) return k.User; }
        static string Ad(bool oturum) { return OnEk + (oturum ? "Oturum-" : "Elle-") + Sid().Value; }

        internal static string Xml(bool oturum)
        {
            string sid = Sid().Value;
            return "<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">" +
                "<RegistrationInfo><Author>YatkoRaca</Author><Description>Underpass</Description></RegistrationInfo>" +
                "<Triggers>" + (oturum ? "<LogonTrigger><Enabled>true</Enabled><UserId>" + sid + "</UserId></LogonTrigger>" : "") + "</Triggers>" +
                "<Principals><Principal id=\"Author\"><UserId>" + sid + "</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>" +
                "<Settings><MultipleInstancesPolicy>Parallel</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>" +
                "<IdleSettings><StopOnIdleEnd>false</StopOnIdleEnd><RestartOnIdle>false</RestartOnIdle></IdleSettings><ExecutionTimeLimit>PT0S</ExecutionTimeLimit><Priority>5</Priority></Settings>" +
                "<Actions Context=\"Author\"><Exec><Command>" + SecurityElement.Escape(Exe) + "</Command>" + "<Arguments>" + (oturum ? OturumArg : YukseltArg) + "</Arguments>" +
                "<WorkingDirectory>" + SecurityElement.Escape(Klasor) + "</WorkingDirectory></Exec></Actions></Task>";
        }

        static bool OturumunSahibi()
        {
            using (var k = WindowsIdentity.GetCurrent()) return k.Name.Equals(OturumBilgisi(7) + "\\" + OturumBilgisi(5), StringComparison.OrdinalIgnoreCase);
        }

        static string OturumBilgisi(int bilgi)
        {
            IntPtr p; int boy;
            if (!WTSQuerySessionInformationW(IntPtr.Zero, -1, bilgi, out p, out boy)) return "";
            try { return Marshal.PtrToStringUni(p); } finally { WTSFreeMemory(p); }
        }

        static bool GorevKaldi()
        {
            object l = Cagir(Kok(), "GetTasks", 1);
            foreach (object g in (System.Collections.IEnumerable)l)
                if (((string)g.GetType().InvokeMember("Name", BindingFlags.GetProperty, null, g, null)).StartsWith(OnEk, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        internal static object Kok()
        {
            object s = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("0F87369F-A4E5-4CFC-BD3E-73E6154572DD")));
            Cagir(s, "Connect");
            return Cagir(s, "GetFolder", "\\");
        }

        internal static object Cagir(object o, string ad, params object[] d)
        {
            try { return o.GetType().InvokeMember(ad, BindingFlags.InvokeMethod, null, o, d); }
            catch (TargetInvocationException e) { throw e.InnerException ?? e; }
        }
    }
}
