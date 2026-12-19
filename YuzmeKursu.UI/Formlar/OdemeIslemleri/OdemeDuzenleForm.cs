using System.Globalization;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;
using YuzmeKursu.UI.Formlar.Temel;

namespace YuzmeKursu.UI.Formlar.OdemeIslemleri
{
    public class OdemeDuzenleForm : DuzenlemeFormuTemel
    {
        private readonly IOdemeServis _servis;
        private readonly Odeme _odeme;
        private readonly bool _yeniMi;
        private readonly Dictionary<int, decimal> _ucretler;

        private readonly LookUpEdit _lkpKayit = new();
        private readonly SpinEdit _spnTutar = new();
        private readonly DateEdit _dtTarih = new();
        private readonly ImageComboBoxEdit _cmbYontem = new();
        private readonly TextEdit _txtDonem = new();

        public OdemeDuzenleForm(IOdemeServis servis, int? odemeId)
            : base(odemeId == null ? "Ödeme Al" : "Ödeme Düzenle", 500, 360)
        {
            _servis = servis;
            _yeniMi = odemeId == null;
            _odeme = odemeId == null
                ? new Odeme()
                : servis.Getir(odemeId.Value) ?? throw new IsKuraliException("Ödeme bulunamadı.");

            var kayitlar = servis.AktifKayitlar();
            _ucretler = kayitlar.ToDictionary(k => k.Id, k => k.KursGrubu?.AylikUcret ?? 0);
            _lkpKayit.Properties.DataSource = kayitlar
                .Select(k => new { k.Id, Ogrenci = k.Ogrenci?.AdSoyad ?? "", Grup = k.KursGrubu?.Ad ?? "", Gosterim = $"{k.Ogrenci?.AdSoyad} – {k.KursGrubu?.Ad}" })
                .ToList();
            _lkpKayit.Properties.DisplayMember = "Gosterim";
            _lkpKayit.Properties.ValueMember = "Id";
            _lkpKayit.Properties.Columns.Add(new LookUpColumnInfo("Ogrenci", "Öğrenci"));
            _lkpKayit.Properties.Columns.Add(new LookUpColumnInfo("Grup", "Grup"));
            _lkpKayit.Properties.NullText = "Öğrenci seçin";
            _lkpKayit.Properties.SearchMode = SearchMode.AutoFilter;
            _lkpKayit.EditValueChanged += (s, e) =>
            {
                if (_yeniMi && _lkpKayit.EditValue is int id && _ucretler.TryGetValue(id, out var ucret))
                    _spnTutar.Value = ucret;
            };

            _spnTutar.Properties.MinValue = 0;
            _spnTutar.Properties.MaxValue = 1_000_000;
            _spnTutar.Properties.Increment = 100;
            _spnTutar.Properties.DisplayFormat.FormatString = "₺#,0.##";
            _spnTutar.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;

            _dtTarih.Properties.MaxValue = DateTime.Today;

            foreach (OdemeYontemi y in Enum.GetValues<OdemeYontemi>())
                _cmbYontem.Properties.Items.Add(new ImageComboBoxItem(y.Aciklama(), y));

            AlanEkle("Öğrenci / Grup", _lkpKayit);
            AlanEkle("Tutar", _spnTutar);
            AlanEkle("Ödeme Tarihi", _dtTarih);
            AlanEkle("Ödeme Yöntemi", _cmbYontem);
            AlanEkle("Dönem", _txtDonem);

            if (_yeniMi)
            {
                _dtTarih.DateTime = DateTime.Today;
                _cmbYontem.EditValue = OdemeYontemi.Nakit;
                _txtDonem.Text = DateTime.Today.ToString("MMMM yyyy", new CultureInfo("tr-TR"));
            }
            else
            {
                _lkpKayit.EditValue = _odeme.KayitId;
                _spnTutar.Value = _odeme.Tutar;
                _dtTarih.DateTime = _odeme.OdemeTarihi;
                _cmbYontem.EditValue = _odeme.Yontem;
                _txtDonem.Text = _odeme.DonemAciklamasi;
            }
        }

        protected override void Kaydet()
        {
            if (_lkpKayit.EditValue is not int kayitId)
                throw new IsKuraliException("Lütfen ödemeyi yapan öğrenciyi seçin.");
            if (_dtTarih.EditValue == null)
                throw new IsKuraliException("Lütfen ödeme tarihini seçin.");
            if (_cmbYontem.EditValue is not OdemeYontemi yontem)
                throw new IsKuraliException("Lütfen ödeme yöntemini seçin.");

            _odeme.KayitId = kayitId;
            _odeme.Tutar = _spnTutar.Value;
            _odeme.OdemeTarihi = _dtTarih.DateTime.Date;
            _odeme.Yontem = yontem;
            _odeme.DonemAciklamasi = string.IsNullOrWhiteSpace(_txtDonem.Text) ? null : _txtDonem.Text.Trim();
            _odeme.Kayit = null;

            if (_yeniMi)
                _servis.Ekle(_odeme);
            else
                _servis.Guncelle(_odeme);
        }
    }
}
