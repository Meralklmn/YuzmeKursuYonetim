using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.UI.Formlar.Temel;

namespace YuzmeKursu.UI.Formlar.OdemeIslemleri
{
    /// <summary>Ödemelerin listelendiği, alt satırda toplam tutarın gösterildiği sayfa.</summary>
    public class OdemeListeForm : ListeFormuTemel<Odeme>
    {
        private readonly IOdemeServis _servis;

        public OdemeListeForm(IOdemeServis servis) : base("Ödemeler")
        {
            _servis = servis;
        }

        protected override List<Odeme> VerileriGetir() => _servis.Listele();

        protected override void KolonlariOlustur(GridView view)
        {
            var tarih = view.Columns.AddVisible(nameof(Odeme.OdemeTarihi), "Tarih");
            tarih.DisplayFormat.FormatType = FormatType.DateTime;
            tarih.DisplayFormat.FormatString = "dd.MM.yyyy";
            view.Columns.AddVisible("Kayit.Ogrenci.AdSoyad", "Öğrenci");
            view.Columns.AddVisible("Kayit.KursGrubu.Ad", "Grup");
            view.Columns.AddVisible(nameof(Odeme.DonemAciklamasi), "Dönem");
            view.Columns.AddVisible(nameof(Odeme.Yontem), "Yöntem");
            var tutar = view.Columns.AddVisible(nameof(Odeme.Tutar), "Tutar");
            tutar.DisplayFormat.FormatType = FormatType.Numeric;
            tutar.DisplayFormat.FormatString = "₺#,0.##";
            tutar.AppearanceCell.Font = new Font("Segoe UI Semibold", 10f);

            // Alt satırda toplam tutar
            view.OptionsView.ShowFooter = true;
            tutar.Summary.Add(SummaryItemType.Sum, nameof(Odeme.Tutar), "Toplam: ₺{0:#,0.##}");
            view.Columns["Kayit.Ogrenci.AdSoyad"].Summary.Add(SummaryItemType.Count, nameof(Odeme.Id), "{0} ödeme");
        }

        protected override string AltBaslikMetni(int kayitSayisi)
        {
            var buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var toplam = (Grid.DataSource as List<Odeme>)?.Where(o => o.OdemeTarihi >= buAy).Sum(o => o.Tutar) ?? 0;
            return $"{kayitSayisi} ödeme kaydı  ·  {DateTime.Today:MMMM} ayında ₺{toplam:#,0} tahsil edildi";
        }

        protected override bool YeniKayitAc()
        {
            using var form = new OdemeDuzenleForm(_servis, null);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool DuzenlemeAc(Odeme kayit)
        {
            using var form = new OdemeDuzenleForm(_servis, kayit.Id);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override string SilmeOnayMetni(Odeme kayit) =>
            $"{kayit.Kayit?.Ogrenci?.AdSoyad} adına {kayit.OdemeTarihi:dd.MM.yyyy} tarihli ₺{kayit.Tutar:#,0} tutarındaki ödeme silinsin mi?";

        protected override void Sil(Odeme kayit) => _servis.Sil(kayit.Id);
    }
}
