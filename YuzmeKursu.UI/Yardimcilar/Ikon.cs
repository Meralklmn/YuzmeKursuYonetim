using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace YuzmeKursu.UI.Yardimcilar
{
    /// <summary>
    /// DevExpress'in hazır SVG simge kütüphanesinden simge getirir.
    /// Örnek: Ikon.Getir("Business Objects/BO_Customer")
    /// </summary>
    public static class Ikon
    {
        public static SvgImage? Getir(string yol)
        {
            var adaylar = new[]
            {
                $"svgimages/{yol}.svg".ToLowerInvariant(),
                $"svgimages/{yol}.svg".ToLowerInvariant().Replace(" ", "%20"),
                $"SvgImages/{yol}.svg"
            };
            foreach (var aday in adaylar)
            {
                try
                {
                    var resim = ImageResourceCache.Default.GetSvgImage(aday);
                    if (resim != null)
                        return resim;
                }
                catch
                {
                    // Simge bulunamazsa sıradaki yazımı dene
                }
            }
            return null;
        }
    }
}
