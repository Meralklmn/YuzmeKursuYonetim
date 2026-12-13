using YuzmeKursu.Entities.Abstract;

namespace YuzmeKursu.Entities.Concrete
{
    public class Havuz : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;
        public int KulvarSayisi { get; set; }
        public decimal UzunlukMetre { get; set; }
        public decimal DerinlikMetre { get; set; }

        public List<KursGrubu> Gruplar { get; set; } = new();

        public override string ToString() => Ad;
    }
}
