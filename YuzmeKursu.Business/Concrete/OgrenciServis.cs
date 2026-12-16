using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.DataAccess.Abstract;
using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.Business.Concrete
{
    /// <summary>
    /// Öğrenci işlemleri ve öğrenciye ait iş kuralları.
    /// </summary>
    public class OgrenciServis : IOgrenciServis
    {
        private readonly IRepository<Ogrenci> _ogrenciRepo;

        public OgrenciServis(IRepository<Ogrenci> ogrenciRepo)
        {
            _ogrenciRepo = ogrenciRepo;
        }

        public List<Ogrenci> Listele(bool sadeceAktifler = true) =>
            sadeceAktifler
                ? _ogrenciRepo.GetirHepsi(o => o.AktifMi)
                : _ogrenciRepo.GetirHepsi();

        public Ogrenci? Getir(int id) => _ogrenciRepo.GetirId(id);

        public List<Ogrenci> Ara(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return Listele();

            var aranan = metin.Trim().ToLower();
            return Listele()
                .Where(o => o.AdSoyad.ToLower().Contains(aranan)
                         || (o.VeliAdSoyad ?? string.Empty).ToLower().Contains(aranan))
                .ToList();
        }

        public Ogrenci Ekle(Ogrenci ogrenci)
        {
            Dogrula(ogrenci);
            return _ogrenciRepo.Ekle(ogrenci);
        }

        public void Guncelle(Ogrenci ogrenci)
        {
            Dogrula(ogrenci);
            _ogrenciRepo.Guncelle(ogrenci);
        }

        /// <summary>
        /// Öğrenci silinmez, geçmiş kayıtları korunsun diye pasife alınır.
        /// </summary>
        public void PasifeAl(int id)
        {
            var ogrenci = _ogrenciRepo.GetirId(id)
                ?? throw new IsKuraliException("Öğrenci bulunamadı.");
            ogrenci.AktifMi = false;
            _ogrenciRepo.Guncelle(ogrenci);
        }

        private static void Dogrula(Ogrenci ogrenci)
        {
            if (ogrenci.DogumTarihi > DateTime.Today)
                throw new IsKuraliException("Doğum tarihi bugünden ileri olamaz.");

            if (ogrenci.Yas < 4)
                throw new IsKuraliException("Kursa 4 yaşından küçük öğrenci kaydedilemez.");

            if (ogrenci.VeliGerekliMi)
            {
                if (string.IsNullOrWhiteSpace(ogrenci.VeliAdSoyad))
                    throw new IsKuraliException("18 yaşından küçük öğrenciler için veli adı zorunludur.");
                if (string.IsNullOrWhiteSpace(ogrenci.VeliTelefon))
                    throw new IsKuraliException("18 yaşından küçük öğrenciler için veli telefonu zorunludur.");
            }
            else if (string.IsNullOrWhiteSpace(ogrenci.Telefon))
            {
                throw new IsKuraliException("Yetişkin öğrenciler için telefon numarası zorunludur.");
            }
        }
    }
}
