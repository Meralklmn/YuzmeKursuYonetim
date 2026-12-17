namespace YuzmeKursu.Entities.Enums
{
    /// <summary>
    /// Enum değerlerinin ekranda gösterilecek Türkçe karşılıkları (extension metotlar).
    /// </summary>
    public static class EnumAciklamalari
    {
        public static string Aciklama(this SeviyeTuru seviye) => seviye switch
        {
            SeviyeTuru.Baslangic => "Başlangıç",
            SeviyeTuru.Temel => "Temel",
            SeviyeTuru.Orta => "Orta",
            SeviyeTuru.Ileri => "İleri",
            SeviyeTuru.Performans => "Performans",
            _ => seviye.ToString()
        };

        public static string Aciklama(this YoklamaDurumu durum) => durum switch
        {
            YoklamaDurumu.Geldi => "Geldi",
            YoklamaDurumu.Gelmedi => "Gelmedi",
            YoklamaDurumu.Izinli => "İzinli",
            YoklamaDurumu.Gec => "Geç geldi",
            _ => durum.ToString()
        };

        public static string Aciklama(this OdemeYontemi yontem) => yontem switch
        {
            OdemeYontemi.Nakit => "Nakit",
            OdemeYontemi.KrediKarti => "Kredi kartı",
            OdemeYontemi.Havale => "Havale / EFT",
            _ => yontem.ToString()
        };

        public static string Aciklama(this DayOfWeek gun) => gun switch
        {
            DayOfWeek.Monday => "Pazartesi",
            DayOfWeek.Tuesday => "Salı",
            DayOfWeek.Wednesday => "Çarşamba",
            DayOfWeek.Thursday => "Perşembe",
            DayOfWeek.Friday => "Cuma",
            DayOfWeek.Saturday => "Cumartesi",
            DayOfWeek.Sunday => "Pazar",
            _ => gun.ToString()
        };
    }
}
