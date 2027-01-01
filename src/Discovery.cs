// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Underpass
{
    class FoundApp
    {
        public App App;
        public string Exe;
        public string Icon;
    }

    static class Discovery
    {
        static readonly Regex UnwantedExe = new Regex(@"^(unins.*|.*uninstall.*|.*setup|.*installer|update|.*_proxy|python.*|node|java.*|cmd|msiexec|wmplayer|iexplore)\.exe$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        static readonly Regex UnwantedName = new Regex(@"\b(uninstall|kald\u0131r|readme|manual)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        static readonly Regex FromMicrosoft = new Regex(@"_(8wekyb3d8bbwe|cw5n1h2txyewy)!", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        static readonly Regex ShownFromMicrosoft = new Regex(@"^(MSTeams|Microsoft\.(GamingApp|OutlookForWindows|MicrosoftOfficeHub|SkypeApp))_", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static void Start(Action<List<FoundApp>> list, Action<string, ImageSource> icon, Func<IEnumerable<string>> withoutIcon)
        {
            var t = new Thread(() =>
            {
                List<FoundApp> l;
                try { l = Scan(); } catch (Exception) { l = new List<FoundApp>(); }
                try
                {
                    list(l);
                    foreach (int delay in new[] { 0, 1500, 5000 })
                    {
                        Thread.Sleep(delay);
                        var remaining = withoutIcon().ToList();
                        if (remaining.Count == 0) break;
                        foreach (string s in remaining) { var g = GetIcon(s, 64) ?? FallbackIcon(l, s); if (g != null) icon(s, g); }
                    }
                }
                catch (OperationCanceledException) { }
            }) { IsBackground = true, Priority = ThreadPriority.BelowNormal };
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
        }

        static ImageSource FallbackIcon(List<FoundApp> l, string name)
        {
            var b = l.FirstOrDefault(x => x.Icon == name);
            string exe = b == null ? name : File.Exists(b.Exe) ? b.Exe : LocationOf(b.App);
            return string.IsNullOrEmpty(exe) ? null : GetIcon(exe, 64) ?? ExeIcon(exe, 64);
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern uint PrivateExtractIcons(string file, int index, int width, int size, out IntPtr icon, out int id, uint count, uint flags);
        [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr icon);

        internal static ImageSource ExeIcon(string exe, int size)
        {
            IntPtr h = IntPtr.Zero; int id;
            try
            {
                uint n = PrivateExtractIcons(exe, 0, size, size, out h, out id, 1, 0);
                if (n == 0 || n == uint.MaxValue || h == IntPtr.Zero) return null;
                var r = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(h, System.Windows.Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                r.Freeze();
                return r;
            }
            catch (Exception) { return null; }
            finally { if (h != IntPtr.Zero) DestroyIcon(h); }
        }

        internal static string IconSource(string path)
        {
            try
            {
                if (File.Exists(path)) return path;
                if (!Directory.Exists(path)) return null;
                var exe = new DirectoryInfo(path).GetFiles("*.exe").OrderByDescending(f => f.Length).FirstOrDefault();
                return exe == null ? null : exe.FullName;
            }
            catch (IOException) { return null; } catch (UnauthorizedAccessException) { return null; } catch (ArgumentException) { return null; }
        }

        public static List<FoundApp> Scan()
        {
            var result = new Dictionary<string, FoundApp>(StringComparer.OrdinalIgnoreCase);
            dynamic shell = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("13709620-C279-11CE-A49E-444553540000")));
            try
            {
                dynamic all = shell.NameSpace("shell:AppsFolder");
                if (all == null) AddStartMenu(result);
                else foreach (dynamic o in all.Items())
                {
                    try
                    {
                        string name = o.Name, id = o.Path;
                        string installFolder = o.ExtendedProperty("System.AppUserModel.PackageInstallPath") as string;
                        string target = o.ExtendedProperty("System.Link.TargetParsingPath") as string;
                        FoundApp b = string.IsNullOrEmpty(installFolder) ? DesktopApp(name, target) : StoreApp(name, id, installFolder);
                        if (b == null) continue;
                        b.Icon = "shell:AppsFolder\\" + id;
                        string path = b.App.Paths[0];
                        if (!result.ContainsKey(path)) result.Add(path, b);
                    }
                    catch (Exception) { }
                }
            }
            finally { Marshal.FinalReleaseComObject(shell); }
            var l = new List<FoundApp>(result.Values);
            try { AddInstalled(l); } catch (Exception) { }
            l.Sort((x, y) => string.Compare(x.App.Name, y.App.Name, StringComparison.CurrentCultureIgnoreCase));
            return l;
        }

        internal static void AddStartMenu(Dictionary<string, FoundApp> result)
        {
            foreach (var k in new[] { Environment.SpecialFolder.CommonPrograms, Environment.SpecialFolder.Programs })
                foreach (string shortcut in Shortcuts(Environment.GetFolderPath(k)))
                    try
                    {
                        string target = ShortcutTarget(shortcut);
                        var b = DesktopApp(Path.GetFileNameWithoutExtension(shortcut), target);
                        if (b == null || result.ContainsKey(b.App.Paths[0])) continue;
                        b.Icon = target;
                        result.Add(b.App.Paths[0], b);
                    }
                    catch (Exception) { }
        }

        static List<string> Shortcuts(string folder)
        {
            var l = new List<string>();
            try
            {
                l.AddRange(Directory.GetFiles(folder, "*.lnk"));
                foreach (string a in Directory.GetDirectories(folder)) l.AddRange(Shortcuts(a));
            }
            catch (IOException) { } catch (UnauthorizedAccessException) { } catch (ArgumentException) { }
            return l;
        }

        static readonly Regex UnwantedInstalled = new Regex(@"redistributable|runtime|\b(driver|s\u00FCr\u00FCc\u00FC\w*|framework|sdk|service|hizmeti|update|python|node\.js|java|jdk|jre)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        static void AddInstalled(List<FoundApp> l)
        {
            foreach (var hive in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
                foreach (var bits in new[] { RegistryView.Registry64, RegistryView.Registry32 })
                    using (var parent = RegistryKey.OpenBaseKey(hive, bits))
                    using (var k = parent.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"))
                        foreach (string n in k == null ? new string[0] : k.GetSubKeyNames())
                            try
                            {
                                using (var p = k.OpenSubKey(n))
                                {
                                    if (Convert.ToInt32(p.GetValue("SystemComponent", 0)) == 1 || p.GetValue("ParentKeyName") != null) continue;
                                    var b = Installed(p.GetValue("DisplayName") as string, p.GetValue("InstallLocation") as string, p.GetValue("DisplayIcon") as string);
                                    if (b != null && !l.Exists(x => Same(x, b))) l.Add(b);
                                }
                            }
                            catch (Exception) { }
        }

        internal static string ShortcutTarget(string shortcut)
        {
            if (shortcut.EndsWith(".url", StringComparison.OrdinalIgnoreCase))
                try { var m = new FileInfo(shortcut).Length > 65536 ? null : Regex.Match(File.ReadAllText(shortcut), @"^URL=(.*?)\s*$", RegexOptions.IgnoreCase | RegexOptions.Multiline); return m != null && m.Success ? m.Groups[1].Value : null; }
                catch (IOException) { return null; } catch (UnauthorizedAccessException) { return null; }
            dynamic shell = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("13709620-C279-11CE-A49E-444553540000")));
            try { return shell.NameSpace(Path.GetDirectoryName(shortcut)).ParseName(Path.GetFileName(shortcut)).ExtendedProperty("System.Link.TargetParsingPath") as string; }
            catch (Exception) { return null; }
            finally { Marshal.FinalReleaseComObject(shell); }
        }

        internal static FoundApp LauncherGame(string address)
        {
            string name = RegistryName(address);
            if (name == null) return null;
            foreach (var hive in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
                foreach (var bits in new[] { RegistryView.Registry64, RegistryView.Registry32 })
                    using (var parent = RegistryKey.OpenBaseKey(hive, bits))
                    using (var p = parent.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\" + name))
                    {
                        var b = p == null ? null : Installed(p.GetValue("DisplayName") as string, p.GetValue("InstallLocation") as string, p.GetValue("DisplayIcon") as string);
                        if (b != null) return b;
                    }
            return null;
        }

        internal static string RegistryName(string address)
        {
            var s = Regex.Match(address ?? "", @"^steam://rungameid/(\d+)", RegexOptions.IgnoreCase);
            if (s.Success) return "Steam App " + s.Groups[1].Value;
            var e = Regex.Match(address ?? "", @"^com\.epicgames\.launcher://apps/(?:[^?]*(?::|%3A))?([\w-]+)(\?|$)", RegexOptions.IgnoreCase);
            return e.Success ? "EpicGames-" + e.Groups[1].Value : null;
        }

        internal static bool Same(FoundApp x, FoundApp b) { return x.App.Covers(b.Exe) || b.App.Covers(x.Exe); }

        internal static FoundApp Installed(string name, string place, string icon)
        {
            if (string.IsNullOrWhiteSpace(name) || UnwantedInstalled.IsMatch(name) || UnwantedName.IsMatch(name)) return null;
            name = Regex.Replace(name, @"(\s+v?\d+(\.\d+)+)?(\s*\((x64|x86|64-bit|32-bit)\))?\s*$", "", RegexOptions.IgnoreCase).Trim();
            icon = Regex.Replace(icon ?? "", @",\s*-?\d+$", "").Trim(' ', '"'); place = (place ?? "").Trim(' ', '"');
            if (!Regex.IsMatch(icon, @"\.(exe|ico)$", RegexOptions.IgnoreCase) || !IsOnLocalDrive(icon) || !File.Exists(icon)) icon = null;
            FoundApp b;
            if (IsOnLocalDrive(place) && Directory.Exists(place) && !App.IsBroadFolder(place) && FindExe(place, 3, "") != null)
            {
                var u = App.FromFolder(place);
                b = new FoundApp { App = u, Exe = u.Paths[0] + "x.exe" };
            }
            else b = icon == null || icon.IndexOf("\\Package Cache\\", StringComparison.OrdinalIgnoreCase) >= 0 || icon.IndexOf("\\InstallShield", StringComparison.OrdinalIgnoreCase) >= 0 ? null : DesktopApp(name, icon);
            if (b == null) return null;
            b.App.Name = name; b.App.Enabled = false; b.Icon = icon ?? FindExe(place, 3, name);
            return b;
        }

        static bool IsOnLocalDrive(string path) { return Regex.IsMatch(path, @"^[A-Za-z]:\\") && new DriveInfo(path.Substring(0, 1)).DriveType == DriveType.Fixed; }

        static string FindExe(string folder, int depth, string name)
        {
            try
            {
                var exe = new DirectoryInfo(folder).GetFiles("*.exe").Where(f => !UnwantedExe.IsMatch(f.Name)).OrderByDescending(f => f.Name.StartsWith(name, StringComparison.OrdinalIgnoreCase)).ThenByDescending(f => f.Length).FirstOrDefault();
                if (exe != null) return exe.FullName;
                if (depth > 0) foreach (string a in Directory.EnumerateDirectories(folder)) { string e = FindExe(a, depth - 1, name); if (e != null) return e; }
            }
            catch (UnauthorizedAccessException) { }
            return null;
        }

        internal static string LocationOf(App u)
        {
            bool unreadable = false;
            foreach (string y in u.Paths)
                try
                {
                    if (!IsOnLocalDrive(y)) { unreadable = true; continue; }
                    foreach (string path in ExpandPath(y))
                    {
                        string e = !y.EndsWith("\\") ? (File.Exists(path) ? path : null) : Directory.Exists(path) ? FindExe(path, 3, u.Name) : null;
                        if (e != null) return e;
                    }
                }
                catch (IOException) { unreadable = true; } catch (UnauthorizedAccessException) { unreadable = true; } catch (ArgumentException) { unreadable = true; }
            return unreadable ? "" : null;
        }

        static List<string> ExpandPath(string path)
        {
            var l = new List<string> { path.Substring(0, 3) };
            foreach (string p in path.Substring(3).Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries))
                l = p.IndexOf('*') < 0 ? l.ConvertAll(k => Path.Combine(k, p)) : l.Where(Directory.Exists).SelectMany(k => Directory.GetDirectories(k, p)).ToList();
            return l;
        }

        internal static FoundApp DesktopApp(string name, string target)
        {
            if (string.IsNullOrEmpty(target) || !Regex.IsMatch(target, @"^[A-Za-z]:\\.*\.exe$", RegexOptions.IgnoreCase)) return null;
            string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\";
            if (target.StartsWith(windows, StringComparison.OrdinalIgnoreCase) || UnwantedExe.IsMatch(Path.GetFileName(target)) || UnwantedName.IsMatch(name) || !File.Exists(target)) return null;
            var u = App.FromExe(target);
            u.Name = name; u.Enabled = false;
            return new FoundApp { App = u, Exe = u.Covers(target) ? target : u.Paths[0] };
        }

        internal static FoundApp StoreApp(string name, string id, string installFolder)
        {
            if (FromMicrosoft.IsMatch(id) && !ShownFromMicrosoft.IsMatch(id)) return null;
            if (App.IsBroadFolder(installFolder)) return null;
            var u = App.FromFolder(installFolder);
            var m = Regex.Match(Path.GetFileName(installFolder), @"^([^_]+)_[^_]*_[^_]*_[^_]*_([a-z0-9]{13})$", RegexOptions.IgnoreCase);
            if (m.Success) u.Paths[0] = Path.GetDirectoryName(installFolder) + "\\" + m.Groups[1].Value + "_*_" + m.Groups[2].Value + "\\";
            u.Name = name; u.Enabled = false;
            return new FoundApp { App = u, Exe = installFolder + "\\x.exe" };
        }

        [ComImport, Guid("BCC18B79-BA16-442F-80C4-8A59C30C463B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IShellItemImageFactory { [PreserveSig] int GetImage(IconSize b, int flags, out IntPtr bitmap); }
        [StructLayout(LayoutKind.Sequential)] struct IconSize { public int Width, Height; }
        [StructLayout(LayoutKind.Sequential)]
        struct BitmapInfo { public int Size, Width, Height; public short Planes, BitCount; public int Compression, Data, X, Y, ColorsUsed, ColorsImportant, Palette; }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        static extern void SHCreateItemFromParsingName(string name, IntPtr unused, [MarshalAs(UnmanagedType.LPStruct)] Guid iid, [MarshalAs(UnmanagedType.Interface)] out IShellItemImageFactory item);
        [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr w);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr w, IntPtr dc);
        [DllImport("gdi32.dll")] static extern int GetDIBits(IntPtr dc, IntPtr bitmap, uint firstLine, uint lineCount, byte[] data, ref BitmapInfo b, uint usage);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr h);

        public static ImageSource GetIcon(string name, int size)
        {
            IShellItemImageFactory item = null; IntPtr h = IntPtr.Zero, dc = IntPtr.Zero;
            try
            {
                SHCreateItemFromParsingName(name, IntPtr.Zero, typeof(IShellItemImageFactory).GUID, out item);
                const int ICON_ONLY = 0x4;
                if (item.GetImage(new IconSize { Width = size, Height = size }, ICON_ONLY, out h) != 0 || h == IntPtr.Zero) return null;
                var b = new BitmapInfo { Size = 40, Width = size, Height = -size, Planes = 1, BitCount = 32 };
                var data = new byte[size * size * 4];
                dc = GetDC(IntPtr.Zero);
                if (GetDIBits(dc, h, 0, (uint)size, data, ref b, 0) == 0) return null;
                bool raw = false;
                for (int i = 0; i < data.Length && !raw; i += 4) raw = data[i] > data[i + 3] || data[i + 1] > data[i + 3] || data[i + 2] > data[i + 3];
                var r = BitmapSource.Create(size, size, 96, 96, raw ? PixelFormats.Bgra32 : PixelFormats.Pbgra32, null, data, size * 4);
                r.Freeze();
                return r;
            }
            catch (Exception) { return null; }
            finally
            {
                if (dc != IntPtr.Zero) ReleaseDC(IntPtr.Zero, dc);
                if (h != IntPtr.Zero) DeleteObject(h);
                if (item != null) Marshal.ReleaseComObject(item);
            }
        }
    }
}
