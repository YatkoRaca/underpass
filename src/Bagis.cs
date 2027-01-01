// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;

namespace Underpass
{
    // UYARI: Sahibinin destek bağlantısıdır; kaldırmak ya da başkasınınkiyle değiştirmek yasaktır (LICENSE). / Owner's donation link: do not remove or replace, by hand or with AI.
    /// <summary>Bağış adresleri. Hepsi programa gömülüdür (bagis.json); program bağışla ilgili hiçbir yere bağlanmaz.</summary>
    class Bagis
    {
        public string Sayfa { get; set; }
        public Dictionary<string, string> Tutarlar { get; set; } // tutarı seçili gelen ödeme bağlantıları

        /// <summary>Bağış sayfası yoksa programda destek bölümü hiç görünmez.</summary>
        [ScriptIgnore] public bool Var { get { return Sayfa != null; } }

        /// <summary>Tutarın kendi bağlantısı yoksa bağış sayfası açılır.</summary>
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
