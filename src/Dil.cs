// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Ücretsizdir. Dilediğiniz gibi kullanabilir, resmi paketi paylaşabilir ve kodu inceleyebilirsiniz.
// Satılması, başkasının eseri gibi gösterilmesi, sahibinin adının ya da destek bağlantısının kaldırılması veya değiştirilmesi yasaktır. Koşullar: LICENSE
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Web.Script.Serialization;

namespace Underpass
{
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
