using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Abstract
{
    /// <summary>Ana sayfadaki özet kartlar, ders programı ve uyarılar.</summary>
    public interface IPanoServis
    {
        PanoOzeti Getir(DateTime bugun);

        /// <summary>Son N ayın her biri için derse katılım (Geldi + Geç) sayısı.</summary>
        List<(string Ay, int Katilim)> AylikKatilim(DateTime bugun, int aySayisi);
    }

    public class PanoOzeti
    {
        public int AktifOgrenci { get; set; }
        public int BuAyYeniKayit { get; set; }
        public int AktifGrup { get; set; }
        public double DolulukOrani { get; set; }
        public double DevamOrani { get; set; }
        public decimal BuAyTahsilat { get; set; }
        public int GecikenOdeme { get; set; }
        public List<KursGrubu> HaftalikProgram { get; set; } = new();
        public List<Uyari> Uyarilar { get; set; } = new();
    }

    public enum UyariTuru { Kontenjan, Devamsizlik, Odeme }

    public class Uyari
    {
        public UyariTuru Tur { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Metin { get; set; } = string.Empty;
    }
}
