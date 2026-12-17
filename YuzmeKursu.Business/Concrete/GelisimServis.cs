using YuzmeKursu.Business.Abstract;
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
            _degerlendirmeRepo.GetirHepsi(d => d.OgrenciId == ogrenciId)
                              .OrderBy(d => d.Tarih)
                              .ToList();
    }
}
