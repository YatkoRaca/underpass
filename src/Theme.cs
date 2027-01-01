// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.Win32;

namespace Underpass
{
    static class Theme
    {
        static readonly string[,] Palette =
        {
            { "Sky",      "#CFE5F0", "#0E2434" },
            { "Underground",  "#D9E5EC", "#14303F" },
            { "SceneKey", "#F5FAFC", "#14303F" },
            { "Star",   "#00FFFFFF", "#C8DCE8" },
            { "Cloud",    "#D9FFFFFF", "#00FFFFFF" },
            { "Hill",     "#A9CDBF", "#17394B" },
            { "City",    "#93B4C6", "#132F40" },
            { "CityLight", "#FFF4C9", "#FFD27A" },
            { "Road",      "#B4C6D1", "#2B4657" },
            { "ProtectedRoad", "#A6D6C1", "#27594F" },
            { "RoadFront",   "#8CA2B0", "#0D2230" },
            { "RoadEdge", "#5C7889", "#7FA0B3" },
            { "LampHousing", "#0D2230", "#0D2230" },
            { "ShieldLine", "#FFFFFF", "#0D2230" },
            { "Wall",    "#7D94A3", "#8FA3B0" },
            { "WallDark", "#5F7988", "#6D8492" },
            { "WallLight", "#B9C9D3", "#C3D0D9" },
            { "WallShadow", "#43596A", "#4C616F" },
            { "Barrier",    "#E5383B", "#E5383B" },
            { "Limb",     "#22394A", "#EAF2F7" },
            { "SceneGreen", "#0F9D62", "#35D08C" },
            { "SceneText", "#11222E", "#EAF2F7" },
            { "Gold",    "#FFC44D", "#FFC44D" },
            { "MetalTop", "#1D1608", "#1D1608" },
            { "Background",     "#EDF2F5", "#10202C" },
            { "Surface",    "#FFFFFF", "#1A2F3E" },
            { "Hover", "#DFE8ED", "#234050" },
            { "Line",    "#CBD8E0", "#2C4757" },
            { "Slot",     "#E3EAEE", "#142633" },
            { "Text",     "#11222E", "#F2F7FA" },
            { "Muted",    "#4C616F", "#A6BAC7" },
            { "Green",    "#0B7D4E", "#35D08C" },
            { "GreenTop", "#FFFFFF", "#07301E" },
            { "GreenText", "#0A6B43", "#6FE3B0" },
            { "Lamp",    "#FFB52E", "#FFB52E" },
            { "LampHover", "#FFC75F", "#FFC75F" },
            { "LampTop", "#2A1A00", "#2A1A00" },
            { "ErrorBackground", "#FBE4E4", "#4A2529" },
            { "ErrorForeground", "#8A1C22", "#FFD9DC" },
        };

        public static bool IsDark(string choice) { return choice == "dark" || (choice != "light" && WindowsIsDark()); }

        static bool WindowsIsDark()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    return k != null && 0.Equals(k.GetValue("AppsUseLightTheme"));
            }
            catch (Exception) { return false; }
        }

        public static double TextScale()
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

        public static void Apply(Window w, bool dark)
        {
            Dictionary<string, Color> highContrast = SystemParameters.HighContrast ? HighContrastColors() : null;
            for (int i = 0; i < Palette.GetLength(0); i++)
            {
                string name = Palette[i, 0];
                var f = new SolidColorBrush(highContrast != null ? highContrast[name] : (Color)ColorConverter.ConvertFromString(Palette[i, dark ? 2 : 1]));
                f.Freeze();
                w.Resources[name] = f;
            }
            w.Resources["Metal1"] = highContrast != null ? (Brush)new SolidColorBrush(highContrast["Text"]) : new LinearGradientBrush((Color)ColorConverter.ConvertFromString("#FFD769"), (Color)ColorConverter.ConvertFromString("#D08A1E"), 90);
            w.Resources["Horizon"] = Gradient(dark ? new[] { "#00234E63", "#FF2A5D73" } : new[] { "#00EAF5FA", "#FFEAF5FA" });
            w.Resources["Sun"] = new RadialGradientBrush { Center = new Point(0.8, 1.05), GradientOrigin = new Point(0.8, 1.05), RadiusX = 0.55, RadiusY = 1.05,
                GradientStops = { ColorStop(dark ? "#FFFFB25E" : "#FFFFD27F", 0), ColorStop(dark ? "#A0F0805A" : "#90FFC9A0", 0.42), ColorStop(dark ? "#00B85C6E" : "#00FFE3CC", 1) } };
            w.Resources["DomeLine"] = Gradient(dark ? new[] { "#D035D08C", "#2035D08C" } : new[] { "#E00F9D62", "#300F9D62" });
            w.Resources["DomeInside"] = Gradient(dark ? new[] { "#3035D08C", "#0635D08C" } : new[] { "#380F9D62", "#080F9D62" });
            w.Resources["DecorVisibility"] = highContrast != null ? Visibility.Collapsed : Visibility.Visible;
            SetTitleBar(w, dark);
        }

        static GradientStop ColorStop(string color, double offset) { return new GradientStop((Color)ColorConverter.ConvertFromString(color), offset); }
        static Brush Gradient(string[] r) { return new LinearGradientBrush(new GradientStopCollection { ColorStop(r[0], 0), ColorStop(r[1], 1) }, 90); }

        static Dictionary<string, Color> HighContrastColors()
        {
            Color background = SystemColors.WindowColor, textColor = SystemColors.WindowTextColor, selected = SystemColors.HighlightColor;
            var d = new Dictionary<string, Color>();
            for (int i = 0; i < Palette.GetLength(0); i++) d[Palette[i, 0]] = background;
            foreach (string s in new[] { "Text", "Muted", "GreenText", "ErrorForeground", "Line", "RoadEdge", "Road", "WallDark", "Barrier", "Limb", "SceneText", "Gold" }) d[s] = textColor;
            d["Green"] = d["SceneGreen"] = d["Lamp"] = d["LampHover"] = selected; d["GreenTop"] = d["LampTop"] = SystemColors.HighlightTextColor;
            return d;
        }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr w, int attribute, ref int value, int size);

        static void SetTitleBar(Window w, bool dark)
        {
            IntPtr h = new WindowInteropHelper(w).Handle;
            if (h == IntPtr.Zero) return;
            const int DARK_MODE = 20, CAPTION_COLOR = 35;
            int k = dark && !SystemParameters.HighContrast ? 1 : 0, color = -1;
            if (!SystemParameters.HighContrast) { Color c = ((SolidColorBrush)w.Resources["Sky"]).Color; color = c.R | c.G << 8 | c.B << 16; }
            DwmSetWindowAttribute(h, DARK_MODE, ref k, 4);
            DwmSetWindowAttribute(h, CAPTION_COLOR, ref color, 4);
        }
    }
}
