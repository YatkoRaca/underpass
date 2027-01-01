// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Web.Script.Serialization;

namespace Underpass
{
    /// <summary>Ekrandaki bütün yazılar diller.json'dan gelir. Her satırda diller "kod" satırındaki sırayla durur.</summary>
    static class Dil
    {
        static readonly Dictionary<string, string[]> metinler = Yukle();
        static int sira = Sira(null);

        static Dictionary<string, string[]> Yukle()
        {
            using (var o = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("diller.json")))
                return new JavaScriptSerializer().Deserialize<Dictionary<string, string[]>>(o.ReadToEnd());
        }

        public static IEnumerable<string> Anahtarlar { get { return metinler.Keys; } }
        public static string[] Kodlar { get { return metinler["kod"]; } }
        public static string[] Adlar { get { return metinler["ad"]; } }
        public static string Kod { get { return Kodlar[sira]; } }
        public static bool SagdanSola { get { return Kod == "ar" || Kod == "fa"; } }

        /// <summary>Boş ya da tanınmayan kodda Windows'un dili, o da yoksa İngilizce.</summary>
        public static void Sec(string kod) { sira = Sira(kod); }

        internal static int Sira(string kod, string sistem = null)
        {
            int i = Array.IndexOf(metinler["kod"], kod);
            if (i < 0) i = Array.IndexOf(metinler["kod"], sistem ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
            return i < 0 ? 1 : i;
        }

        public static string M(string anahtar, params object[] degerler)
        {
            string s = metinler[anahtar][sira];
            return degerler.Length == 0 ? s : string.Format(CultureInfo.InvariantCulture, s, degerler);
        }
    }
}
