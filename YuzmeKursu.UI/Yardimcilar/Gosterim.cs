using DevExpress.XtraEditors.Controls;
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
