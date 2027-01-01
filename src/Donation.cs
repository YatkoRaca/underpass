// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;

namespace Underpass
{
    class Donation
    {
        public string Page { get; set; }
        public Dictionary<string, string> Amounts { get; set; }

        [ScriptIgnore] public bool Exists { get { return Page != null; } }

        public string AddressFor(string amount) { string a; return Amounts.TryGetValue(amount, out a) ? a : Page; }

        public static Donation Parse(string json)
        {
            var b = new JavaScriptSerializer().Deserialize<Donation>(json);
            b.Page = Https(b.Page);
            b.Amounts = (b.Amounts ?? new Dictionary<string, string>()).Select(x => new { x.Key, Address = Https(x.Value) }).Where(x => x.Address != null).ToDictionary(x => x.Key, x => x.Address);
            return b;
        }

        static string Https(string s)
        {
            Uri u;
            return Uri.TryCreate(s, UriKind.Absolute, out u) && u.Scheme == Uri.UriSchemeHttps ? u.AbsoluteUri : null;
        }
    }
}
