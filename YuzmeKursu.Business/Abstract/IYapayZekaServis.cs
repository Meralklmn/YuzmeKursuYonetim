using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Business.Abstract
{
    /// <summary>
    /// Yapay zekâ özellikleri: serbest soru-cevap asistanı ve öğrenci gelişim analizi.
    /// Somut uygulaması Google Gemini API'sini HttpClient ile çağırır.
    /// </summary>
    public interface IYapayZekaServis
    {
        /// <summary>API anahtarı tanımlı mı?</summary>
        bool Hazir { get; }

        /// <summary>Kurs verilerinden oluşan bağlamı kullanarak soruyu cevaplar.</summary>
        Task<string> SorAsync(string soru, string baglam, CancellationToken iptal = default);

        /// <summary>Öğrencinin değerlendirme geçmişini yorumlar, seviye ve antrenman önerisi üretir.</summary>
        Task<GelisimAnalizi> GelisimAnaliziAsync(Ogrenci ogrenci, IReadOnlyList<GelisimDegerlendirmesi> gecmis, CancellationToken iptal = default);
    }

    /// <summary>Yapay zekânın gelişim analizi sonucu.</summary>
    public class GelisimAnalizi
    {
        public string Yorum { get; set; } = string.Empty;
        public SeviyeTuru? OnerilenSeviye { get; set; }
        public string SeviyeGerekcesi { get; set; } = string.Empty;
        public List<string> HaftalikOneriler { get; set; } = new();
    }
}
