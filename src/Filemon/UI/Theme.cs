using System.Windows;
using System.Windows.Media;

namespace Filemon.UI
{
    /// <summary>
    /// Filemon paleti (limon): Cloud #CDD0DB · Azul #9197AA · Sun #FFE66D · Lemon #F5CF14 · Zest #D4A600.
    /// Halka kesilmiş bir limon gibi çizilir: kabuk (Zest→Lemon), ak (Cream), dilimler (Juice→Lemon).
    /// Sarı zemin üstünde beyaz yazı okunmaz: dilim yazıları koyu (Rind).
    /// </summary>
    internal static class Theme
    {
        public static readonly Color Cloud = Color.FromRgb(0xCD, 0xD0, 0xDB);
        public static readonly Color Azul = Color.FromRgb(0x91, 0x97, 0xAA);
        public static readonly Color Sun = Color.FromRgb(0xFF, 0xE6, 0x6D);
        public static readonly Color Lemon = Color.FromRgb(0xF5, 0xCF, 0x14);
        public static readonly Color Zest = Color.FromRgb(0xD4, 0xA6, 0x00);

        // türetilmiş tonlar
        public static readonly Color SunLight = Color.FromRgb(0xFF, 0xF2, 0xA8);
        public static readonly Color LemonLight = Color.FromRgb(0xFB, 0xE0, 0x4A);
        public static readonly Color AzulLight = Color.FromRgb(0xB4, 0xB8, 0xC7);
        public static readonly Color AzulDeep = Color.FromRgb(0x5F, 0x65, 0x78);
        public static readonly Color Ink = Color.FromRgb(0x3B, 0x3F, 0x4C);      // koyu gri-mavi metin
        public static readonly Color Rind = Color.FromRgb(0x3E, 0x32, 0x00);     // dilim üstündeki koyu metin
        public static readonly Color RindSoft = Color.FromRgb(0x6B, 0x5A, 0x00);
        public static readonly Color Pith = Color.FromRgb(0xF7, 0xF5, 0xEC);     // ak kısmın en açık tonu
        public static readonly Color Cream = Color.FromRgb(0xFF, 0xFB, 0xE6);    // limon akı (krem)
        public static readonly Color CreamDeep = Color.FromRgb(0xF5, 0xEB, 0xB8);
        public static readonly Color Juice = Color.FromRgb(0xFF, 0xF3, 0xA0);    // dilimin merkeze yakın açık tonu
        public static readonly Color JuiceDeep = Color.FromRgb(0xE2, 0xB9, 0x0A); // dilimin kabuğa yakın koyu tonu
        public static readonly Color ZestDeep = Color.FromRgb(0xA6, 0x7F, 0x00);

        public static SolidColorBrush Solid(Color c, byte alpha = 0xFF)
        {
            var b = new SolidColorBrush(Color.FromArgb(alpha, c.R, c.G, c.B));
            b.Freeze();
            return b;
        }

        /// <summary>Üç duraklı mutlak radyal degrade (iç → orta → dış).</summary>
        public static Brush Radial3(double cx, double cy, double radius, Color inner, double innerStop, Color middle, double middleStop, Color outer)
        {
            var b = new RadialGradientBrush
            {
                MappingMode = BrushMappingMode.Absolute,
                Center = new Point(cx, cy),
                GradientOrigin = new Point(cx, cy),
                RadiusX = radius,
                RadiusY = radius,
            };
            b.GradientStops.Add(new GradientStop(inner, innerStop));
            b.GradientStops.Add(new GradientStop(middle, middleStop));
            b.GradientStops.Add(new GradientStop(outer, 1.0));
            b.Freeze();
            return b;
        }

        /// <summary>Merkezi (cx, cy) olan, mutlak koordinatlı radyal degrade (tüm dilimler aynı meyveden gelsin diye).</summary>
        public static Brush Radial(double cx, double cy, double radius, Color inner, Color outer, double innerStop = 0.0)
        {
            var b = new RadialGradientBrush
            {
                MappingMode = BrushMappingMode.Absolute,
                Center = new Point(cx, cy),
                GradientOrigin = new Point(cx, cy),
                RadiusX = radius,
                RadiusY = radius,
            };
            b.GradientStops.Add(new GradientStop(inner, innerStop));
            b.GradientStops.Add(new GradientStop(outer, 1.0));
            b.Freeze();
            return b;
        }
    }
}
