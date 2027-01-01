// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.Win32;

namespace Underpass
{
    /// <summary>Renkler. Ayarlar'daki seçime, seçilmemişse Windows'a uyar; Windows'un yüksek karşıtlığı her zaman öne geçer.</summary>
    static class Tema
    {
        // ad, açık, koyu
        static readonly string[,] Renkler =
        {
            // Sahne: açıkta gündüz, koyuda gece
            { "Gok",      "#CFE5F0", "#0E2434" }, // gökyüzü ve başlık çubuğu
            { "Yeralti",  "#D9E5EC", "#14303F" },
            { "SahneTus", "#F5FAFC", "#14303F" }, // sahnenin üstündeki düğmeler
            { "Yildiz",   "#00FFFFFF", "#C8DCE8" },
            { "Bulut",    "#D9FFFFFF", "#00FFFFFF" },
            { "Tepe",     "#A9CDBF", "#17394B" },
            { "Sehir",    "#93B4C6", "#132F40" },
            { "SehirIsik", "#FFF4C9", "#FFD27A" },
            { "Yol",      "#B4C6D1", "#2B4657" },
            { "KorumaliYol", "#A6D6C1", "#27594F" }, // kapının ötesi
            { "YolOnu",   "#8CA2B0", "#0D2230" },
            { "YolKenari", "#5C7889", "#7FA0B3" },
            { "Lambalik", "#0D2230", "#0D2230" }, // kapının ışık kutusu
            { "KalkanCizgi", "#FFFFFF", "#0D2230" },
            { "Duvar",    "#7D94A3", "#8FA3B0" },
            { "DuvarKoyu", "#5F7988", "#6D8492" },
            { "DuvarAcik", "#B9C9D3", "#C3D0D9" },
            { "DuvarGolge", "#43596A", "#4C616F" },
            { "Engel",    "#E5383B", "#E5383B" }, // kapalı kapı
            { "Uzuv",     "#22394A", "#EAF2F7" }, // yürüyenlerin kolu bacağı
            { "SahneYesil", "#0F9D62", "#35D08C" },
            { "SahneYazi", "#11222E", "#EAF2F7" },
            { "Altin",    "#FFC44D", "#FFC44D" },
            { "MetalUstu", "#1D1608", "#1D1608" }, // altın üstündeki çizgi
            // Pencere
            { "Arka",     "#EDF2F5", "#10202C" },
            { "Yuzey",    "#FFFFFF", "#1A2F3E" },
            { "Uzerinde", "#DFE8ED", "#234050" },
            { "Cizgi",    "#CBD8E0", "#2C4757" },
            { "Yuva",     "#E3EAEE", "#142633" }, // kapalı anahtarın içi
            { "Yazi",     "#11222E", "#F2F7FA" },
            { "Soluk",    "#4C616F", "#A6BAC7" },
            { "Yesil",    "#0B7D4E", "#35D08C" }, // geç: açık olan her şey
            { "YesilUstu", "#FFFFFF", "#07301E" },
            { "YesilYazi", "#0A6B43", "#6FE3B0" },
            { "Lamba",    "#FFB52E", "#FFB52E" }, // kapının lambası: bekleyen ve destek
            { "LambaUzerinde", "#FFC75F", "#FFC75F" },
            { "LambaUstu", "#2A1A00", "#2A1A00" },
            { "HataArka", "#FBE4E4", "#4A2529" },
            { "HataYazi", "#8A1C22", "#FFD9DC" },
        };

        /// <summary>Kullanıcının Ayarlar'daki seçimi: "acik", "koyu" ya da boşsa Windows nasılsa öyle.</summary>
        public static bool Koyu(string secim) { return secim == "koyu" || (secim != "acik" && WindowsKoyu()); }

