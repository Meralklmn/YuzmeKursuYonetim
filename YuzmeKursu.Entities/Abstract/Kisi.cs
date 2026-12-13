namespace YuzmeKursu.Entities.Abstract
{
    /// <summary>
    /// Öğrenci ve Antrenör için ortak kişi bilgileri (kalıtım + kapsülleme).
    /// </summary>
    public abstract class Kisi : BaseEntity
    {
        private string _ad = string.Empty;
        private string _soyad = string.Empty;
        private string _telefon = string.Empty;

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad boş olamaz.");
                _ad = value.Trim();
            }
        }

        public string Soyad
        {
            get => _soyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Soyad boş olamaz.");
                _soyad = value.Trim();
            }
        }

        public string Telefon
        {
            get => _telefon;
            set
            {
                var temiz = new string((value ?? string.Empty).Where(char.IsDigit).ToArray());
                if (temiz.Length != 0 && temiz.Length != 10 && temiz.Length != 11)
                    throw new ArgumentException("Telefon numarası 10 veya 11 haneli olmalıdır.");
                _telefon = temiz;
            }
        }

        public string? Eposta { get; set; }

        public string AdSoyad => $"{Ad} {Soyad}";

        /// <summary>
        /// Çok biçimlilik: her alt sınıf kendini farklı tanıtır.
        /// </summary>
        public abstract string RolAciklamasi();

        public override string ToString() => AdSoyad;
    }
}
