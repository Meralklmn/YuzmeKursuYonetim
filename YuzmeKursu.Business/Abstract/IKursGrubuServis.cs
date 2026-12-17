using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Abstract
{
    public interface IKursGrubuServis
    {
        List<KursGrubu> Listele();
        KursGrubu? Getir(int id);
        KursGrubu Ekle(KursGrubu grup);
        void Guncelle(KursGrubu grup);
        void Sil(int id);
        List<Havuz> Havuzlar();
    }
}
