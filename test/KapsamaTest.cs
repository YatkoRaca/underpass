// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Underpass
{
    /// <summary>
    /// Bu bilgisayarda açık olan her programı listeye eklenmiş gibi dener: internete bağlanan exe'leri de kapsanıyor mu? Hiçbir
    /// şeye dokunmaz, site adı göstermez. "KACAN", uygulamanın kendi klasöründe olup bağlanan ama kapsanmayan exe demektir.
    /// </summary>
    static class KapsamaTest
    {
        [STAThread]
        static int Main()
        {
            var bagli = new HashSet<uint>(); Yerel.BaglantilariKes((adres, pid) => { bagli.Add(pid); return false; }); // yalnızca sayar, hiçbirini kesmez
            var acik = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase); var ust = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in Process.GetProcesses()) { string y = Yerel.IslemYolu((uint)p.Id); if (y != null) ust[y] = Yerel.IslemYolu(Yerel.UstIslem((uint)p.Id)); if (y != null) acik[y] = (acik.ContainsKey(y) && acik[y]) || bagli.Contains((uint)p.Id); }
            int kacan = 0;
            foreach (var b in Kesif.Tara().Concat(Ayarlar.Varsayilan().Uygulamalar.Select(u => new Bulunan { Uygulama = u, Exe = "" })))
            {
                var tek = new[] { b.Uygulama }; var kapsanan = acik.Where(x => Uygulama.Bul(tek, x.Key, () => ust[x.Key]) != null).ToList(); if (kapsanan.Count == 0) continue;
                string kok = b.Exe == "" ? "?" : Path.GetDirectoryName(b.Exe) + "\\";
                var disarida = acik.Where(x => x.Value && x.Key.StartsWith(kok, StringComparison.OrdinalIgnoreCase) && Uygulama.Bul(tek, x.Key, () => ust[x.Key]) == null).Select(x => x.Key.Substring(kok.Length)).ToList(); kacan += disarida.Count;
                Console.WriteLine((disarida.Count > 0 ? "KACAN " : "tamam ") + b.Uygulama.Ad + ": " + string.Join(", ", kapsanan.Select(x => Path.GetFileName(x.Key) + (x.Value ? "(bagli)" : ""))) + (disarida.Count > 0 ? "  disarida: " + string.Join(", ", disarida) : ""));
            }
            Console.WriteLine(kacan == 0 ? "TAMAM" : kacan + " EXE KACIYOR"); return kacan;
        }
    }
}
