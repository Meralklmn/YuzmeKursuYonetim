using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Abstract
{
    public interface IOgrenciServis
    {
        List<Ogrenci> Listele(bool sadeceAktifler = true);
        Ogrenci? Getir(int id);
        List<Ogrenci> Ara(string metin);
        Ogrenci Ekle(Ogrenci ogrenci);
        void Guncelle(Ogrenci ogrenci);
        void PasifeAl(int id);
    }
}
