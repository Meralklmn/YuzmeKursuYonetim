using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.DataAccess.Abstract;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Business.Concrete
{
    /// <summary>
    /// Öğrencilerin kurs gruplarına kaydı ve kontenjan kuralları.
    /// </summary>
    public class KayitServis : IKayitServis
    {
        private readonly IRepository<Kayit> _kayitRepo;
        private readonly IRepository<KursGrubu> _grupRepo;
        private readonly IRepository<Ogrenci> _ogrenciRepo;

        public KayitServis(IRepository<Kayit> kayitRepo,
                           IRepository<KursGrubu> grupRepo,
                           IRepository<Ogrenci> ogrenciRepo)
        {
            _kayitRepo = kayitRepo;
            _grupRepo = grupRepo;
            _ogrenciRepo = ogrenciRepo;
        }

        public Kayit KayitYap(int ogrenciId, int kursGrubuId)
        {
            var ogrenci = _ogrenciRepo.GetirId(ogrenciId)
                ?? throw new IsKuraliException("Öğrenci bulunamadı.");
            if (!ogrenci.AktifMi)
                throw new IsKuraliException("Pasif durumdaki öğrenci gruba kaydedilemez.");

            var grup = _grupRepo.GetirId(kursGrubuId)
                ?? throw new IsKuraliException("Kurs grubu bulunamadı.");

            if (_kayitRepo.VarMi(k => k.OgrenciId == ogrenciId && k.KursGrubuId == kursGrubuId && k.AktifMi))
                throw new IsKuraliException($"{ogrenci.AdSoyad} zaten {grup.Ad} grubuna kayıtlı.");

            if (BosKontenjan(kursGrubuId) <= 0)
                throw new IsKuraliException($"{grup.Ad} grubunun kontenjanı dolu ({grup.Kontenjan} kişi).");

            if (Math.Abs((int)ogrenci.MevcutSeviye - (int)grup.Seviye) > 1)
                throw new IsKuraliException(
                    $"Öğrencinin seviyesi ({ogrenci.MevcutSeviye.Aciklama()}) bu grubun seviyesine ({grup.Seviye.Aciklama()}) uygun değil.");

            return _kayitRepo.Ekle(new Kayit
            {
                OgrenciId = ogrenciId,
                KursGrubuId = kursGrubuId,
                KayitTarihi = DateTime.Today
            });
        }

        public void KayitSonlandir(int kayitId)
        {
            var kayit = _kayitRepo.GetirId(kayitId)
                ?? throw new IsKuraliException("Kayıt bulunamadı.");
            kayit.AktifMi = false;
            kayit.BitisTarihi = DateTime.Today;
            _kayitRepo.Guncelle(kayit);
        }

        public List<Kayit> GrubunAktifKayitlari(int kursGrubuId) =>
            _kayitRepo.GetirHepsi(k => k.KursGrubuId == kursGrubuId && k.AktifMi, k => k.Ogrenci!);

        public int BosKontenjan(int kursGrubuId)
        {
            var grup = _grupRepo.GetirId(kursGrubuId)
                ?? throw new IsKuraliException("Kurs grubu bulunamadı.");
            int dolu = _kayitRepo.Say(k => k.KursGrubuId == kursGrubuId && k.AktifMi);
            return grup.Kontenjan - dolu;
        }
    }
}
