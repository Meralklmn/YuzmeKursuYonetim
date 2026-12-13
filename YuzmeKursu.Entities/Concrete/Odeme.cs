using YuzmeKursu.Entities.Abstract;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Entities.Concrete
{
    public class Odeme : BaseEntity
    {
        public int KayitId { get; set; }
        public Kayit? Kayit { get; set; }

        private decimal _tutar;
        public decimal Tutar
        {
            get => _tutar;
            set
            {
                if (value <= 0) throw new ArgumentException("Ödeme tutarı sıfırdan büyük olmalıdır.");
                _tutar = value;
            }
        }

        public DateTime OdemeTarihi { get; set; } = DateTime.Today;
        public OdemeYontemi Yontem { get; set; } = OdemeYontemi.Nakit;
        public string? DonemAciklamasi { get; set; }
    }
}
