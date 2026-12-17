using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;
using YuzmeKursu.UI.Formlar.Temel;
using YuzmeKursu.UI.Yardimcilar;
using AntrenorVarligi = YuzmeKursu.Entities.Concrete.Antrenor;

namespace YuzmeKursu.UI.Formlar.Grup
{
    public class GrupDuzenleForm : DuzenlemeFormuTemel
    {
        private readonly IKursGrubuServis _servis;
        private readonly KursGrubu _grup;
        private readonly bool _yeniMi;

        private readonly TextEdit _txtAd = new();
        private readonly ImageComboBoxEdit _cmbSeviye = new();
        private readonly ImageComboBoxEdit _cmbGun = new();
        private readonly TimeEdit _tmSaat = new();
        private readonly SpinEdit _spnSure = new();
        private readonly SpinEdit _spnKontenjan = new();
        private readonly SpinEdit _spnUcret = new();
        private readonly LookUpEdit _lkpAntrenor = new();
        private readonly LookUpEdit _lkpHavuz = new();

        public GrupDuzenleForm(IKursGrubuServis servis, IAntrenorServis antrenorServis, int? grupId)
            : base(grupId == null ? "Yeni Kurs Grubu" : "Kurs Grubu Düzenle", 480, 470)
        {
            _servis = servis;
            _yeniMi = grupId == null;
            _grup = grupId == null
                ? new KursGrubu { Gun = DayOfWeek.Monday, BaslangicSaati = new TimeSpan(10, 0, 0) }
                : servis.Getir(grupId.Value) ?? throw new IsKuraliException("Kurs grubu bulunamadı.");

            Gosterim.SeviyeleriDoldur(_cmbSeviye.Properties.Items);
            Gosterim.GunleriDoldur(_cmbGun.Properties.Items);

            _tmSaat.Properties.DisplayFormat.FormatString = "HH:mm";
            _tmSaat.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;

            SayiAyarla(_spnSure, 30, 120, 15);
            SayiAyarla(_spnKontenjan, 1, 30, 1);
            SayiAyarla(_spnUcret, 0, 100000, 100);

            _lkpAntrenor.Properties.DataSource = antrenorServis.Listele();
            _lkpAntrenor.Properties.DisplayMember = nameof(AntrenorVarligi.AdSoyad);
            _lkpAntrenor.Properties.ValueMember = nameof(AntrenorVarligi.Id);
            _lkpAntrenor.Properties.Columns.Add(new LookUpColumnInfo(nameof(AntrenorVarligi.AdSoyad), "Antrenör"));
            _lkpAntrenor.Properties.Columns.Add(new LookUpColumnInfo(nameof(AntrenorVarligi.UzmanlikAlani), "Uzmanlık"));
            _lkpAntrenor.Properties.NullText = "Seçiniz";

            _lkpHavuz.Properties.DataSource = servis.Havuzlar();
            _lkpHavuz.Properties.DisplayMember = nameof(Havuz.Ad);
            _lkpHavuz.Properties.ValueMember = nameof(Havuz.Id);
            _lkpHavuz.Properties.Columns.Add(new LookUpColumnInfo(nameof(Havuz.Ad), "Havuz"));
            _lkpHavuz.Properties.Columns.Add(new LookUpColumnInfo(nameof(Havuz.KulvarSayisi), "Kulvar"));
            _lkpHavuz.Properties.NullText = "Seçiniz";

            AlanEkle("Grup Adı", _txtAd);
            AlanEkle("Seviye", _cmbSeviye);
            AlanEkle("Gün", _cmbGun);
            AlanEkle("Başlangıç Saati", _tmSaat);
            AlanEkle("Süre (dakika)", _spnSure);
            AlanEkle("Kontenjan", _spnKontenjan);
            AlanEkle("Aylık Ücret (₺)", _spnUcret);
            AlanEkle("Antrenör", _lkpAntrenor);
            AlanEkle("Havuz", _lkpHavuz);

            _txtAd.Text = _grup.Ad;
            _cmbSeviye.EditValue = _grup.Seviye == 0 ? SeviyeTuru.Baslangic : _grup.Seviye;
            _cmbGun.EditValue = _grup.Gun;
            _tmSaat.Time = DateTime.Today.Add(_grup.BaslangicSaati);
            _spnSure.Value = _grup.SureDakika;
            _spnKontenjan.Value = _grup.Kontenjan;
            _spnUcret.Value = _grup.AylikUcret;
            if (!_yeniMi)
            {
                _lkpAntrenor.EditValue = _grup.AntrenorId;
                _lkpHavuz.EditValue = _grup.HavuzId;
            }
        }

        private static void SayiAyarla(SpinEdit spin, decimal min, decimal max, decimal artis)
        {
            spin.Properties.MinValue = min;
            spin.Properties.MaxValue = max;
            spin.Properties.Increment = artis;
            spin.Properties.IsFloatValue = false;
        }

        protected override void Kaydet()
        {
            if (_cmbSeviye.EditValue is not SeviyeTuru seviye)
                throw new IsKuraliException("Lütfen bir seviye seçin.");
            if (_cmbGun.EditValue is not DayOfWeek gun)
                throw new IsKuraliException("Lütfen bir gün seçin.");

            _grup.Ad = _txtAd.Text.Trim();
            _grup.Seviye = seviye;
            _grup.Gun = gun;
            _grup.BaslangicSaati = new TimeSpan(_tmSaat.Time.Hour, _tmSaat.Time.Minute, 0);
            _grup.SureDakika = (int)_spnSure.Value;
            _grup.Kontenjan = (int)_spnKontenjan.Value;
            _grup.AylikUcret = _spnUcret.Value;
            _grup.AntrenorId = _lkpAntrenor.EditValue is int antrenorId ? antrenorId : 0;
            _grup.HavuzId = _lkpHavuz.EditValue is int havuzId ? havuzId : 0;

            if (_yeniMi)
                _servis.Ekle(_grup);
            else
                _servis.Guncelle(_grup);
        }
    }
}
