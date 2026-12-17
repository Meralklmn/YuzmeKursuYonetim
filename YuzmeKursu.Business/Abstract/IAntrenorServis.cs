using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Abstract
{
    public interface IAntrenorServis
    {
        List<Antrenor> Listele();
        Antrenor? Getir(int id);
        Antrenor Ekle(Antrenor antrenor);
        void Guncelle(Antrenor antrenor);
        void Sil(int id);
    }
}
