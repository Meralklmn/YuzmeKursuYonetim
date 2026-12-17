using DevExpress.XtraEditors;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.Entities.Enums;
using YuzmeKursu.UI.Formlar.Temel;
using YuzmeKursu.UI.Yardimcilar;
using OgrenciVarligi = YuzmeKursu.Entities.Concrete.Ogrenci;

namespace YuzmeKursu.UI.Formlar.Ogrenci
{
    public class OgrenciDuzenleForm : DuzenlemeFormuTemel
    {
        private readonly IOgrenciServis _servis;
        private readonly OgrenciVarligi _ogrenci;
        private readonly bool _yeniMi;

        private readonly TextEdit _txtAd = new();
        private readonly TextEdit _txtSoyad = new();
        private readonly DateEdit _dtDogum = new();
        private readonly ImageComboBoxEdit _cmbSeviye = new();
        private readonly TextEdit _txtTelefon = new();
        private readonly TextEdit _txtEposta = new();
        private readonly TextEdit _txtVeliAd = new();
        private readonly TextEdit _txtVeliTelefon = new();
        private readonly MemoEdit _txtSaglik = new();

        public OgrenciDuzenleForm(IOgrenciServis servis, int? ogrenciId)
            : base(ogrenciId == null ? "Yeni Öğrenci" : "Öğrenci Düzenle", 500, 520)
        {
            _servis = servis;
            _yeniMi = ogrenciId == null;
            _ogrenci = ogrenciId == null
                ? new OgrenciVarligi { DogumTarihi = DateTime.Today.AddYears(-8) }
                : servis.Getir(ogrenciId.Value) ?? throw new IsKuraliException("Öğrenci bulunamadı.");

            Gosterim.SeviyeleriDoldur(_cmbSeviye.Properties.Items);
            _dtDogum.Properties.MaxValue = DateTime.Today;
            _txtTelefon.Properties.NullValuePrompt = "05xx xxx xx xx";
            _txtVeliTelefon.Properties.NullValuePrompt = "05xx xxx xx xx";
            _txtSaglik.Properties.NullValuePrompt = "Varsa alerji, kronik rahatsızlık vb.";
            _dtDogum.EditValueChanged += (s, e) => VeliAlanlariniGuncelle();

            AlanEkle("Ad", _txtAd);
            AlanEkle("Soyad", _txtSoyad);
            AlanEkle("Doğum Tarihi", _dtDogum);
            AlanEkle("Seviye", _cmbSeviye);
            AlanEkle("Telefon", _txtTelefon);
            AlanEkle("E-posta", _txtEposta);
            AlanEkle("Veli Ad Soyad", _txtVeliAd);
            AlanEkle("Veli Telefonu", _txtVeliTelefon);
            AlanEkle("Sağlık Notu", _txtSaglik);

            DegerleriYukle();
        }

        private void DegerleriYukle()
        {
            if (!_yeniMi)
            {
                _txtAd.Text = _ogrenci.Ad;
                _txtSoyad.Text = _ogrenci.Soyad;
                _txtTelefon.Text = _ogrenci.Telefon;
                _txtEposta.Text = _ogrenci.Eposta;
                _txtVeliAd.Text = _ogrenci.VeliAdSoyad;
                _txtVeliTelefon.Text = _ogrenci.VeliTelefon;
                _txtSaglik.Text = _ogrenci.SaglikNotu;
            }
            _dtDogum.DateTime = _ogrenci.DogumTarihi;
            _cmbSeviye.EditValue = _ogrenci.MevcutSeviye;
            VeliAlanlariniGuncelle();
        }

        /// <summary>18 yaşından büyükler için veli alanlarını pasifleştirir.</summary>
        private void VeliAlanlariniGuncelle()
        {
            if (_dtDogum.EditValue == null) return;
            var yas = DateTime.Today.Year - _dtDogum.DateTime.Year;
            bool cocuk = yas < 18;
            _txtVeliAd.Enabled = cocuk;
            _txtVeliTelefon.Enabled = cocuk;
        }

        protected override void Kaydet()
        {
            if (_dtDogum.EditValue == null)
                throw new IsKuraliException("Lütfen doğum tarihini seçin.");
            if (_cmbSeviye.EditValue is not SeviyeTuru seviye)
                throw new IsKuraliException("Lütfen bir seviye seçin.");

            _ogrenci.Ad = _txtAd.Text;
            _ogrenci.Soyad = _txtSoyad.Text;
            _ogrenci.DogumTarihi = _dtDogum.DateTime.Date;
            _ogrenci.MevcutSeviye = seviye;
            _ogrenci.Telefon = _txtTelefon.Text;
            _ogrenci.Eposta = BosIseNull(_txtEposta.Text);
            _ogrenci.VeliAdSoyad = _txtVeliAd.Enabled ? BosIseNull(_txtVeliAd.Text) : null;
            _ogrenci.VeliTelefon = _txtVeliTelefon.Enabled ? BosIseNull(_txtVeliTelefon.Text) : null;
            _ogrenci.SaglikNotu = BosIseNull(_txtSaglik.Text);

            if (_yeniMi)
                _servis.Ekle(_ogrenci);
            else
                _servis.Guncelle(_ogrenci);
        }

        private static string? BosIseNull(string? metin) =>
            string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
    }
}
