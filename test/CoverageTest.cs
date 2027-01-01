// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Underpass
{
    static class CoverageTest
    {
        [STAThread]
        static int Main()
        {
            var connected = new HashSet<uint>(); Native.CutConnections((address, pid) => { connected.Add(pid); return false; });
            var isOn = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase); var parents = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in Process.GetProcesses()) { string y = Native.ProcessPath((uint)p.Id); if (y != null) parents[y] = Native.ProcessPath(Native.ParentPid((uint)p.Id)); if (y != null) isOn[y] = (isOn.ContainsKey(y) && isOn[y]) || connected.Contains((uint)p.Id); }
            int missed = 0;
            foreach (var b in Discovery.Scan().Concat(Settings.Defaults().Apps.Select(u => new FoundApp { App = u, Exe = "" })))
            {
                var single = new[] { b.App }; var covered = isOn.Where(x => App.Find(single, x.Key, () => parents[x.Key]) != null).ToList(); if (covered.Count == 0) continue;
                string root = b.Exe == "" ? "?" : Path.GetDirectoryName(b.Exe) + "\\";
                var outside = isOn.Where(x => x.Value && x.Key.StartsWith(root, StringComparison.OrdinalIgnoreCase) && App.Find(single, x.Key, () => parents[x.Key]) == null).Select(x => x.Key.Substring(root.Length)).ToList(); missed += outside.Count;
                Console.WriteLine((outside.Count > 0 ? "MISSED " : "passed ") + b.App.Name + ": " + string.Join(", ", covered.Select(x => Path.GetFileName(x.Key) + (x.Value ? "(linked)" : ""))) + (outside.Count > 0 ? "  outside: " + string.Join(", ", outside) : ""));
            }
            Console.WriteLine(missed == 0 ? "ALL PASSED" : missed + " EXES MISSED"); return missed;
        }
    }
}
