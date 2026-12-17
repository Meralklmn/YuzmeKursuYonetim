using System.Drawing.Drawing2D;

namespace YuzmeKursu.UI.Yardimcilar
{
    /// <summary>
    /// Uygulamanın renkleri, yazı tipleri ve ekran ölçeğine (DPI) göre boyut hesabı.
    /// </summary>
    public static class Tema
    {
        // ---- Renkler ----
        public static readonly Color Zemin = Color.FromArgb(238, 243, 250);
        public static readonly Color Kart = Color.White;
        public static readonly Color MenuZemin = Color.FromArgb(12, 31, 61);
        public static readonly Color MenuSecili = Color.FromArgb(30, 58, 102);
        public static readonly Color MenuYazi = Color.FromArgb(203, 216, 235);
        public static readonly Color Ana = Color.FromArgb(37, 99, 235);
        public static readonly Color AnaAcik = Color.FromArgb(219, 234, 254);
        public static readonly Color Baslik = Color.FromArgb(15, 23, 42);
        public static readonly Color Ikincil = Color.FromArgb(100, 116, 139);
        public static readonly Color Cizgi = Color.FromArgb(226, 232, 240);
        public static readonly Color Yesil = Color.FromArgb(22, 163, 74);
        public static readonly Color YesilAcik = Color.FromArgb(220, 252, 231);
        public static readonly Color Turuncu = Color.FromArgb(217, 119, 6);
        public static readonly Color TuruncuAcik = Color.FromArgb(254, 243, 199);
        public static readonly Color Kirmizi = Color.FromArgb(220, 38, 38);
        public static readonly Color KirmiziAcik = Color.FromArgb(254, 226, 226);
        public static readonly Color Mor = Color.FromArgb(124, 58, 237);
        public static readonly Color MorAcik = Color.FromArgb(237, 233, 254);
        public static readonly Color Camgobegi = Color.FromArgb(103, 214, 255);

        // ---- Ölçek ----
        public static readonly float Olcek;

        static Tema()
        {
            using var g = Graphics.FromHwnd(IntPtr.Zero);
            Olcek = g.DpiX / 96f;
            IkonAilesi = FontFamily.Families.Any(f => f.Name == "Segoe Fluent Icons")
                ? "Segoe Fluent Icons"
                : "Segoe MDL2 Assets";
        }

        /// <summary>96 DPI'ye göre verilen pikseli ekranın ölçeğine çevirir.</summary>
        public static int Px(float deger) => (int)Math.Round(deger * Olcek);

        // ---- Yazı tipleri ----
        private static readonly string IkonAilesi;
        public static Font Yazi(float punto) => new("Segoe UI", punto);
        public static Font Kalin(float punto) => new("Segoe UI Semibold", punto);
        public static Font Koyu(float punto, FontStyle stil = FontStyle.Bold) => new("Segoe UI", punto, stil);
        public static Font Ikon(float punto) => new(IkonAilesi, punto);

        /// <summary>Köşeleri yuvarlatılmış dikdörtgen yolu.</summary>
        public static GraphicsPath Yuvarlak(Rectangle r, int yaricap)
        {
            var yol = new GraphicsPath();
            int d = Math.Max(1, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        /// <summary>Saydam zeminli etiket.</summary>
        public static Label Etiket(string metin, Font font, Color renk) => new()
        {
            Text = metin,
            Font = font,
            ForeColor = renk,
            BackColor = Color.Transparent,
            AutoSize = true,
            UseMnemonic = false
        };
    }

    /// <summary>Windows'un yerleşik simge yazı tipindeki (Segoe MDL2 / Fluent Icons) karakterler.</summary>
    public static class Simge
    {
        public const string Ev = "\uE80F";
        public const string Kisiler = "\uE716";
        public const string Kisi = "\uE77B";
        public const string KisiEkle = "\uE8FA";
        public const string Egitmen = "\uE7BE";
        public const string Takvim = "\uE787";
        public const string Grafik = "\uE9D2";
        public const string Ayarlar = "\uE713";
        public const string Zil = "\uEA8F";
        public const string Ara = "\uE721";
        public const string Para = "\uE8C7";
        public const string Liste = "\uE9D5";
        public const string Robot = "\uE99A";
        public const string Gonder = "\uE724";
        public const string Ekle = "\uE710";
        public const string Duzenle = "\uE70F";
        public const string Sil = "\uE74D";
        public const string Yenile = "\uE72C";
        public const string Excel = "\uE9F9";
        public const string Saat = "\uE917";
        public const string Konum = "\uE707";
        public const string Yildiz = "\uE734";
        public const string Ampul = "\uEA80";
        public const string Ileri = "\uE72A";
        public const string Mesaj = "\uE8BD";
        public const string Diger = "\uE712";
        public const string AsagiOk = "\uE70D";
        public const string Onay = "\uE73E";
        public const string Yukari = "\uE74A";
        public const string Rapor = "\uE9F9";
        public const string Uyari = "\uE7BA";
    }
}
