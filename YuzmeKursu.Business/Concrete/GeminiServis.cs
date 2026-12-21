using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Business.Concrete
{
    /// <summary>
    /// Google Gemini API'sini (generateContent) HttpClient ile çağıran yapay zekâ servisi.
    /// API anahtarı koda yazılmaz; appsettings.json'dan veya ortam değişkeninden okunur.
    /// </summary>
    public class GeminiServis : IYapayZekaServis
    {
        private const string AdresKalibi = "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(60) };
        private static readonly CultureInfo Tr = new("tr-TR");

        private const string YedekModel = "gemini-3.5-flash-lite";
        private readonly string? _apiAnahtari;
        private readonly string _model;

        public GeminiServis(string? apiAnahtari, string? model)
        {
            _apiAnahtari = string.IsNullOrWhiteSpace(apiAnahtari) ? null : apiAnahtari.Trim();
            _model = string.IsNullOrWhiteSpace(model) ? "gemini-3.6-flash" : model.Trim();
        }

        public bool Hazir => _apiAnahtari != null;

        public async Task<string> SorAsync(string soru, string baglam, CancellationToken iptal = default)
        {
            const string sistem =
                "Sen AquaMind adlı yüzme kursu yönetim uygulamasının Türkçe konuşan asistanısın. " +
                "Kurs yöneticisine ve antrenörlere yardım edersin. Sadece verilen kurs verilerine dayanarak cevap ver; " +
                "veride olmayan bir bilgiyi uydurma, bilmiyorsan söyle. Cevapların kısa, net ve madde işaretli olsun. " +
                "Sağlıkla ilgili konularda tıbbi teşhis koyma, gerekirse doktora danışılmasını öner.";
            var istem = $"KURS VERİLERİ:\n{baglam}\n\nSORU: {soru}";
            return await IstekGonderAsync(sistem, istem, jsonCevap: false, iptal);
        }

        public async Task<GelisimAnalizi> GelisimAnaliziAsync(Ogrenci ogrenci, IReadOnlyList<GelisimDegerlendirmesi> gecmis, CancellationToken iptal = default)
        {
            if (gecmis.Count == 0)
                throw new IsKuraliException($"{ogrenci.AdSoyad} için analiz edilecek değerlendirme yok.");

            var sb = new StringBuilder();
            sb.AppendLine($"Öğrenci: {ogrenci.AdSoyad}, {ogrenci.Yas} yaş, mevcut seviye: {ogrenci.MevcutSeviye.Aciklama()}");
            if (!string.IsNullOrWhiteSpace(ogrenci.SaglikNotu))
                sb.AppendLine($"Sağlık notu: {ogrenci.SaglikNotu}");
            sb.AppendLine("Değerlendirmeler (puanlar 1-10, eskiden yeniye):");
            foreach (var d in gecmis.OrderBy(d => d.Tarih))
            {
                sb.Append($"- {d.Tarih:dd.MM.yyyy}: nefes {d.NefesPuani}, kulaç {d.KulacPuani}, ayak vuruşu {d.AyakVurusPuani}, dayanıklılık {d.DayaniklilikPuani}");
                if (d.Sure25mSaniye.HasValue) sb.Append($", 25 m serbest {d.Sure25mSaniye.Value.ToString("0.#", Tr)} sn");
                if (!string.IsNullOrWhiteSpace(d.AntrenorNotu)) sb.Append($", antrenör notu: \"{d.AntrenorNotu}\"");
                sb.AppendLine();
            }

            const string sistem =
                "Sen deneyimli bir yüzme antrenörüsün. Verilen değerlendirme geçmişini analiz edip Türkçe cevap verirsin. " +
                "Cevabı SADECE şu JSON biçiminde ver: " +
                "{\"yorum\": \"3-5 cümlelik gelişim özeti\", " +
                "\"onerilenSeviye\": \"Başlangıç|Temel|Orta|İleri|Performans\", " +
                "\"seviyeGerekcesi\": \"tek cümle\", " +
                "\"haftalikOneriler\": [\"kısa antrenman önerisi\", \"...\", \"...\"]}. " +
                "Seviye atlamayı ancak puanlar ve süreler bunu açıkça destekliyorsa öner.";

            var metin = await IstekGonderAsync(sistem, sb.ToString(), jsonCevap: true, iptal);
            return AnaliziCoz(metin);
        }

        // ---------------------------------------------------------------------

        /// <summary>
        /// İsteği gönderir; servis yoğunsa (429/503) kısa aralıklarla yeniden dener,
        /// yine olmazsa daha hafif yedek modele geçer.
        /// </summary>
        private async Task<string> IstekGonderAsync(string sistem, string istem, bool jsonCevap, CancellationToken iptal)
        {
            var modeller = _model == YedekModel ? new[] { _model } : new[] { _model, YedekModel };
            YapayZekaException? sonHata = null;
            foreach (var model in modeller)
            {
                for (int deneme = 0; deneme < 3; deneme++)
                {
                    try
                    {
                        return await TekIstekAsync(model, sistem, istem, jsonCevap, iptal);
                    }
                    catch (GeciciHataException ex)
                    {
                        sonHata = ex;
                        await Task.Delay(TimeSpan.FromSeconds(1.5 * (deneme + 1)), iptal);
                    }
                }
            }
            throw new YapayZekaException("Yapay zekâ servisi şu an çok yoğun. Birkaç dakika sonra tekrar deneyin.", sonHata);
        }

        /// <summary>Servisin geçici olarak yoğun olduğunu belirtir (yeniden denenebilir).</summary>
        private class GeciciHataException : YapayZekaException
        {
            public GeciciHataException(string mesaj) : base(mesaj) { }
        }

        private async Task<string> TekIstekAsync(string model, string sistem, string istem, bool jsonCevap, CancellationToken iptal)
        {
            if (_apiAnahtari == null)
                throw new YapayZekaException(
                    "Yapay zekâ için API anahtarı tanımlı değil. appsettings.json dosyasına Gemini API anahtarınızı ekleyin.");

            var govde = new JsonObject
            {
                ["systemInstruction"] = new JsonObject
                {
                    ["parts"] = new JsonArray(new JsonObject { ["text"] = sistem })
                },
                ["contents"] = new JsonArray(new JsonObject
                {
                    ["role"] = "user",
                    ["parts"] = new JsonArray(new JsonObject { ["text"] = istem })
                })
            };
            if (jsonCevap)
                govde["generationConfig"] = new JsonObject { ["responseMimeType"] = "application/json" };

            using var istek = new HttpRequestMessage(HttpMethod.Post, string.Format(AdresKalibi, model))
            {
                Content = JsonContent.Create(govde)
            };
            istek.Headers.Add("x-goog-api-key", _apiAnahtari);

            HttpResponseMessage cevap;
            try
            {
                cevap = await Http.SendAsync(istek, iptal);
            }
            catch (TaskCanceledException ex)
            {
                throw new YapayZekaException("Yapay zekâ servisi zamanında cevap vermedi. Lütfen tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new YapayZekaException("Yapay zekâ servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }

            var icerik = await cevap.Content.ReadAsStringAsync(iptal);
            if ((int)cevap.StatusCode is 429 or 500 or 503)
                throw new GeciciHataException($"Servis yoğun ({(int)cevap.StatusCode}).");
            if (!cevap.IsSuccessStatusCode)
            {
                string ayrinti = icerik;
                try { ayrinti = JsonNode.Parse(icerik)?["error"]?["message"]?.GetValue<string>() ?? icerik; } catch { }
                throw new YapayZekaException($"Yapay zekâ servisi hata döndürdü ({(int)cevap.StatusCode}): {ayrinti}");
            }

            try
            {
                var parcalar = JsonNode.Parse(icerik)?["candidates"]?[0]?["content"]?["parts"]?.AsArray();
                var metin = string.Concat(parcalar?.Select(p => p?["text"]?.GetValue<string>() ?? "") ?? Array.Empty<string>()).Trim();
                if (metin.Length == 0)
                    throw new YapayZekaException("Yapay zekâ boş bir cevap döndürdü.");
                return metin;
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException)
            {
                throw new YapayZekaException("Yapay zekâ cevabı okunamadı.", ex);
            }
        }

        private static GelisimAnalizi AnaliziCoz(string metin)
        {
            // Model bazen JSON'u ``` blokları içinde döndürebilir
            var temiz = metin.Trim();
            int bas = temiz.IndexOf('{');
            int son = temiz.LastIndexOf('}');
            if (bas >= 0 && son > bas)
                temiz = temiz.Substring(bas, son - bas + 1);

            try
            {
                var json = JsonNode.Parse(temiz) ?? throw new JsonException();
                var analiz = new GelisimAnalizi
                {
                    Yorum = json["yorum"]?.GetValue<string>() ?? "",
                    SeviyeGerekcesi = json["seviyeGerekcesi"]?.GetValue<string>() ?? "",
                    OnerilenSeviye = SeviyeCoz(json["onerilenSeviye"]?.GetValue<string>()),
                    HaftalikOneriler = json["haftalikOneriler"]?.AsArray()
                        .Select(x => x?.GetValue<string>() ?? "")
                        .Where(x => x.Length > 0)
                        .ToList() ?? new List<string>()
                };
                if (analiz.Yorum.Length == 0)
                    throw new JsonException();
                return analiz;
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
            {
                // JSON çözülemezse ham metni yorum olarak göster
                return new GelisimAnalizi { Yorum = metin };
            }
        }

        private static SeviyeTuru? SeviyeCoz(string? metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return null;
            var m = metin.Trim().ToLower(Tr);
            foreach (SeviyeTuru s in Enum.GetValues<SeviyeTuru>())
                if (s.Aciklama().ToLower(Tr) == m)
                    return s;
            return null;
        }
    }
}
