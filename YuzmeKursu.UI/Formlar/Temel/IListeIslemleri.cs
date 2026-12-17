namespace YuzmeKursu.UI.Formlar.Temel
{
    /// <summary>
    /// Ribbon'daki Yeni / Düzenle / Sil / Yenile / Excel düğmelerinin,
    /// o an açık olan liste sayfasına iletilmesi için ortak arayüz.
    /// </summary>
    public interface IListeIslemleri
    {
        string SilMetni { get; }
        void YeniKayit();
        void SeciliyiDuzenle();
        void SeciliyiSil();
        void ExceleAktar();
    }
}
