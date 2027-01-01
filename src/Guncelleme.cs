// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Ücretsizdir. Dilediğiniz gibi kullanabilir, resmi paketi paylaşabilir ve kodu inceleyebilirsiniz.
// Satılması, başkasının eseri gibi gösterilmesi, sahibinin adının ya da destek bağlantısının kaldırılması veya değiştirilmesi yasaktır. Koşullar: LICENSE
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace Underpass
{
    static class Guncelleme
    {
        public const string Sayfa = "https://github.com/YatkoRaca/underpass/releases/latest";

        public static Version SonSurum(string sayfa = Sayfa)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var i = (HttpWebRequest)WebRequest.Create(sayfa);
                i.Method = "HEAD"; i.AllowAutoRedirect = false; i.Timeout = 15000; i.KeepAlive = false;
                using (var c = (HttpWebResponse)i.GetResponse()) return Coz(c.Headers["Location"]);
            }
            catch (Exception e) { if (e is WebException || e is IOException) return null; throw; }
        }

        internal static Version Coz(string adres)
        {
            var m = Regex.Match(adres ?? "", @"/releases/tag/v?([0-9]{1,4}(\.[0-9]{1,4}){1,3})\z");
            return m.Success ? new Version(m.Groups[1].Value) : null;
        }
    }
}
