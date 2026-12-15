using YuzmeKursu.DataAccess.Context;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.DataAccess.Seed
{
    /// <summary>
    /// Veritabanı boşsa uygulamanın denenebilmesi için örnek kayıtlar ekler.
    /// </summary>
    public static class OrnekVeriYukleyici
    {
        public static void Yukle(YuzmeKursuContext context)
        {
            if (context.Havuzlar.Any())
                return; // Zaten veri var

            // ---- Havuzlar ----
            var cocukHavuzu = new Havuz { Ad = "Çocuk Havuzu", KulvarSayisi = 4, UzunlukMetre = 12.5m, DerinlikMetre = 0.9m };
            var yariOlimpik = new Havuz { Ad = "Yarı Olimpik", KulvarSayisi = 6, UzunlukMetre = 25m, DerinlikMetre = 1.4m };
            var olimpik = new Havuz { Ad = "Olimpik Havuz", KulvarSayisi = 8, UzunlukMetre = 50m, DerinlikMetre = 2.0m };
            context.Havuzlar.AddRange(cocukHavuzu, yariOlimpik, olimpik);

            // ---- Antrenörler ----
            var elif = new Antrenor { Ad = "Elif", Soyad = "Demir", Telefon = "05321112233", UzmanlikAlani = "Çocuk ve genç yüzücüler", LisansNo = "TYF-2019-114", IseBaslamaTarihi = new DateTime(2019, 9, 1) };
            var murat = new Antrenor { Ad = "Murat", Soyad = "Kaya", Telefon = "05332223344", UzmanlikAlani = "Yetişkin eğitimi", LisansNo = "TYF-2016-087", IseBaslamaTarihi = new DateTime(2016, 2, 15) };
            var can = new Antrenor { Ad = "Can", Soyad = "Aydın", Telefon = "05443334455", UzmanlikAlani = "Performans ve yarış", LisansNo = "TYF-2014-031", IseBaslamaTarihi = new DateTime(2014, 6, 1) };
            var selin = new Antrenor { Ad = "Selin", Soyad = "Koç", Telefon = "05054445566", UzmanlikAlani = "Su korkusu ve başlangıç", LisansNo = "TYF-2021-203", IseBaslamaTarihi = new DateTime(2021, 10, 4) };
            context.Antrenorler.AddRange(elif, murat, can, selin);

            // ---- Kurs grupları ----
            var miniklerA = new KursGrubu { Ad = "Minikler A", Seviye = SeviyeTuru.Baslangic, Gun = DayOfWeek.Monday, BaslangicSaati = new TimeSpan(9, 0, 0), Kontenjan = 10, AylikUcret = 1800m, Antrenor = elif, Havuz = cocukHavuzu };
            var yetiskinTemel = new KursGrubu { Ad = "Yetişkin Temel", Seviye = SeviyeTuru.Temel, Gun = DayOfWeek.Monday, BaslangicSaati = new TimeSpan(11, 0, 0), Kontenjan = 12, AylikUcret = 2000m, Antrenor = murat, Havuz = yariOlimpik };
            var genclerB = new KursGrubu { Ad = "Gençler B", Seviye = SeviyeTuru.Orta, Gun = DayOfWeek.Monday, BaslangicSaati = new TimeSpan(15, 30, 0), Kontenjan = 10, AylikUcret = 2200m, Antrenor = elif, Havuz = olimpik };
            var performans = new KursGrubu { Ad = "Performans Takımı", Seviye = SeviyeTuru.Performans, Gun = DayOfWeek.Monday, BaslangicSaati = new TimeSpan(17, 0, 0), Kontenjan = 8, AylikUcret = 2800m, Antrenor = can, Havuz = olimpik };
            var suyaMerhaba = new KursGrubu { Ad = "Suya Merhaba", Seviye = SeviyeTuru.Baslangic, Gun = DayOfWeek.Saturday, BaslangicSaati = new TimeSpan(10, 0, 0), Kontenjan = 8, AylikUcret = 1800m, Antrenor = selin, Havuz = cocukHavuzu };
            context.KursGruplari.AddRange(miniklerA, yetiskinTemel, genclerB, performans, suyaMerhaba);

            // ---- Öğrenciler ----
            var zeynep = new Ogrenci { Ad = "Zeynep", Soyad = "Arslan", DogumTarihi = new DateTime(2015, 3, 12), VeliAdSoyad = "Ayşe Arslan", VeliTelefon = "05301234567", Telefon = "", MevcutSeviye = SeviyeTuru.Temel };
            var ahmet = new Ogrenci { Ad = "Ahmet", Soyad = "Yıldız", DogumTarihi = new DateTime(2011, 7, 4), VeliAdSoyad = "Kemal Yıldız", VeliTelefon = "05312345678", Telefon = "", MevcutSeviye = SeviyeTuru.Orta };
            var ece = new Ogrenci { Ad = "Ece", Soyad = "Şahin", DogumTarihi = new DateTime(2017, 11, 20), VeliAdSoyad = "Derya Şahin", VeliTelefon = "05323456789", Telefon = "", MevcutSeviye = SeviyeTuru.Baslangic };
            var mert = new Ogrenci { Ad = "Mert", Soyad = "Çelik", DogumTarihi = new DateTime(2016, 1, 9), VeliAdSoyad = "Burak Çelik", VeliTelefon = "05334567890", Telefon = "", MevcutSeviye = SeviyeTuru.Baslangic };
            var defne = new Ogrenci { Ad = "Defne", Soyad = "Öztürk", DogumTarihi = new DateTime(2010, 5, 30), VeliAdSoyad = "Gül Öztürk", VeliTelefon = "05345678901", Telefon = "", MevcutSeviye = SeviyeTuru.Performans };
            var emre = new Ogrenci { Ad = "Emre", Soyad = "Aksoy", DogumTarihi = new DateTime(2012, 9, 15), VeliAdSoyad = "Hakan Aksoy", VeliTelefon = "05356789012", Telefon = "", MevcutSeviye = SeviyeTuru.Orta };
            var hakan = new Ogrenci { Ad = "Hakan", Soyad = "Polat", DogumTarihi = new DateTime(1988, 4, 2), Telefon = "05367890123", Eposta = "hakan.polat@ornek.com", MevcutSeviye = SeviyeTuru.Temel };
            var nazli = new Ogrenci { Ad = "Nazlı", Soyad = "Kurt", DogumTarihi = new DateTime(1995, 12, 18), Telefon = "05378901234", Eposta = "nazli.kurt@ornek.com", MevcutSeviye = SeviyeTuru.Temel, SaglikNotu = "Hafif astım, inhaler yanında bulunur." };
            context.Ogrenciler.AddRange(zeynep, ahmet, ece, mert, defne, emre, hakan, nazli);

            // ---- Kayıtlar (öğrenci - grup) ----
            var kZeynep = new Kayit { Ogrenci = zeynep, KursGrubu = miniklerA, KayitTarihi = new DateTime(2026, 9, 1) };
            var kEce = new Kayit { Ogrenci = ece, KursGrubu = miniklerA, KayitTarihi = new DateTime(2026, 9, 1) };
            var kMert = new Kayit { Ogrenci = mert, KursGrubu = suyaMerhaba, KayitTarihi = new DateTime(2026, 10, 3) };
            var kAhmet = new Kayit { Ogrenci = ahmet, KursGrubu = genclerB, KayitTarihi = new DateTime(2026, 9, 7) };
            var kEmre = new Kayit { Ogrenci = emre, KursGrubu = genclerB, KayitTarihi = new DateTime(2026, 9, 7) };
            var kDefne = new Kayit { Ogrenci = defne, KursGrubu = performans, KayitTarihi = new DateTime(2026, 9, 1) };
            var kHakan = new Kayit { Ogrenci = hakan, KursGrubu = yetiskinTemel, KayitTarihi = new DateTime(2026, 10, 5) };
            var kNazli = new Kayit { Ogrenci = nazli, KursGrubu = yetiskinTemel, KayitTarihi = new DateTime(2026, 11, 2) };
            context.Kayitlar.AddRange(kZeynep, kEce, kMert, kAhmet, kEmre, kDefne, kHakan, kNazli);

            // ---- Yoklamalar (son üç pazartesi) ----
            var dersGunleri = new[] { new DateTime(2026, 11, 30), new DateTime(2026, 12, 7), new DateTime(2026, 12, 14) };
            foreach (var gun in dersGunleri)
            {
                context.Yoklamalar.Add(new Yoklama { Kayit = kZeynep, DersTarihi = gun, Durum = YoklamaDurumu.Geldi });
                context.Yoklamalar.Add(new Yoklama { Kayit = kEce, DersTarihi = gun, Durum = YoklamaDurumu.Geldi });
                context.Yoklamalar.Add(new Yoklama { Kayit = kEmre, DersTarihi = gun, Durum = YoklamaDurumu.Geldi });
                // Ahmet son üç derse gelmedi -> "akıllı uyarı" örneği
                context.Yoklamalar.Add(new Yoklama { Kayit = kAhmet, DersTarihi = gun, Durum = YoklamaDurumu.Gelmedi });
            }

            // ---- Ödemeler ----
            context.Odemeler.AddRange(
                new Odeme { Kayit = kZeynep, Tutar = 1800m, OdemeTarihi = new DateTime(2026, 12, 2), Yontem = OdemeYontemi.KrediKarti, DonemAciklamasi = "Aralık 2026" },
                new Odeme { Kayit = kEce, Tutar = 1800m, OdemeTarihi = new DateTime(2026, 12, 3), Yontem = OdemeYontemi.Havale, DonemAciklamasi = "Aralık 2026" },
                new Odeme { Kayit = kDefne, Tutar = 2800m, OdemeTarihi = new DateTime(2026, 12, 1), Yontem = OdemeYontemi.Nakit, DonemAciklamasi = "Aralık 2026" },
                new Odeme { Kayit = kHakan, Tutar = 2000m, OdemeTarihi = new DateTime(2026, 11, 5), Yontem = OdemeYontemi.KrediKarti, DonemAciklamasi = "Kasım 2026" }
            );

            // ---- Zeynep'in gelişim değerlendirmeleri (yapay zekâ bu geçmişi yorumlayacak) ----
            context.GelisimDegerlendirmeleri.AddRange(
                new GelisimDegerlendirmesi { Ogrenci = zeynep, Antrenor = elif, Tarih = new DateTime(2026, 9, 15), NefesPuani = 5, KulacPuani = 5, AyakVurusPuani = 4, DayaniklilikPuani = 5, Sure25mSaniye = 38m, OnerilenSeviye = SeviyeTuru.Temel, AntrenorNotu = "Nefes alırken başını fazla kaldırıyor." },
                new GelisimDegerlendirmesi { Ogrenci = zeynep, Antrenor = elif, Tarih = new DateTime(2026, 10, 15), NefesPuani = 6, KulacPuani = 6, AyakVurusPuani = 5, DayaniklilikPuani = 6, Sure25mSaniye = 35m, OnerilenSeviye = SeviyeTuru.Temel, AntrenorNotu = "Yan nefese geçiş başladı." },
                new GelisimDegerlendirmesi { Ogrenci = zeynep, Antrenor = elif, Tarih = new DateTime(2026, 11, 15), NefesPuani = 7, KulacPuani = 7, AyakVurusPuani = 6, DayaniklilikPuani = 7, Sure25mSaniye = 32m, OnerilenSeviye = SeviyeTuru.Temel, AntrenorNotu = "Kulaç uzunluğu arttı." },
                new GelisimDegerlendirmesi { Ogrenci = zeynep, Antrenor = elif, Tarih = new DateTime(2026, 12, 14), NefesPuani = 8, KulacPuani = 8, AyakVurusPuani = 7, DayaniklilikPuani = 8, Sure25mSaniye = 29m, OnerilenSeviye = SeviyeTuru.Orta, AntrenorNotu = "Ayak vuruşu üzerinde çalışılmalı." },
                new GelisimDegerlendirmesi { Ogrenci = ahmet, Antrenor = elif, Tarih = new DateTime(2026, 11, 16), NefesPuani = 7, KulacPuani = 6, AyakVurusPuani = 7, DayaniklilikPuani = 5, Sure25mSaniye = 24m, OnerilenSeviye = SeviyeTuru.Orta, AntrenorNotu = "Dayanıklılık düşük, devamsızlık artıyor." }
            );

            context.SaveChanges();
        }
    }
}
