using YuzmeKursu.Entities.Abstract;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Entities.Concrete
{
    public class Ogrenci : Kisi
    {
        public DateTime DogumTarihi { get; set; }
        public string? VeliAdSoyad { get; set; }
        public string? VeliTelefon { get; set; }
        public SeviyeTuru MevcutSeviye { get; set; } = SeviyeTuru.Baslangic;
        public string? SaglikNotu { get; set; }

        public int Yas
        {
            get
            {
                var bugun = DateTime.Today;
                int yas = bugun.Year - DogumTarihi.Year;
                if (DogumTarihi.Date > bugun.AddYears(-yas)) yas--;
                return yas;
            }
        }

        public bool VeliGerekliMi => Yas < 18;

        public List<Kayit> Kayitlar { get; set; } = new();
        public List<GelisimDegerlendirmesi> Degerlendirmeler { get; set; } = new();

        public override string RolAciklamasi() => $"Öğrenci ({MevcutSeviye}, {Yas} yaş)";
    }
}
