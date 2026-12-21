using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.DataAccess.Abstract;
using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Concrete
{
    public class GelisimServis : IGelisimServis
    {
        private readonly IRepository<Ogrenci> _ogrenciRepo;
        private readonly IRepository<GelisimDegerlendirmesi> _degerlendirmeRepo;

        public GelisimServis(IRepository<Ogrenci> ogrenciRepo, IRepository<GelisimDegerlendirmesi> degerlendirmeRepo)
        {
            _ogrenciRepo = ogrenciRepo;
            _degerlendirmeRepo = degerlendirmeRepo;
        }

        public List<Ogrenci> DegerlendirilenOgrenciler() =>
            _ogrenciRepo.GetirHepsi(o => o.AktifMi, o => o.Degerlendirmeler)
                        .OrderByDescending(o => o.Degerlendirmeler.Count)
                        .ThenBy(o => o.Ad)
                        .ToList();

        public List<GelisimDegerlendirmesi> Degerlendirmeler(int ogrenciId) =>
            _degerlendirmeRepo.GetirHepsi(d => d.OgrenciId == ogrenciId && d.AktifMi, d => d.Antrenor!)
                              .OrderBy(d => d.Tarih)
                              .ToList();

        public GelisimDegerlendirmesi? Getir(int id) => _degerlendirmeRepo.GetirId(id);

        public List<Ogrenci> AktifOgrenciler() =>
            _ogrenciRepo.GetirHepsi(o => o.AktifMi).OrderBy(o => o.Ad).ThenBy(o => o.Soyad).ToList();

        public GelisimDegerlendirmesi Ekle(GelisimDegerlendirmesi degerlendirme)
        {
            Dogrula(degerlendirme);
            return _degerlendirmeRepo.Ekle(degerlendirme);
        }

        public void Guncelle(GelisimDegerlendirmesi degerlendirme)
        {
            Dogrula(degerlendirme);
            _degerlendirmeRepo.Guncelle(degerlendirme);
        }

        public void Sil(int id) => _degerlendirmeRepo.Sil(id);

        public void YapayZekaYorumuKaydet(int ogrenciId, string yorum)
        {
            var son = _degerlendirmeRepo.GetirHepsi(d => d.OgrenciId == ogrenciId && d.AktifMi)
                                        .OrderByDescending(d => d.Tarih).FirstOrDefault()
                ?? throw new IsKuraliException("Yorumun kaydedileceği bir değerlendirme bulunamadı.");
            son.YapayZekaYorumu = yorum.Length > 4000 ? yorum[..4000] : yorum;
            _degerlendirmeRepo.Guncelle(son);
        }

        public void SeviyeGuncelle(int ogrenciId, Entities.Enums.SeviyeTuru seviye)
        {
            var ogrenci = _ogrenciRepo.GetirId(ogrenciId)
                ?? throw new IsKuraliException("Öğrenci bulunamadı.");
            ogrenci.MevcutSeviye = seviye;
            _ogrenciRepo.Guncelle(ogrenci);
        }

        private void Dogrula(GelisimDegerlendirmesi d)
        {
            if (d.OgrenciId <= 0)
                throw new IsKuraliException("Lütfen bir öğrenci seçin.");
            if (d.AntrenorId <= 0)
                throw new IsKuraliException("Lütfen değerlendirmeyi yapan antrenörü seçin.");
            if (d.Tarih.Date > DateTime.Today)
                throw new IsKuraliException("Değerlendirme tarihi bugünden ileri olamaz.");
            if (d.Sure25mSaniye is < 10 or > 300)
                throw new IsKuraliException("25 m süresi 10 ile 300 saniye arasında olmalıdır.");
            if (_degerlendirmeRepo.VarMi(x => x.OgrenciId == d.OgrenciId && x.Tarih == d.Tarih.Date && x.Id != d.Id && x.AktifMi))
                throw new IsKuraliException("Bu öğrenci için aynı tarihte zaten bir değerlendirme var.");
        }
    }
}
