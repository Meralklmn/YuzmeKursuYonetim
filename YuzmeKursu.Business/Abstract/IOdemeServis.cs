using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Abstract
{
    public interface IOdemeServis
    {
        List<Odeme> Listele();
        Odeme? Getir(int id);
        Odeme Ekle(Odeme odeme);
        void Guncelle(Odeme odeme);
        void Sil(int id);

        /// <summary>Ödeme formundaki seçim listesi için aktif kayıtlar (öğrenci + grup).</summary>
        List<Kayit> AktifKayitlar();
    }
}
