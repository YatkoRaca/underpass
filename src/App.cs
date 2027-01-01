// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace Underpass
{
    class App
    {
        public string Name { get; set; }
        public bool Enabled { get; set; }
        public bool Preset { get; set; }
        public List<string> Paths { get; set; }
        public List<string> Files { get; set; }

        public App() { Paths = new List<string>(); Files = new List<string>(); }

        public App Copy()
        {
            return new App { Name = Name, Enabled = Enabled, Preset = Preset, Paths = new List<string>(Paths), Files = new List<string>(Files) };
        }

        public bool Covers(string exe)
        {
            foreach (string y in Paths)
                if (y.IndexOf('*') >= 0 ? Matches(exe, y, y.EndsWith("\\")) : y.EndsWith("\\") ? exe.StartsWith(y, StringComparison.OrdinalIgnoreCase) : exe.Equals(y, StringComparison.OrdinalIgnoreCase)) return true;
            string name = exe.Substring(exe.LastIndexOf('\\') + 1);
            foreach (string d in Files)
                if (Matches(name, d, false)) return true;
            return false;
        }

        static bool Matches(string text, string pattern, bool atStart)
        {
            return Regex.IsMatch(text, "^" + Regex.Escape(pattern).Replace("\\*", "[^\\\\]*") + (atStart ? "" : "$"), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        public static App Find(App[] list, string exe)
        {
            foreach (var u in list) if (u.Covers(exe)) return u;
            return null;
        }

        public static App Find(App[] list, string exe, Func<string> parentPath)
        {
            var u = Find(list, exe);
            if (u != null || list.Length == 0) return u;
            string parent = parentPath();
            return parent != null && IsBeside(exe, parent) ? Find(list, parent) : null;
        }

        internal static bool IsBeside(string exe, string parent)
        {
            string folder = parent.Substring(0, parent.LastIndexOf('\\') + 1);
            return folder.Length > 3 && exe.StartsWith(folder, StringComparison.OrdinalIgnoreCase) && exe.Substring(folder.Length).Split('\\').Length <= 4
                && !Regex.IsMatch(exe.Substring(folder.Length - 1), @"\\(steamapps|games)\\", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        public static App FromExe(string exe)
        {
            exe = Path.GetFullPath(exe);
            string opera = Path.Combine(Path.GetDirectoryName(exe), "opera.exe");
            if (Path.GetFileName(exe).Equals("launcher.exe", StringComparison.OrdinalIgnoreCase) && File.Exists(opera)) exe = opera;
            var u = new App { Name = Path.GetFileNameWithoutExtension(exe), Enabled = true };
            string folder = Path.GetDirectoryName(exe), parent = Path.GetDirectoryName(folder);
            if ((Path.GetFileName(exe).Equals("Update.exe", StringComparison.OrdinalIgnoreCase) || File.Exists(Path.Combine(folder, "Update.exe"))) &&
                Directory.Exists(folder) && Directory.GetDirectories(folder, "app-*").Length > 0 && !IsBroadFolder(folder)) return FromFolder(folder);
            string fixedTime = Regex.Match(Path.GetFileName(folder), @"^(app-|version-|(?=v?\d+\.\d))", RegexOptions.IgnoreCase).Value;
            bool versioned = parent != null && Regex.IsMatch(Path.GetFileName(folder), @"^(app-|version-|v?\d+\.\d)", RegexOptions.IgnoreCase);
            u.Paths.Add(versioned ? parent.TrimEnd('\\') + "\\" + fixedTime + "*\\" + Path.GetFileName(exe) : exe);
            if (Path.GetFileName(exe).Equals("steam.exe", StringComparison.OrdinalIgnoreCase)) u.Paths.Add(folder + "\\bin\\cef\\*\\steamwebhelper.exe");
            int epic = exe.IndexOf("\\Launcher\\", StringComparison.OrdinalIgnoreCase);
            if (epic >= 0 && Path.GetFileName(exe).Equals("EpicGamesLauncher.exe", StringComparison.OrdinalIgnoreCase)) u.Paths = new List<string> { exe.Substring(0, epic + 10) };
            return u;
        }

        public static App FromFolder(string folder)
        {
            folder = Path.GetFullPath(folder).TrimEnd('\\');
            var u = new App { Name = Path.GetFileName(folder), Enabled = true };
            u.Paths.Add(folder + "\\");
            return u;
        }

        public static bool IsSystemExe(string exe)
        {
            return exe.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\", StringComparison.OrdinalIgnoreCase)
                || Path.GetFileName(exe).Equals("Underpass.exe", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsBroadFolder(string folder)
        {
            folder = Path.GetFullPath(folder).TrimEnd('\\');
            if (folder.Length <= 2) return true;
            var wide = new List<string>();
            foreach (var k in new[] { Environment.SpecialFolder.Windows, Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86,
                Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolder.ApplicationData, Environment.SpecialFolder.UserProfile,
                Environment.SpecialFolder.CommonApplicationData, Environment.SpecialFolder.CommonProgramFiles, Environment.SpecialFolder.CommonProgramFilesX86,
                Environment.SpecialFolder.DesktopDirectory, Environment.SpecialFolder.MyDocuments })
                wide.Add(Environment.GetFolderPath(k));
            wide.Add(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\Programs");
            wide.Add(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\WindowsApps");
            wide.Add(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads");
            foreach (string g in wide)
                if (g.Length > 0 && (g.TrimEnd('\\') + "\\").StartsWith(folder + "\\", StringComparison.OrdinalIgnoreCase))
                    return true;
            return (folder + "\\").StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\", StringComparison.OrdinalIgnoreCase);
        }
    }

    class Settings
    {
        public bool IsOn { get; set; }
        public string Language { get; set; }
        public string LastSupport { get; set; }
        public string Theme { get; set; }
        public bool KeepLog { get; set; }
        public bool NoUpdateCheck { get; set; }
        public string SkippedVersion { get; set; }
        public bool EngineOn { get; set; }
        public DateTime? LastStop { get; set; }
        public List<App> Apps { get; set; }
        [ScriptIgnore] public string ReadError;

        const string RegistryPath = @"SOFTWARE\Underpass", ValueName = "Settings";

        public static Settings Read()
        {
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(RegistryPath))
                {
                    return Parse(k == null ? null : k.GetValue(ValueName) as string) ?? Defaults();
                }
            }
            catch (Exception e)
            {
                if (!(e is IOException || e is UnauthorizedAccessException || e is System.Security.SecurityException)) throw;
                var v = Defaults(); v.ReadError = Underpass.Language.Text("listUnreadable", e.Message);
                return v;
            }
        }

        public void Write()
        {
            if (ReadError != null) throw new IOException(Underpass.Language.Text("notWritten"));
            using (var k = Registry.LocalMachine.CreateSubKey(RegistryPath)) k.SetValue(ValueName, ToJson());
        }

        internal string ToJson() { return new JavaScriptSerializer().Serialize(this); }

        internal static Settings Parse(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            try
            {
                var a = new JavaScriptSerializer().Deserialize<Settings>(s);
                if (a == null || a.Apps == null) return null;
                foreach (var u in a.Apps)
                {
                    if (u == null) continue;
                    u.Paths = u.Paths ?? new List<string>(); u.Files = u.Files ?? new List<string>();
                    u.Paths.RemoveAll(Invalid); u.Files.RemoveAll(Invalid);
                }
                a.Apps.RemoveAll(u => u == null || string.IsNullOrWhiteSpace(u.Name) || u.Paths.Count + u.Files.Count == 0);
                return a;
            }
            catch (ArgumentException) { return null; }
            catch (InvalidOperationException) { return null; }
        }

        static bool Invalid(string y) { return string.IsNullOrWhiteSpace(y) || y.Length > 1024 || y.Split('*').Length > 3; }

        public static Settings Defaults()
        {
            string local = Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)) + "\\*\\AppData\\Local";
            string p64 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), p86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            var a = new Settings { IsOn = true, Apps = new List<App>() };
            a.Apps.Add(new App
            {
                Name = "Discord", Enabled = true, Preset = true,
                Paths = new List<string> { local + "\\Discord\\", local + "\\SquirrelTemp\\" },
                Files = new List<string> { "DiscordSetup*.exe" },
            });
            a.Apps.Add(new App
            {
                Name = "Roblox", Enabled = true, Preset = true,
                Paths = new List<string> { local + "\\Roblox\\", p64 + "\\Roblox\\", p86 + "\\Roblox\\" },
                Files = new List<string> { "RobloxPlayerInstaller*.exe", "RobloxPlayerLauncher*.exe", "RobloxStudioInstaller*.exe" },
            });
            return a;
        }
    }
}