        static bool WindowsKoyu()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    return k != null && 0.Equals(k.GetValue("AppsUseLightTheme"));
            }
            catch (Exception) { return false; }
        }

        /// <summary>Windows'un "metin boyutu" ayarı (1 ile 2,25 arası). WPF buna kendiliğinden uymaz.</summary>
        public static double MetinOlcegi()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Accessibility"))
                {
                    object v = k == null ? null : k.GetValue("TextScaleFactor");
                    return v is int ? Math.Max(1, Math.Min(2.25, (int)v / 100.0)) : 1;
                }
            }
            catch (Exception) { return 1; }
        }

        public static void Uygula(Window w, bool koyu)
        {
            Dictionary<string, Color> yuksek = SystemParameters.HighContrast ? YuksekKarsitlik() : null;
            for (int i = 0; i < Renkler.GetLength(0); i++)
            {
                string ad = Renkler[i, 0];
                var f = new SolidColorBrush(yuksek != null ? yuksek[ad] : (Color)ColorConverter.ConvertFromString(Renkler[i, koyu ? 2 : 1]));
                f.Freeze();
                w.Resources[ad] = f;
            }
            w.Resources["Metal1"] = yuksek != null ? (Brush)new SolidColorBrush(yuksek["Yazi"]) : new LinearGradientBrush((Color)ColorConverter.ConvertFromString("#FFD769"), (Color)ColorConverter.ConvertFromString("#D08A1E"), 90);
            // Ufuk aydınlığı, açılınca korumalı alanda ağaran gün ve kubbe
            w.Resources["Ufuk"] = Gecis(koyu ? new[] { "#00234E63", "#FF2A5D73" } : new[] { "#00EAF5FA", "#FFEAF5FA" });
            w.Resources["Gunes"] = new RadialGradientBrush { Center = new Point(0.8, 1.05), GradientOrigin = new Point(0.8, 1.05), RadiusX = 0.55, RadiusY = 1.05,
                GradientStops = { Durak(koyu ? "#FFFFB25E" : "#FFFFD27F", 0), Durak(koyu ? "#A0F0805A" : "#90FFC9A0", 0.42), Durak(koyu ? "#00B85C6E" : "#00FFE3CC", 1) } };
            w.Resources["KubbeCizgi"] = Gecis(koyu ? new[] { "#D035D08C", "#2035D08C" } : new[] { "#E00F9D62", "#300F9D62" });
            w.Resources["KubbeIci"] = Gecis(koyu ? new[] { "#3035D08C", "#0635D08C" } : new[] { "#380F9D62", "#080F9D62" });
            w.Resources["SusGorunur"] = yuksek != null ? Visibility.Collapsed : Visibility.Visible; // yüksek karşıtlıkta gökyüzü ve şehir çizilmez
            BaslikCubugu(w, koyu);
        }

        static GradientStop Durak(string renk, double yer) { return new GradientStop((Color)ColorConverter.ConvertFromString(renk), yer); }
        static Brush Gecis(string[] r) { return new LinearGradientBrush(new GradientStopCollection { Durak(r[0], 0), Durak(r[1], 1) }, 90); }

        static Dictionary<string, Color> YuksekKarsitlik()
        {
            Color arka = SystemColors.WindowColor, yazi = SystemColors.WindowTextColor, secili = SystemColors.HighlightColor;
            var d = new Dictionary<string, Color>();
            for (int i = 0; i < Renkler.GetLength(0); i++) d[Renkler[i, 0]] = arka;
            foreach (string s in new[] { "Yazi", "Soluk", "YesilYazi", "HataYazi", "Cizgi", "YolKenari", "Yol", "DuvarKoyu", "Engel", "Uzuv", "SahneYazi", "Altin" }) d[s] = yazi;
            d["Yesil"] = d["SahneYesil"] = d["Lamba"] = d["LambaUzerinde"] = secili; d["YesilUstu"] = d["LambaUstu"] = SystemColors.HighlightTextColor;
            return d;
        }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr w, int ozellik, ref int deger, int boy);

        static void BaslikCubugu(Window w, bool koyu)
        {
            IntPtr h = new WindowInteropHelper(w).Handle;
            if (h == IntPtr.Zero) return;
            const int KOYU = 20, RENK = 35; // eski Windows bunları tanımaz, çubuk olduğu gibi kalır
            int k = koyu && !SystemParameters.HighContrast ? 1 : 0, renk = -1; // -1: Windows'un kendi rengi
            if (!SystemParameters.HighContrast) { Color c = ((SolidColorBrush)w.Resources["Gok"]).Color; renk = c.R | c.G << 8 | c.B << 16; }
            DwmSetWindowAttribute(h, KOYU, ref k, 4);
            DwmSetWindowAttribute(h, RENK, ref renk, 4);
        }
    }
}
