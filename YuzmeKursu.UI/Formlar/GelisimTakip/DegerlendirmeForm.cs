using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;
using YuzmeKursu.UI.Formlar.Temel;
using YuzmeKursu.UI.Yardimcilar;
using OgrenciVarligi = YuzmeKursu.Entities.Concrete.Ogrenci;
using AntrenorVarligi = YuzmeKursu.Entities.Concrete.Antrenor;

namespace YuzmeKursu.UI.Formlar.GelisimTakip
{
    /// <summary>
    /// Antrenörün öğrenci için yaptığı gelişim değerlendirmesini girme / düzenleme penceresi.
    /// Beceri puanları 1-10 arası kaydırma çubuklarıyla (TrackBarControl) verilir.
    /// </summary>
    public class DegerlendirmeForm : DuzenlemeFormuTemel
    {
        private readonly IGelisimServis _servis;
        private readonly GelisimDegerlendirmesi _kayit;
        private readonly bool _yeniMi;

        private readonly LookUpEdit _lkpOgrenci = new();
        private readonly LookUpEdit _lkpAntrenor = new();
        private readonly DateEdit _dtTarih = new();
        private readonly TrackBarControl _trkNefes = Cubuk();
        private readonly TrackBarControl _trkKulac = Cubuk();
        private readonly TrackBarControl _trkAyak = Cubuk();
        private readonly TrackBarControl _trkDayaniklilik = Cubuk();
        private readonly SpinEdit _spnSure = new();
        private readonly ImageComboBoxEdit _cmbSeviye = new();
        private readonly MemoEdit _txtNot = new();

        public DegerlendirmeForm(IGelisimServis servis, IAntrenorServis antrenorServis, int? degerlendirmeId, int? ogrenciId = null)
            : base(degerlendirmeId == null ? "Yeni Gelişim Değerlendirmesi" : "Değerlendirmeyi Düzenle", 560, 660)
        {
            _servis = servis;
            _yeniMi = degerlendirmeId == null;
            _kayit = degerlendirmeId == null
                ? new GelisimDegerlendirmesi { OgrenciId = ogrenciId ?? 0, NefesPuani = 5, KulacPuani = 5, AyakVurusPuani = 5, DayaniklilikPuani = 5 }
                : servis.Getir(degerlendirmeId.Value) ?? throw new IsKuraliException("Değerlendirme bulunamadı.");

            _lkpOgrenci.Properties.DataSource = servis.AktifOgrenciler();
            _lkpOgrenci.Properties.DisplayMember = nameof(OgrenciVarligi.AdSoyad);
            _lkpOgrenci.Properties.ValueMember = nameof(OgrenciVarligi.Id);
            _lkpOgrenci.Properties.Columns.Add(new LookUpColumnInfo(nameof(OgrenciVarligi.AdSoyad), "Öğrenci"));
            _lkpOgrenci.Properties.NullText = "Öğrenci seçin";
            _lkpOgrenci.EditValueChanged += (s, e) =>
            {
                if (_yeniMi && _lkpOgrenci.GetSelectedDataRow() is OgrenciVarligi o)
                    _cmbSeviye.EditValue = o.MevcutSeviye;
            };

            _lkpAntrenor.Properties.DataSource = antrenorServis.Listele();
            _lkpAntrenor.Properties.DisplayMember = nameof(AntrenorVarligi.AdSoyad);
            _lkpAntrenor.Properties.ValueMember = nameof(AntrenorVarligi.Id);
            _lkpAntrenor.Properties.Columns.Add(new LookUpColumnInfo(nameof(AntrenorVarligi.AdSoyad), "Antrenör"));
            _lkpAntrenor.Properties.NullText = "Antrenör seçin";

            _dtTarih.Properties.MaxValue = DateTime.Today;

            _spnSure.Properties.MinValue = 0;
            _spnSure.Properties.MaxValue = 300;
            _spnSure.Properties.Increment = 0.5m;
            _spnSure.Properties.IsFloatValue = true;
            _spnSure.Properties.NullValuePrompt = "Ölçülmediyse boş bırakın";

            Gosterim.SeviyeleriDoldur(_cmbSeviye.Properties.Items);

            AlanEkle("Öğrenci", _lkpOgrenci);
            AlanEkle("Antrenör", _lkpAntrenor);
            AlanEkle("Tarih", _dtTarih);
            AlanEkle("Nefes (1-10)", _trkNefes);
            AlanEkle("Kulaç (1-10)", _trkKulac);
            AlanEkle("Ayak vuruşu (1-10)", _trkAyak);
            AlanEkle("Dayanıklılık (1-10)", _trkDayaniklilik);
            AlanEkle("25 m süresi (sn)", _spnSure);
            AlanEkle("Önerilen seviye", _cmbSeviye);
            AlanEkle("Antrenör notu", _txtNot);

            _lkpOgrenci.EditValue = _kayit.OgrenciId > 0 ? _kayit.OgrenciId : null;
            _lkpAntrenor.EditValue = _kayit.AntrenorId > 0 ? _kayit.AntrenorId : null;
            _dtTarih.DateTime = _yeniMi ? DateTime.Today : _kayit.Tarih;
            _trkNefes.Value = _kayit.NefesPuani;
            _trkKulac.Value = _kayit.KulacPuani;
            _trkAyak.Value = _kayit.AyakVurusPuani;
            _trkDayaniklilik.Value = _kayit.DayaniklilikPuani;
            _spnSure.EditValue = _kayit.Sure25mSaniye;
            if (!_yeniMi)
                _cmbSeviye.EditValue = _kayit.OnerilenSeviye;
            _txtNot.Text = _kayit.AntrenorNotu;
        }

        private static TrackBarControl Cubuk()
        {
            var t = new TrackBarControl();
            t.Properties.Minimum = 1;
            t.Properties.Maximum = 10;
            t.Properties.TickFrequency = 1;
            t.Properties.ShowValueToolTip = true;
            t.Properties.ShowLabels = true;
            return t;
        }

        protected override void Kaydet()
        {
            if (_lkpOgrenci.EditValue is not int ogrenciId)
                throw new IsKuraliException("Lütfen bir öğrenci seçin.");
            if (_lkpAntrenor.EditValue is not int antrenorId)
                throw new IsKuraliException("Lütfen değerlendirmeyi yapan antrenörü seçin.");
            if (_dtTarih.EditValue == null)
                throw new IsKuraliException("Lütfen tarih seçin.");
            if (_cmbSeviye.EditValue is not SeviyeTuru seviye)
                throw new IsKuraliException("Lütfen önerilen seviyeyi seçin.");

            _kayit.OgrenciId = ogrenciId;
            _kayit.AntrenorId = antrenorId;
            _kayit.Tarih = _dtTarih.DateTime.Date;
            _kayit.NefesPuani = _trkNefes.Value;
            _kayit.KulacPuani = _trkKulac.Value;
            _kayit.AyakVurusPuani = _trkAyak.Value;
            _kayit.DayaniklilikPuani = _trkDayaniklilik.Value;
            _kayit.Sure25mSaniye = _spnSure.EditValue == null || _spnSure.Value == 0 ? null : _spnSure.Value;
            _kayit.OnerilenSeviye = seviye;
            _kayit.AntrenorNotu = string.IsNullOrWhiteSpace(_txtNot.Text) ? null : _txtNot.Text.Trim();
            _kayit.Ogrenci = null;
            _kayit.Antrenor = null;

            if (_yeniMi)
                _servis.Ekle(_kayit);
            else
                _servis.Guncelle(_kayit);
        }
    }
}
