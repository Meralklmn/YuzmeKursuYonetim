using DevExpress.XtraGrid.Views.Grid;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.UI.Formlar.Temel;
using OgrenciVarligi = YuzmeKursu.Entities.Concrete.Ogrenci;

namespace YuzmeKursu.UI.Formlar.Ogrenci
{
    public class OgrenciListeForm : ListeFormuTemel<OgrenciVarligi>
    {
        private readonly IOgrenciServis _servis;

        public OgrenciListeForm(IOgrenciServis servis) : base("Öğrenciler")
        {
            _servis = servis;
        }

        protected override List<OgrenciVarligi> VerileriGetir() =>
            _servis.Listele().OrderBy(o => o.Ad).ThenBy(o => o.Soyad).ToList();

        protected override void KolonlariOlustur(GridView view)
        {
            view.Columns.AddVisible(nameof(OgrenciVarligi.AdSoyad), "Ad Soyad");
            view.Columns.AddVisible(nameof(OgrenciVarligi.Yas), "Yaş");
            view.Columns.AddVisible(nameof(OgrenciVarligi.MevcutSeviye), "Seviye");
            view.Columns.AddVisible(nameof(OgrenciVarligi.Telefon), "Telefon");
            view.Columns.AddVisible(nameof(OgrenciVarligi.VeliAdSoyad), "Veli");
            view.Columns.AddVisible(nameof(OgrenciVarligi.VeliTelefon), "Veli Telefonu");
            view.Columns.AddVisible(nameof(OgrenciVarligi.SaglikNotu), "Sağlık Notu");
        }

        protected override bool YeniKayitAc()
        {
            using var form = new OgrenciDuzenleForm(_servis, null);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool DuzenlemeAc(OgrenciVarligi kayit)
        {
            using var form = new OgrenciDuzenleForm(_servis, kayit.Id);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override string SilButonMetni => "Pasife Al";

        protected override string SilmeOnayMetni(OgrenciVarligi kayit) =>
            $"{kayit.AdSoyad} pasife alınsın mı?\nGeçmiş yoklama ve ödeme kayıtları korunur.";

        protected override void Sil(OgrenciVarligi kayit) => _servis.PasifeAl(kayit.Id);
    }
}
