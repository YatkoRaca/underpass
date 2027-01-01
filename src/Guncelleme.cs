// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace Underpass
{
    /// <summary>
    /// Yeni sürüm çıkmış mı diye GitHub'daki sayfaya bakar. Hiçbir şey indirmez ve kurmaz; kullanıcıya haber verilir, indirmek ona kalır.
    /// Açılacak adres programa gömülüdür, gelen cevaptan yalnızca sürüm numarası okunur.
    /// </summary>
    static class Guncelleme
    {
        public const string Sayfa = "https://github.com/YatkoRaca/underpass/releases/latest";

        /// <summary>Yayımlanmış son sürüm. Bağlantı ya da yayımlanmış sürüm yoksa null.</summary>
        public static Version SonSurum(string sayfa = Sayfa)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var i = (HttpWebRequest)WebRequest.Create(sayfa);
                i.Method = "HEAD"; i.AllowAutoRedirect = false; i.Timeout = 15000; i.KeepAlive = false;
                using (var c = (HttpWebResponse)i.GetResponse()) return Coz(c.Headers["Location"]); // GitHub son sürümün sayfasına yönlendirir
            }
            catch (Exception e) { if (e is WebException || e is IOException) return null; throw; }
        }

        /// <summary>".../releases/tag/v1.2" adresindeki sürüm; başka türlüyse null.</summary>
        internal static Version Coz(string adres)
        {
            var m = Regex.Match(adres ?? "", @"/releases/tag/v?([0-9]{1,4}(\.[0-9]{1,4}){1,3})\z");
            return m.Success ? new Version(m.Groups[1].Value) : null;
        }
    }
}
