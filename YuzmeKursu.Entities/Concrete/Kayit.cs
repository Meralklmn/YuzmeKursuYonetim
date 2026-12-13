using YuzmeKursu.Entities.Abstract;

namespace YuzmeKursu.Entities.Concrete
{
    /// <summary>
    /// Öğrenci ile kurs grubu arasındaki çoka-çok ilişkiyi tutan kayıt tablosu.
    /// </summary>
    public class Kayit : BaseEntity
    {
        public int OgrenciId { get; set; }
        public Ogrenci? Ogrenci { get; set; }

        public int KursGrubuId { get; set; }
        public KursGrubu? KursGrubu { get; set; }

        public DateTime KayitTarihi { get; set; } = DateTime.Today;
        public DateTime? BitisTarihi { get; set; }

        public List<Yoklama> Yoklamalar { get; set; } = new();
        public List<Odeme> Odemeler { get; set; } = new();
    }
}
