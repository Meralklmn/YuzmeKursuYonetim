using System.Globalization;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.UI.Yardimcilar
{
    /// <summary>
    /// Asistan sohbetinin şimdilik kural tabanlı cevapları: soruyu anahtar kelimelerle
    /// tanıyıp veritabanından cevap üretir. Serbest sorular için yapay zekâ
    /// (Gemini) bağlantısı ayrı bir serviste eklenecek.
    /// </summary>
    public class AsistanBot
    {
        private static readonly CultureInfo Tr = new("tr-TR");
        private readonly UygulamaServisleri _s;

        public AsistanBot(UygulamaServisleri servisler)
        {
            _s = servisler;
        }

        public string Cevapla(string soru)
        {
            var q = soru.ToLower(Tr);

            if (Icerir(q, "ders", "program", "hafta", "takvim"))
                return DersProgrami();
            if (Icerir(q, "devams", "gelme", "katılma", "yoklama"))
                return Devamsizlik();
            if (Icerir(q, "kontenjan", "dolu", "boş yer", "doluluk"))
                return Kontenjan();
            if (Icerir(q, "ödeme", "gecik", "tahsilat", "borç"))
                return Odemeler();

            var ogrenci = _s.Gelisim.DegerlendirilenOgrenciler()
                .FirstOrDefault(o => q.Contains(o.Ad.ToLower(Tr)));
            if (ogrenci != null || Icerir(q, "gelişim", "performans", "ilerleme"))
                return Gelisim(ogrenci?.Id);

            if (Icerir(q, "kaç öğrenci", "öğrenci sayısı", "kaç kişi"))
                return $"Şu an {_s.Pano.Getir(DateTime.Today).AktifOgrenci} aktif öğrenci kayıtlı.";

            return "Bu soruyu henüz anlayamadım. Serbest sorular için yapay zekâ bağlantısı yakında eklenecek. " +
                   "Şimdilik ders programı, devamsızlık, kontenjan, ödemeler veya bir öğrencinin gelişimi hakkında sorabilirsiniz.";
        }

        private static bool Icerir(string q, params string[] kelimeler) => kelimeler.Any(q.Contains);

        private string DersProgrami()
        {
            var gruplar = _s.KursGrubu.Listele();
            if (gruplar.Count == 0)
                return "Tanımlı bir kurs grubu yok.";
            var satirlar = gruplar.Select(g =>
                $"• {g.Gun.Aciklama()} {g.BaslangicSaati:hh\\:mm} – {g.Ad} ({g.Seviye.Aciklama()}), {g.Antrenor?.AdSoyad}");
            return "Bu haftanın dersleri:\n" + string.Join("\n", satirlar);
        }

        private string Devamsizlik()
        {
            var uyarilar = _s.Pano.Getir(DateTime.Today).Uyarilar.Where(u => u.Tur == UyariTuru.Devamsizlik).ToList();
            return uyarilar.Count == 0
                ? "Son derslerde üst üste devamsızlık yapan öğrenci yok."
                : "Dikkat edilmesi gerekenler:\n" + string.Join("\n", uyarilar.Select(u => "• " + u.Metin));
        }

        private string Kontenjan()
        {
            var gruplar = _s.KursGrubu.Listele();
            var satirlar = gruplar.Select(g => $"• {g.Ad}: {g.AktifOgrenciSayisi}/{g.Kontenjan}" + (g.DoluMu ? " (dolu)" : ""));
            return "Grupların doluluğu:\n" + string.Join("\n", satirlar);
        }

        private string Odemeler()
        {
            var ozet = _s.Pano.Getir(DateTime.Today);
            var metin = $"Bu ay ₺{ozet.BuAyTahsilat:#,0} tahsil edildi.";
            var uyari = ozet.Uyarilar.FirstOrDefault(u => u.Tur == UyariTuru.Odeme);
            return uyari == null ? metin + " Geciken ödeme yok." : metin + "\n" + uyari.Metin;
        }

        private string Gelisim(int? ogrenciId)
        {
            var ogrenciler = _s.Gelisim.DegerlendirilenOgrenciler();
            var ogrenci = ogrenciId == null ? ogrenciler.FirstOrDefault() : ogrenciler.FirstOrDefault(o => o.Id == ogrenciId);
            if (ogrenci == null)
                return "Henüz gelişim değerlendirmesi yapılmış öğrenci yok.";

            var liste = _s.Gelisim.Degerlendirmeler(ogrenci.Id);
            if (liste.Count == 0)
                return $"{ogrenci.AdSoyad} için henüz değerlendirme girilmemiş.";

            var ilk = liste.First();
            var son = liste.Last();
            var metin = $"{ogrenci.AdSoyad} ({ogrenci.Yas} yaş, {ogrenci.MevcutSeviye.Aciklama()}): " +
                        $"son ortalaması {son.OrtalamaPuan:0.0}/10.";
            if (ilk.Sure25mSaniye.HasValue && son.Sure25mSaniye.HasValue && liste.Count > 1)
                metin += $" 25 m süresi {ilk.Sure25mSaniye:0} sn'den {son.Sure25mSaniye:0} sn'ye indi.";

            var puanlar = new (string Ad, int Puan)[]
            {
                ("nefes", son.NefesPuani), ("kulaç", son.KulacPuani),
                ("ayak vuruşu", son.AyakVurusPuani), ("dayanıklılık", son.DayaniklilikPuani)
            };
            var zayif = puanlar.OrderBy(p => p.Puan).First();
            metin += $" En çok gelişime açık alanı: {zayif.Ad} ({zayif.Puan}/10).";
            if (son.OrtalamaPuan >= 7.5 && ogrenci.MevcutSeviye < SeviyeTuru.Performans)
                metin += $" Değerlendirmeler {(ogrenci.MevcutSeviye + 1).Aciklama()} seviyeye geçişe hazır olduğunu gösteriyor.";
            return metin;
        }
    }
}
