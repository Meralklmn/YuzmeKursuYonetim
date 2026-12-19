using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Business.Abstract
{
    /// <summary>Bir grubun belirli bir gündeki yoklaması.</summary>
    public interface IYoklamaServis
    {
        List<YoklamaSatiri> GrubunYoklamasi(int kursGrubuId, DateTime tarih);
        void Kaydet(int kursGrubuId, DateTime tarih, IEnumerable<YoklamaSatiri> satirlar);
    }

    /// <summary>Yoklama ekranındaki bir öğrenci satırı.</summary>
    public class YoklamaSatiri
    {
        public int KayitId { get; set; }
        public string OgrenciAdSoyad { get; set; } = string.Empty;
        public YoklamaDurumu Durum { get; set; } = YoklamaDurumu.Geldi;
        public string? Aciklama { get; set; }
        public bool DahaOnceAlindi { get; set; }
    }
}
