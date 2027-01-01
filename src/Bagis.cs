// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Ücretsizdir. Dilediğiniz gibi kullanabilir, resmi paketi paylaşabilir ve kodu inceleyebilirsiniz.
// Satılması, başkasının eseri gibi gösterilmesi, sahibinin adının ya da destek bağlantısının kaldırılması veya değiştirilmesi yasaktır. Koşullar: LICENSE
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;

namespace Underpass
{
    class Bagis
    {
        public string Sayfa { get; set; }
        public Dictionary<string, string> Tutarlar { get; set; }

        [ScriptIgnore] public bool Var { get { return Sayfa != null; } }

        public string Adres(string tutar) { string a; return Tutarlar.TryGetValue(tutar, out a) ? a : Sayfa; }

        public static Bagis Coz(string json)
        {
            var b = new JavaScriptSerializer().Deserialize<Bagis>(json);
            b.Sayfa = Https(b.Sayfa);
            b.Tutarlar = (b.Tutarlar ?? new Dictionary<string, string>()).Select(x => new { x.Key, Adres = Https(x.Value) }).Where(x => x.Adres != null).ToDictionary(x => x.Key, x => x.Adres);
            return b;
        }

        static string Https(string s)
        {
            Uri u;
            return Uri.TryCreate(s, UriKind.Absolute, out u) && u.Scheme == Uri.UriSchemeHttps ? u.AbsoluteUri : null;
        }
    }
}
