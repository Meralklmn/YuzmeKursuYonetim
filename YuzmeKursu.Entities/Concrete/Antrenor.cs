using YuzmeKursu.Entities.Abstract;

namespace YuzmeKursu.Entities.Concrete
{
    public class Antrenor : Kisi
    {
        public string? UzmanlikAlani { get; set; }
        public string? LisansNo { get; set; }
        public DateTime IseBaslamaTarihi { get; set; } = DateTime.Today;

        public List<KursGrubu> Gruplar { get; set; } = new();

        public override string RolAciklamasi() => $"Antrenör ({UzmanlikAlani ?? "Genel"})";
    }
}
