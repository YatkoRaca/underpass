// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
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
    static class Language
    {
        static readonly Dictionary<string, string[]> texts = Load();
        static int index = IndexOf(null);

        static Dictionary<string, string[]> Load()
        {
            using (var o = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("languages.json")))
                return new JavaScriptSerializer().Deserialize<Dictionary<string, string[]>>(o.ReadToEnd());
        }

        public static IEnumerable<string> Keys { get { return texts.Keys; } }
        public static string[] Codes { get { return texts["code"]; } }
        public static string[] Names { get { return texts["name"]; } }
        public static string Code { get { return Codes[index]; } }
        public static bool RightToLeft { get { return Code == "ar" || Code == "fa"; } }

        public static void Select(string code) { index = IndexOf(code); }

        internal static int IndexOf(string code, string system = null)
        {
            int i = Array.IndexOf(texts["code"], code);
            if (i < 0) i = Array.IndexOf(texts["code"], system ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
            return i < 0 ? 1 : i;
        }

        public static string Text(string key, params object[] values)
        {
            string s = texts[key][index];
            return values.Length == 0 ? s : string.Format(CultureInfo.InvariantCulture, s, values);
        }
    }
}
