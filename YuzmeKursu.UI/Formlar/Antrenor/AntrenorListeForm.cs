using DevExpress.XtraGrid.Views.Grid;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.UI.Formlar.Temel;
using AntrenorVarligi = YuzmeKursu.Entities.Concrete.Antrenor;

namespace YuzmeKursu.UI.Formlar.Antrenor
{
    public class AntrenorListeForm : ListeFormuTemel<AntrenorVarligi>
    {
        private readonly IAntrenorServis _servis;

        public AntrenorListeForm(IAntrenorServis servis) : base("Antrenörler")
        {
            _servis = servis;
        }

        protected override List<AntrenorVarligi> VerileriGetir() =>
            _servis.Listele().OrderBy(a => a.Ad).ToList();

        protected override void KolonlariOlustur(GridView view)
        {
            view.Columns.AddVisible(nameof(AntrenorVarligi.AdSoyad), "Ad Soyad");
            view.Columns.AddVisible(nameof(AntrenorVarligi.UzmanlikAlani), "Uzmanlık Alanı");
            view.Columns.AddVisible(nameof(AntrenorVarligi.LisansNo), "Lisans No");
            view.Columns.AddVisible(nameof(AntrenorVarligi.Telefon), "Telefon");
            view.Columns.AddVisible(nameof(AntrenorVarligi.Eposta), "E-posta");
            var kolon = view.Columns.AddVisible(nameof(AntrenorVarligi.IseBaslamaTarihi), "İşe Başlama");
            kolon.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            kolon.DisplayFormat.FormatString = "dd.MM.yyyy";
        }

        protected override bool YeniKayitAc()
        {
            using var form = new AntrenorDuzenleForm(_servis, null);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool DuzenlemeAc(AntrenorVarligi kayit)
        {
            using var form = new AntrenorDuzenleForm(_servis, kayit.Id);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override string SilmeOnayMetni(AntrenorVarligi kayit) => $"{kayit.AdSoyad} silinsin mi?";

        protected override void Sil(AntrenorVarligi kayit) => _servis.Sil(kayit.Id);
    }
}
