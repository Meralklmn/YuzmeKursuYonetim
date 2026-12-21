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
        public static string? GeminiApiAnahtari { get; private set; }
        public static string? GeminiModel { get; private set; }

        public static void Yukle()
        {
            try
            {
                var yol = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(yol))
                {
                    var json = JsonNode.Parse(File.ReadAllText(yol));
                    GeminiApiAnahtari = json?["Gemini"]?["ApiKey"]?.GetValue<string>();
                    GeminiModel = json?["Gemini"]?["Model"]?.GetValue<string>();
                }
            }
            catch
            {
                // Ayar dosyası bozuksa yapay zekâ özellikleri devre dışı kalır
            }

            // Ortam değişkeni de kabul edilir
            if (string.IsNullOrWhiteSpace(GeminiApiAnahtari))
                GeminiApiAnahtari = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        }
    }
}
