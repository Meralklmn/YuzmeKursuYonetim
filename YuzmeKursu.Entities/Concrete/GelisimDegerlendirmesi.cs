using YuzmeKursu.Entities.Abstract;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Entities.Concrete
{
    /// <summary>
    /// Antrenörün öğrenci için yaptığı periyodik gelişim değerlendirmesi.
    /// Puanlar 1-10 arasıdır. Yapay zekâ modülü bu kayıtlardan yorum/öneri üretecek.
    /// </summary>
    public class GelisimDegerlendirmesi : BaseEntity
    {
        public int OgrenciId { get; set; }
        public Ogrenci? Ogrenci { get; set; }

        public int AntrenorId { get; set; }
        public Antrenor? Antrenor { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Today;

        private int _nefesPuani = 1, _kulacPuani = 1, _ayakVurusPuani = 1, _dayaniklilikPuani = 1;

        public int NefesPuani { get => _nefesPuani; set => _nefesPuani = PuanKontrol(value, "Nefes"); }
        public int KulacPuani { get => _kulacPuani; set => _kulacPuani = PuanKontrol(value, "Kulaç"); }
        public int AyakVurusPuani { get => _ayakVurusPuani; set => _ayakVurusPuani = PuanKontrol(value, "Ayak vuruşu"); }
        public int DayaniklilikPuani { get => _dayaniklilikPuani; set => _dayaniklilikPuani = PuanKontrol(value, "Dayanıklılık"); }

        /// <summary>25 metre serbest stil süresi (saniye). Ölçülmediyse boş.</summary>
        public decimal? Sure25mSaniye { get; set; }

        public SeviyeTuru OnerilenSeviye { get; set; }
        public string? AntrenorNotu { get; set; }
        public string? YapayZekaYorumu { get; set; }

        public double OrtalamaPuan => (NefesPuani + KulacPuani + AyakVurusPuani + DayaniklilikPuani) / 4.0;

        private static int PuanKontrol(int deger, string alan)
        {
            if (deger < 1 || deger > 10)
                throw new ArgumentOutOfRangeException(alan, $"{alan} puanı 1 ile 10 arasında olmalıdır.");
            return deger;
        }
    }
}
