using DevExpress.XtraGrid.Views.Grid;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.UI.Formlar.Temel;

namespace YuzmeKursu.UI.Formlar.Grup
{
    public class GrupListeForm : ListeFormuTemel<KursGrubu>
    {
        private readonly IKursGrubuServis _servis;
        private readonly IAntrenorServis _antrenorServis;

        public GrupListeForm(IKursGrubuServis servis, IAntrenorServis antrenorServis) : base("Kurs Grupları")
        {
            _servis = servis;
            _antrenorServis = antrenorServis;

            // Kontenjanı dolan grupları kırmızı göster
            View.RowCellStyle += (s, e) =>
            {
                if (View.GetRow(e.RowHandle) is KursGrubu grup && grup.DoluMu
                    && e.Column.FieldName == nameof(KursGrubu.AktifOgrenciSayisi))
                {
                    e.Appearance.ForeColor = Color.Firebrick;
                    e.Appearance.FontStyleDelta = FontStyle.Bold;
                }
            };
        }

        protected override List<KursGrubu> VerileriGetir() => _servis.Listele();

        protected override void KolonlariOlustur(GridView view)
        {
            view.Columns.AddVisible(nameof(KursGrubu.Ad), "Grup");
            view.Columns.AddVisible(nameof(KursGrubu.Seviye), "Seviye");
            view.Columns.AddVisible(nameof(KursGrubu.Gun), "Gün");
            view.Columns.AddVisible(nameof(KursGrubu.BaslangicSaati), "Saat");
            view.Columns.AddVisible(nameof(KursGrubu.SureDakika), "Süre (dk)");
            view.Columns.AddVisible("Antrenor.AdSoyad", "Antrenör");
            view.Columns.AddVisible("Havuz.Ad", "Havuz");
            view.Columns.AddVisible(nameof(KursGrubu.AktifOgrenciSayisi), "Öğrenci");
            view.Columns.AddVisible(nameof(KursGrubu.Kontenjan), "Kontenjan");
            var ucret = view.Columns.AddVisible(nameof(KursGrubu.AylikUcret), "Aylık Ücret");
            ucret.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            ucret.DisplayFormat.FormatString = "₺#,0";
        }

        protected override bool YeniKayitAc()
        {
            using var form = new GrupDuzenleForm(_servis, _antrenorServis, null);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool DuzenlemeAc(KursGrubu kayit)
        {
            using var form = new GrupDuzenleForm(_servis, _antrenorServis, kayit.Id);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override string SilmeOnayMetni(KursGrubu kayit) => $"{kayit.Ad} grubu silinsin mi?";

        protected override void Sil(KursGrubu kayit) => _servis.Sil(kayit.Id);
    }
}
