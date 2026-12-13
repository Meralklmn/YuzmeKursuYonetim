using YuzmeKursu.Entities.Abstract;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Entities.Concrete
{
    public class Yoklama : BaseEntity
    {
        public int KayitId { get; set; }
        public Kayit? Kayit { get; set; }

        public DateTime DersTarihi { get; set; } = DateTime.Today;
        public YoklamaDurumu Durum { get; set; } = YoklamaDurumu.Geldi;
        public string? Aciklama { get; set; }
    }
}
