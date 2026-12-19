using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.DataAccess.Abstract;
using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Concrete
{
    public class OdemeServis : IOdemeServis
    {
        private readonly IRepository<Odeme> _odemeRepo;
        private readonly IRepository<Kayit> _kayitRepo;

        public OdemeServis(IRepository<Odeme> odemeRepo, IRepository<Kayit> kayitRepo)
        {
            _odemeRepo = odemeRepo;
            _kayitRepo = kayitRepo;
        }

        public List<Odeme> Listele() =>
            _odemeRepo.GetirHepsi(o => o.AktifMi, o => o.Kayit!.Ogrenci!, o => o.Kayit!.KursGrubu!)
                      .OrderByDescending(o => o.OdemeTarihi)
                      .ToList();

        public Odeme? Getir(int id) => _odemeRepo.GetirId(id);

        public List<Kayit> AktifKayitlar() =>
            _kayitRepo.GetirHepsi(k => k.AktifMi, k => k.Ogrenci!, k => k.KursGrubu!)
                      .OrderBy(k => k.Ogrenci!.Ad)
                      .ToList();

        public Odeme Ekle(Odeme odeme)
        {
            Dogrula(odeme);
            return _odemeRepo.Ekle(odeme);
        }

        public void Guncelle(Odeme odeme)
        {
            Dogrula(odeme);
            _odemeRepo.Guncelle(odeme);
        }

        public void Sil(int id) => _odemeRepo.Sil(id);

        private void Dogrula(Odeme odeme)
        {
            if (odeme.KayitId <= 0)
                throw new IsKuraliException("Lütfen ödemenin ait olduğu öğrenciyi / grubu seçin.");
            if (odeme.OdemeTarihi.Date > DateTime.Today)
                throw new IsKuraliException("Ödeme tarihi bugünden ileri olamaz.");

            var kayit = _kayitRepo.GetirId(odeme.KayitId, k => k.KursGrubu!)
                ?? throw new IsKuraliException("Seçilen kayıt bulunamadı.");
            if (odeme.OdemeTarihi.Date < kayit.KayitTarihi.Date)
                throw new IsKuraliException("Ödeme tarihi, öğrencinin gruba kayıt tarihinden önce olamaz.");
            if (kayit.KursGrubu != null && odeme.Tutar > kayit.KursGrubu.AylikUcret * 12)
                throw new IsKuraliException("Tutar, grubun yıllık ücretinden fazla olamaz. Lütfen tutarı kontrol edin.");
        }
    }
}
