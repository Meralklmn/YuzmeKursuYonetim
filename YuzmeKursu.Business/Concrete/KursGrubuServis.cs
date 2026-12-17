using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.DataAccess.Abstract;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Business.Concrete
{
    public class KursGrubuServis : IKursGrubuServis
    {
        private readonly IRepository<KursGrubu> _grupRepo;
        private readonly IRepository<Kayit> _kayitRepo;
        private readonly IRepository<Havuz> _havuzRepo;

        public KursGrubuServis(IRepository<KursGrubu> grupRepo, IRepository<Kayit> kayitRepo, IRepository<Havuz> havuzRepo)
        {
            _grupRepo = grupRepo;
            _kayitRepo = kayitRepo;
            _havuzRepo = havuzRepo;
        }

        public List<KursGrubu> Listele() =>
            _grupRepo.GetirHepsi(g => g.AktifMi, g => g.Antrenor!, g => g.Havuz!, g => g.Kayitlar)
                     .OrderBy(g => g.Gun).ThenBy(g => g.BaslangicSaati).ToList();

        public KursGrubu? Getir(int id) => _grupRepo.GetirId(id);

        public List<Havuz> Havuzlar() => _havuzRepo.GetirHepsi(h => h.AktifMi);

        public KursGrubu Ekle(KursGrubu grup)
        {
            Dogrula(grup);
            return _grupRepo.Ekle(grup);
        }

        public void Guncelle(KursGrubu grup)
        {
            Dogrula(grup);
            if (grup.Kontenjan < _kayitRepo.Say(k => k.KursGrubuId == grup.Id && k.AktifMi))
                throw new IsKuraliException("Kontenjan, gruptaki aktif öğrenci sayısından az olamaz.");
            _grupRepo.Guncelle(grup);
        }

        public void Sil(int id)
        {
            if (_kayitRepo.VarMi(k => k.KursGrubuId == id && k.AktifMi))
                throw new IsKuraliException("Bu grupta aktif kayıtlı öğrenciler var. Önce kayıtları sonlandırın.");
            _grupRepo.Sil(id);
        }

        private void Dogrula(KursGrubu grup)
        {
            if (string.IsNullOrWhiteSpace(grup.Ad))
                throw new IsKuraliException("Grup adı boş olamaz.");
            if (grup.AntrenorId <= 0)
                throw new IsKuraliException("Lütfen bir antrenör seçin.");
            if (grup.HavuzId <= 0)
                throw new IsKuraliException("Lütfen bir havuz seçin.");
            if (grup.Kontenjan < 1 || grup.Kontenjan > 30)
                throw new IsKuraliException("Kontenjan 1 ile 30 arasında olmalıdır.");
            if (grup.AylikUcret <= 0)
                throw new IsKuraliException("Aylık ücret sıfırdan büyük olmalıdır.");
            if (grup.SureDakika < 30 || grup.SureDakika > 120)
                throw new IsKuraliException("Ders süresi 30 ile 120 dakika arasında olmalıdır.");

            // Aynı havuzda, aynı gün ve saatte başka grup olamaz
            if (_grupRepo.VarMi(g => g.Id != grup.Id && g.AktifMi && g.HavuzId == grup.HavuzId
                                  && g.Gun == grup.Gun && g.BaslangicSaati == grup.BaslangicSaati))
                throw new IsKuraliException(
                    $"Seçilen havuz {grup.Gun.Aciklama()} {grup.BaslangicSaati:hh\\:mm} saatinde başka bir gruba ayrılmış.");

            // Aynı antrenör aynı gün ve saatte iki grupta olamaz
            if (_grupRepo.VarMi(g => g.Id != grup.Id && g.AktifMi && g.AntrenorId == grup.AntrenorId
                                  && g.Gun == grup.Gun && g.BaslangicSaati == grup.BaslangicSaati))
                throw new IsKuraliException("Seçilen antrenörün bu gün ve saatte başka bir dersi var.");
        }
    }
}
