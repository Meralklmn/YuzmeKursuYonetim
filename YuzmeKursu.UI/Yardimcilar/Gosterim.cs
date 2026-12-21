using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.UI.Yardimcilar
{
    /// <summary>
    /// Grid hücrelerinde ve açılır listelerde Türkçe gösterim.
    /// </summary>
    public static class Gosterim
    {
        public static void GridMetni(CustomColumnDisplayTextEventArgs e)
        {
            switch (e.Value)
            {
                case SeviyeTuru seviye: e.DisplayText = seviye.Aciklama(); break;
                case DayOfWeek gun: e.DisplayText = gun.Aciklama(); break;
                case YoklamaDurumu durum: e.DisplayText = durum.Aciklama(); break;
                case OdemeYontemi yontem: e.DisplayText = yontem.Aciklama(); break;
                case TimeSpan saat: e.DisplayText = saat.ToString(@"hh\:mm"); break;
                case bool b: e.DisplayText = b ? "Evet" : "Hayır"; break;
            }
        }

        /// <summary>Seviyeye göre etiket renkleri (zemin, yazı).</summary>
        public static (Color Zemin, Color Yazi) SeviyeRengi(SeviyeTuru seviye) => seviye switch
        {
            SeviyeTuru.Baslangic => (Color.FromArgb(228, 242, 251), Color.FromArgb(11, 90, 147)),
            SeviyeTuru.Temel => (Color.FromArgb(232, 245, 236), Color.FromArgb(29, 107, 62)),
            SeviyeTuru.Orta => (Color.FromArgb(255, 241, 222), Color.FromArgb(138, 74, 8)),
            SeviyeTuru.Ileri => (Color.FromArgb(253, 232, 232), Color.FromArgb(160, 32, 32)),
            _ => (Color.FromArgb(241, 234, 251), Color.FromArgb(91, 47, 166))
        };

        /// <summary>Grid'deki seviye hücrelerini renkli etiket olarak çizer.</summary>
        public static void SeviyeEtiketiCiz(RowCellCustomDrawEventArgs e)
        {
            if (e.CellValue is not SeviyeTuru seviye)
                return;
            var (zemin, yazi) = SeviyeRengi(seviye);
            var metin = seviye.Aciklama();
            var font = e.Appearance.GetFont();
            int genislik = (int)e.Cache.CalcTextSize(metin, font).Width + 20;
            var etiket = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + (e.Bounds.Height - 24) / 2,
                                       Math.Min(genislik, e.Bounds.Width - 8), 24);

            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            e.Cache.FillRectangle(zemin, etiket);
            e.Appearance.ForeColor = yazi;
            e.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            e.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            e.Appearance.DrawString(e.Cache, metin, etiket);
            e.Handled = true;
        }

        /// <summary>Tüm tablolara ortak, sade ve modern görünüm uygular.</summary>
        public static void ModernTablo(GridView view)
        {
            view.BorderStyle = BorderStyles.NoBorder;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.EnableAppearanceEvenRow = false;
            view.OptionsSelection.EnableAppearanceHotTrackedRow = DefaultBoolean.True;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.FocusRectStyle = DrawFocusRectStyle.None;
            view.RowHeight = 42;
            view.ColumnPanelRowHeight = 38;
            view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9.5f);
            view.Appearance.HeaderPanel.ForeColor = Color.FromArgb(90, 107, 123);
            view.Appearance.Row.Font = new Font("Segoe UI", 10f);
        }

        private static readonly Color[] AvatarRenkleri =
        {
            Color.FromArgb(11, 111, 184), Color.FromArgb(29, 122, 70), Color.FromArgb(164, 82, 11),
            Color.FromArgb(107, 63, 192), Color.FromArgb(180, 35, 31), Color.FromArgb(0, 128, 128)
        };

        /// <summary>
        /// "AdSoyad" hücrelerinin soluna baş harflerden oluşan renkli yuvarlak avatar çizer.
        /// </summary>
        public static void AvatarCiz(RowCellCustomDrawEventArgs e)
        {
            if (!e.Column.FieldName.EndsWith("AdSoyad") || e.CellValue is not string adSoyad || adSoyad.Length == 0 || e.Cache.Graphics == null)
                return;

            var parcalar = adSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var harfler = string.Concat(parcalar.Take(1).Concat(parcalar.Skip(parcalar.Length > 1 ? parcalar.Length - 1 : 1))
                                                .Select(p => char.ToUpper(p[0])));
            var renk = AvatarRenkleri[Math.Abs(adSoyad.GetHashCode()) % AvatarRenkleri.Length];

            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            int cap = Math.Min(30, e.Bounds.Height - 8);
            var daire = new Rectangle(e.Bounds.X + 6, e.Bounds.Y + (e.Bounds.Height - cap) / 2, cap, cap);

            var g = e.Cache.Graphics;
            var eskiMod = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var firca = new SolidBrush(renk))
                g.FillEllipse(firca, daire);
            g.SmoothingMode = eskiMod;

            using (var harfFont = new Font("Segoe UI Semibold", 8.5f))
                TextRenderer.DrawText(g, harfler, harfFont, daire, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            var metinAlani = new Rectangle(daire.Right + 10, e.Bounds.Y, e.Bounds.Right - daire.Right - 10, e.Bounds.Height);
            e.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            e.Appearance.DrawString(e.Cache, adSoyad, metinAlani);
            e.Handled = true;
        }

        /// <summary>Yapay zekâ cevabındaki Markdown işaretlerini düz metne çevirir.</summary>
        public static string MarkdownTemizle(string metin)
        {
            var satirlar = metin.Replace("\r", "").Split('\n').Select(s =>
            {
                var t = s.TrimEnd();
                var bas = t.TrimStart();
                if (bas.StartsWith("* ") || bas.StartsWith("- "))
                    t = t[..(t.Length - bas.Length)] + "• " + bas[2..];
                if (bas.StartsWith("#"))
                    t = bas.TrimStart('#').Trim();
                return t.Replace("**", "").Replace("__", "").Trim('*');
            });
            return string.Join("\n", satirlar).Trim();
        }

        public static void SeviyeleriDoldur(ImageComboBoxItemCollection liste)
        {
            foreach (SeviyeTuru s in Enum.GetValues<SeviyeTuru>())
                liste.Add(new ImageComboBoxItem(s.Aciklama(), s));
        }

        public static void GunleriDoldur(ImageComboBoxItemCollection liste)
        {
            var sira = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
                               DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday };
            foreach (var g in sira)
                liste.Add(new ImageComboBoxItem(g.Aciklama(), g));
        }
    }
}
