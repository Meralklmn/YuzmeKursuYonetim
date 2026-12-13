using YuzmeKursu.Entities.Abstract;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Entities.Concrete
{
    public class KursGrubu : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;
        public SeviyeTuru Seviye { get; set; }
        public DayOfWeek Gun { get; set; }
        public TimeSpan BaslangicSaati { get; set; }
        public int SureDakika { get; set; } = 60;
        public int Kontenjan { get; set; } = 10;
        public decimal AylikUcret { get; set; }

        public int AntrenorId { get; set; }
        public Antrenor? Antrenor { get; set; }

        public int HavuzId { get; set; }
        public Havuz? Havuz { get; set; }

        public List<Kayit> Kayitlar { get; set; } = new();

        public int AktifOgrenciSayisi => Kayitlar.Count(k => k.AktifMi);
        public bool DoluMu => AktifOgrenciSayisi >= Kontenjan;

        public override string ToString() => $"{Ad} - {Gun} {BaslangicSaati:hh\\:mm}";
    }
}
