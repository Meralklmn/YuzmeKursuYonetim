using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Abstract
{
    public interface IGelisimServis
    {
        /// <summary>Değerlendirmesi olan öğrenciler, en çok değerlendirilen önce.</summary>
        List<Ogrenci> DegerlendirilenOgrenciler();

        /// <summary>Öğrencinin değerlendirmeleri, eskiden yeniye.</summary>
        List<GelisimDegerlendirmesi> Degerlendirmeler(int ogrenciId);

        GelisimDegerlendirmesi? Getir(int id);
        GelisimDegerlendirmesi Ekle(GelisimDegerlendirmesi degerlendirme);
        void Guncelle(GelisimDegerlendirmesi degerlendirme);
        void Sil(int id);

        /// <summary>Yapay zekâ yorumunu öğrencinin en son değerlendirmesine kaydeder.</summary>
        void YapayZekaYorumuKaydet(int ogrenciId, string yorum);

        /// <summary>Öğrencinin mevcut seviyesini günceller.</summary>
        void SeviyeGuncelle(int ogrenciId, Entities.Enums.SeviyeTuru seviye);

        /// <summary>Değerlendirme formu için tüm aktif öğrenciler.</summary>
        List<Ogrenci> AktifOgrenciler();
    }
}
