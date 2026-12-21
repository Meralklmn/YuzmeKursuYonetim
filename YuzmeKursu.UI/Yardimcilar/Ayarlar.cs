using System.IO;
using System.Text.Json.Nodes;

namespace YuzmeKursu.UI.Yardimcilar
{
    /// <summary>
    /// appsettings.json dosyasındaki ayarları okur. API anahtarı gibi gizli bilgiler
    /// bu dosyada tutulur; dosya .gitignore ile GitHub'a gönderilmez.
    /// </summary>
    public static class Ayarlar
    {
        /// <summary>Veritabanı ve kullanıcı ayarlarının tutulduğu klasör: %LocalAppData%\AquaMind</summary>
        public static string VeriKlasoru { get; } =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AquaMind");

        public static string? GeminiApiAnahtari { get; private set; }
        public static string? GeminiModel { get; private set; }

        public static void Yukle()
        {
            // Önce kullanıcı klasöründeki (kurulumda oluşturulan), sonra uygulama klasöründeki ayar dosyası
            foreach (var yol in new[]
                     {
                         Path.Combine(VeriKlasoru, "appsettings.json"),
                         Path.Combine(AppContext.BaseDirectory, "appsettings.json")
                     })
            {
                try
                {
                    if (!File.Exists(yol))
                        continue;
                    var json = JsonNode.Parse(File.ReadAllText(yol));
                    var anahtar = json?["Gemini"]?["ApiKey"]?.GetValue<string>();
                    if (string.IsNullOrWhiteSpace(anahtar))
                        continue;
                    GeminiApiAnahtari = anahtar;
                    GeminiModel = json?["Gemini"]?["Model"]?.GetValue<string>();
                    break;
                }
                catch
                {
                    // Ayar dosyası bozuksa sıradakine bakılır; hiçbiri yoksa yapay zekâ devre dışı kalır
                }
            }

            // Ortam değişkeni de kabul edilir
            if (string.IsNullOrWhiteSpace(GeminiApiAnahtari))
                GeminiApiAnahtari = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        }
    }
}
