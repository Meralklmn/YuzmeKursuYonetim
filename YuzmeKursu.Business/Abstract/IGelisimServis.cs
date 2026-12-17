using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Abstract
{
    public interface IGelisimServis
    {
        /// <summary>Değerlendirmesi olan öğrenciler, en çok değerlendirilen önce.</summary>
        List<Ogrenci> DegerlendirilenOgrenciler();

        /// <summary>Öğrencinin değerlendirmeleri, eskiden yeniye.</summary>
        List<GelisimDegerlendirmesi> Degerlendirmeler(int ogrenciId);
    }
}
