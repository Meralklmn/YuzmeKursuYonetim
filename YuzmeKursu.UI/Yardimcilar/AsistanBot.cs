using System.Globalization;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.UI.Yardimcilar
{
    /// <summary>
    /// Asistan sohbetinin beyni. Gemini API anahtarı tanımlıysa soruyu, kurs verilerinden
    /// hazırladığı bağlamla birlikte yapay zekâya sorar; tanımlı değilse veya servis
    /// hata verirse anahtar kelimelere göre veritabanından kural tabanlı cevap üretir.
    /// </summary>
    public class AsistanBot
    {
        private static readonly CultureInfo Tr = new("tr-TR");
        private readonly UygulamaServisleri _s;

        public AsistanBot(UygulamaServisleri servisler)
        {
            _s = servisler;
        }

        public bool YapayZekaHazir => _s.YapayZeka.Hazir;

        /// <summary>Önce yapay zekâyı dener; olmazsa kural tabanlı cevaba döner.</summary>
        public async Task<string> CevaplaAsync(string soru)
        {
            if (!_s.YapayZeka.Hazir)
                return Cevapla(soru);
            try
            {
                return await _s.YapayZeka.SorAsync(soru, BaglamOlustur());
            }
            catch (Exception ex)
            {
                return Cevapla(soru) + $"\n\n(Yapay zekâya ulaşılamadı, cevap kayıtlı verilerden hazırlandı: {ex.Message})";
            }
        }

        /// <summary>Yapay zekâya gönderilecek, kursun güncel durumunu özetleyen metin.</summary>
        public string BaglamOlustur()
        {
            var bugun = DateTime.Today;
            var ozet = _s.Pano.Getir(bugun);
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Bugün: {bugun.ToString("dd MMMM yyyy, dddd", Tr)}");
            sb.AppendLine($"Aktif öğrenci: {ozet.AktifOgrenci}, aktif kurs grubu: {ozet.AktifGrup}, " +
                          $"son 30 gün devam oranı: %{ozet.DevamOrani * 100:0}, bu ay tahsilat: {ozet.BuAyTahsilat:#,0} TL");
            sb.AppendLine("Kurs grupları:");
            foreach (var g in _s.KursGrubu.Listele())
                sb.AppendLine($"- {g.Ad}: {g.Seviye.Aciklama()}, {g.Gun.Aciklama()} {g.BaslangicSaati:hh\\:mm}, " +
                              $"{g.SureDakika} dk, antrenör {g.Antrenor?.AdSoyad}, havuz {g.Havuz?.Ad}, " +
                              $"{g.AktifOgrenciSayisi}/{g.Kontenjan} öğrenci, aylık {g.AylikUcret:#,0} TL");
            sb.AppendLine("Öğrenciler ve son gelişim değerlendirmeleri:");
            foreach (var o in _s.Ogrenci.Listele())
            {
                var son = _s.Gelisim.Degerlendirmeler(o.Id).LastOrDefault();
                sb.Append($"- {o.AdSoyad}, {o.Yas} yaş, seviye {o.MevcutSeviye.Aciklama()}");
                if (son != null)
                    sb.Append($"; son değerlendirme {son.Tarih:dd.MM.yyyy}: nefes {son.NefesPuani}, kulaç {son.KulacPuani}, " +
                              $"ayak {son.AyakVurusPuani}, dayanıklılık {son.DayaniklilikPuani}" +
                              (son.Sure25mSaniye.HasValue ? $", 25 m {son.Sure25mSaniye:0.#} sn" : ""));
                sb.AppendLine();
            }
            if (ozet.Uyarilar.Count > 0)
            {
                sb.AppendLine("Uyarılar:");
                foreach (var u in ozet.Uyarilar)
                    sb.AppendLine($"- {u.Baslik}: {u.Metin}");
            }
            return sb.ToString();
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

            return "Bu soruyu kayıtlı verilerden cevaplayamadım. Yapay zekâ bağlantısı açık olduğunda serbest sorular da cevaplanır. " +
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
