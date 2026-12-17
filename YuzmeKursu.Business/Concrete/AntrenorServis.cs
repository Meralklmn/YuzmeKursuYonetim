using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.DataAccess.Abstract;
using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Concrete
{
    public class AntrenorServis : IAntrenorServis
    {
        private readonly IRepository<Antrenor> _antrenorRepo;
        private readonly IRepository<KursGrubu> _grupRepo;

        public AntrenorServis(IRepository<Antrenor> antrenorRepo, IRepository<KursGrubu> grupRepo)
        {
            _antrenorRepo = antrenorRepo;
            _grupRepo = grupRepo;
        }

        public List<Antrenor> Listele() => _antrenorRepo.GetirHepsi(a => a.AktifMi, a => a.Gruplar);

        public Antrenor? Getir(int id) => _antrenorRepo.GetirId(id);

        public Antrenor Ekle(Antrenor antrenor)
        {
            Dogrula(antrenor);
            return _antrenorRepo.Ekle(antrenor);
        }

        public void Guncelle(Antrenor antrenor)
        {
            Dogrula(antrenor);
            _antrenorRepo.Guncelle(antrenor);
        }

        public void Sil(int id)
        {
            if (_grupRepo.VarMi(g => g.AntrenorId == id))
                throw new IsKuraliException("Bu antrenöre bağlı kurs grupları var. Önce grupları başka bir antrenöre aktarın.");
            _antrenorRepo.Sil(id);
        }

        private void Dogrula(Antrenor antrenor)
        {
            if (string.IsNullOrWhiteSpace(antrenor.Telefon))
                throw new IsKuraliException("Antrenör için telefon numarası zorunludur.");

            if (antrenor.IseBaslamaTarihi > DateTime.Today)
                throw new IsKuraliException("İşe başlama tarihi bugünden ileri olamaz.");

            if (!string.IsNullOrWhiteSpace(antrenor.LisansNo) &&
                _antrenorRepo.VarMi(a => a.LisansNo == antrenor.LisansNo && a.Id != antrenor.Id))
                throw new IsKuraliException($"{antrenor.LisansNo} lisans numarası başka bir antrenöre kayıtlı.");
        }
    }
}
