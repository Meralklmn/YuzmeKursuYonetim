using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Abstract
{
    /// <summary>PDF raporlar için gerekli verileri bir araya getirir.</summary>
    public interface IRaporServis
    {
        KarneVerisi GelisimKarnesi(int ogrenciId);
    }

    /// <summary>Öğrenci gelişim karnesinin içeriği.</summary>
    public class KarneVerisi
    {
        public Ogrenci Ogrenci { get; set; } = null!;
        public List<GelisimDegerlendirmesi> Degerlendirmeler { get; set; } = new();
        public List<string> Gruplar { get; set; } = new();
        public int DevamGeldi { get; set; }
        public int DevamToplam { get; set; }
        public string? YapayZekaYorumu { get; set; }

        public double DevamOrani => DevamToplam == 0 ? 0 : (double)DevamGeldi / DevamToplam;
    }
}
