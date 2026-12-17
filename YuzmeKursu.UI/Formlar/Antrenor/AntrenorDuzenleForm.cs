using DevExpress.XtraEditors;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.UI.Formlar.Temel;
using AntrenorVarligi = YuzmeKursu.Entities.Concrete.Antrenor;

namespace YuzmeKursu.UI.Formlar.Antrenor
{
    public class AntrenorDuzenleForm : DuzenlemeFormuTemel
    {
        private readonly IAntrenorServis _servis;
        private readonly AntrenorVarligi _antrenor;
        private readonly bool _yeniMi;

        private readonly TextEdit _txtAd = new();
        private readonly TextEdit _txtSoyad = new();
        private readonly TextEdit _txtTelefon = new();
        private readonly TextEdit _txtEposta = new();
        private readonly TextEdit _txtUzmanlik = new();
        private readonly TextEdit _txtLisans = new();
        private readonly DateEdit _dtBaslama = new();

        public AntrenorDuzenleForm(IAntrenorServis servis, int? antrenorId)
            : base(antrenorId == null ? "Yeni Antrenör" : "Antrenör Düzenle", 480, 400)
        {
            _servis = servis;
            _yeniMi = antrenorId == null;
            _antrenor = antrenorId == null
                ? new AntrenorVarligi()
                : servis.Getir(antrenorId.Value) ?? throw new IsKuraliException("Antrenör bulunamadı.");

            _dtBaslama.Properties.MaxValue = DateTime.Today;

            AlanEkle("Ad", _txtAd);
            AlanEkle("Soyad", _txtSoyad);
            AlanEkle("Telefon", _txtTelefon);
            AlanEkle("E-posta", _txtEposta);
            AlanEkle("Uzmanlık Alanı", _txtUzmanlik);
            AlanEkle("Lisans No", _txtLisans);
            AlanEkle("İşe Başlama", _dtBaslama);

            if (!_yeniMi)
            {
                _txtAd.Text = _antrenor.Ad;
                _txtSoyad.Text = _antrenor.Soyad;
                _txtTelefon.Text = _antrenor.Telefon;
                _txtEposta.Text = _antrenor.Eposta;
                _txtUzmanlik.Text = _antrenor.UzmanlikAlani;
                _txtLisans.Text = _antrenor.LisansNo;
            }
            _dtBaslama.DateTime = _antrenor.IseBaslamaTarihi;
        }

        protected override void Kaydet()
        {
            if (_dtBaslama.EditValue == null)
                throw new IsKuraliException("Lütfen işe başlama tarihini seçin.");

            _antrenor.Ad = _txtAd.Text;
            _antrenor.Soyad = _txtSoyad.Text;
            _antrenor.Telefon = _txtTelefon.Text;
            _antrenor.Eposta = string.IsNullOrWhiteSpace(_txtEposta.Text) ? null : _txtEposta.Text.Trim();
            _antrenor.UzmanlikAlani = string.IsNullOrWhiteSpace(_txtUzmanlik.Text) ? null : _txtUzmanlik.Text.Trim();
            _antrenor.LisansNo = string.IsNullOrWhiteSpace(_txtLisans.Text) ? null : _txtLisans.Text.Trim();
            _antrenor.IseBaslamaTarihi = _dtBaslama.DateTime.Date;

            if (_yeniMi)
                _servis.Ekle(_antrenor);
            else
                _servis.Guncelle(_antrenor);
        }
    }
}
