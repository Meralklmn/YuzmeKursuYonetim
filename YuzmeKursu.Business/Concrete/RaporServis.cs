using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.DataAccess.Abstract;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Business.Concrete
{
    public class RaporServis : IRaporServis
    {
        private readonly IRepository<Ogrenci> _ogrenciRepo;
        private readonly IRepository<Kayit> _kayitRepo;
        private readonly IRepository<GelisimDegerlendirmesi> _degerlendirmeRepo;

        public RaporServis(IRepository<Ogrenci> ogrenciRepo, IRepository<Kayit> kayitRepo,
                           IRepository<GelisimDegerlendirmesi> degerlendirmeRepo)
        {
            _ogrenciRepo = ogrenciRepo;
            _kayitRepo = kayitRepo;
            _degerlendirmeRepo = degerlendirmeRepo;
        }

        public KarneVerisi GelisimKarnesi(int ogrenciId)
        {
            var ogrenci = _ogrenciRepo.GetirId(ogrenciId)
                ?? throw new IsKuraliException("Öğrenci bulunamadı.");
            var kayitlar = _kayitRepo.GetirHepsi(k => k.OgrenciId == ogrenciId, k => k.KursGrubu!, k => k.Yoklamalar);
            var degerlendirmeler = _degerlendirmeRepo.GetirHepsi(d => d.OgrenciId == ogrenciId && d.AktifMi, d => d.Antrenor!)
                                                     .OrderBy(d => d.Tarih).ToList();
            var yoklamalar = kayitlar.SelectMany(k => k.Yoklamalar).ToList();

            return new KarneVerisi
            {
                Ogrenci = ogrenci,
                Degerlendirmeler = degerlendirmeler,
                Gruplar = kayitlar.Where(k => k.AktifMi && k.KursGrubu != null)
                                  .Select(k => $"{k.KursGrubu!.Ad} ({k.KursGrubu.Gun.Aciklama()} {k.KursGrubu.BaslangicSaati:hh\\:mm})")
                                  .ToList(),
                DevamToplam = yoklamalar.Count,
                DevamGeldi = yoklamalar.Count(y => y.Durum is YoklamaDurumu.Geldi or YoklamaDurumu.Gec),
                YapayZekaYorumu = degerlendirmeler.LastOrDefault(d => !string.IsNullOrWhiteSpace(d.YapayZekaYorumu))?.YapayZekaYorumu
            };
        }
    }
}
