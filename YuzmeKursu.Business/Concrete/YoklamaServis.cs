using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.DataAccess.Abstract;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Business.Concrete
{
    public class YoklamaServis : IYoklamaServis
    {
        private readonly IRepository<Yoklama> _yoklamaRepo;
        private readonly IRepository<Kayit> _kayitRepo;
        private readonly IRepository<KursGrubu> _grupRepo;

        public YoklamaServis(IRepository<Yoklama> yoklamaRepo, IRepository<Kayit> kayitRepo, IRepository<KursGrubu> grupRepo)
        {
            _yoklamaRepo = yoklamaRepo;
            _kayitRepo = kayitRepo;
            _grupRepo = grupRepo;
        }

        public List<YoklamaSatiri> GrubunYoklamasi(int kursGrubuId, DateTime tarih)
        {
            var gun = tarih.Date;
            var kayitlar = _kayitRepo.GetirHepsi(k => k.KursGrubuId == kursGrubuId && k.AktifMi && k.KayitTarihi <= gun,
                                                 k => k.Ogrenci!, k => k.Yoklamalar);
            return kayitlar
                .Select(k =>
                {
                    var mevcut = k.Yoklamalar.FirstOrDefault(y => y.DersTarihi.Date == gun);
                    return new YoklamaSatiri
                    {
                        KayitId = k.Id,
                        OgrenciAdSoyad = k.Ogrenci?.AdSoyad ?? "",
                        Durum = mevcut?.Durum ?? YoklamaDurumu.Geldi,
                        Aciklama = mevcut?.Aciklama,
                        DahaOnceAlindi = mevcut != null
                    };
                })
                .OrderBy(s => s.OgrenciAdSoyad)
                .ToList();
        }

        public void Kaydet(int kursGrubuId, DateTime tarih, IEnumerable<YoklamaSatiri> satirlar)
        {
            var gun = tarih.Date;
            var grup = _grupRepo.GetirId(kursGrubuId)
                ?? throw new IsKuraliException("Kurs grubu bulunamadı.");

            if (gun > DateTime.Today)
                throw new IsKuraliException("İleri bir tarih için yoklama alınamaz.");
            if (gun.DayOfWeek != grup.Gun)
                throw new IsKuraliException(
                    $"{grup.Ad} grubunun dersi {grup.Gun.Aciklama()} günleri. Seçilen tarih {gun:dd.MM.yyyy} bir {gun.DayOfWeek.Aciklama()}.");

            var liste = satirlar.ToList();
            if (liste.Count == 0)
                throw new IsKuraliException("Bu grupta yoklama alınacak öğrenci yok.");

            foreach (var satir in liste)
            {
                var mevcut = _yoklamaRepo.GetirHepsi(y => y.KayitId == satir.KayitId && y.DersTarihi == gun).FirstOrDefault();
                if (mevcut == null)
                {
                    _yoklamaRepo.Ekle(new Yoklama
                    {
                        KayitId = satir.KayitId,
                        DersTarihi = gun,
                        Durum = satir.Durum,
                        Aciklama = satir.Aciklama
                    });
                }
                else
                {
                    mevcut.Durum = satir.Durum;
                    mevcut.Aciklama = satir.Aciklama;
                    _yoklamaRepo.Guncelle(mevcut);
                }
            }
        }
    }
}
