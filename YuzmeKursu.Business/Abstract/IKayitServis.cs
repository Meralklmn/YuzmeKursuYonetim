using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Abstract
{
    public interface IKayitServis
    {
        Kayit KayitYap(int ogrenciId, int kursGrubuId);
        void KayitSonlandir(int kayitId);
        List<Kayit> GrubunAktifKayitlari(int kursGrubuId);
        int BosKontenjan(int kursGrubuId);
    }
}
