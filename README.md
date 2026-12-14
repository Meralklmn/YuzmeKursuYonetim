# 🏊 Yapay Zekâ Destekli Yüzme Kursu Yönetim ve Gelişim Takip Sistemi

Nesne Tabanlı Programlama dersi dönem projesi. Bir yüzme kursunun öğrenci, antrenör, havuz, kurs grubu,
yoklama ve ödeme işlemlerini yöneten; öğrencilerin gelişimini puanlarla takip edip **yapay zekâ ile
yorum ve seviye önerisi** üreten bir Windows Forms masaüstü uygulamasıdır.

> 🚧 Proje geliştirme aşamasındadır.

## Özellikler (planlanan)
- Öğrenci, antrenör, havuz ve kurs grubu yönetimi (CRUD)
- Gruplara öğrenci kaydı, kontenjan kontrolü
- Ders yoklaması
- Ödeme takibi
- Öğrenci gelişim değerlendirmeleri (nefes, kulaç, ayak vuruşu, dayanıklılık, 25 m süresi)
- **Yapay zekâ:** değerlendirme geçmişinden gelişim yorumu ve seviye/antrenman önerisi
- Raporlama ve Excel/PDF dışa aktarma

## Kullanılan Teknolojiler
| Alan | Teknoloji |
|---|---|
| IDE / Dil | Visual Studio 2026, C# (.NET 10) |
| Arayüz | DevExpress WinForms |
| Veritabanı | SQLite + Entity Framework Core |
| Yapay zekâ | Google Gemini API (HttpClient) |
| Sürüm kontrolü | Git / GitHub |

## Mimari
Katmanlı yapı:
```
YuzmeKursu.Entities     → Varlık sınıfları, enum'lar, soyut sınıflar/arayüzler
YuzmeKursu.DataAccess   → EF Core DbContext, generic repository
YuzmeKursu.Business     → İş kuralları, doğrulama, yapay zekâ servisi
YuzmeKursu.UI           → DevExpress WinForms arayüzü
```

## Veritabanı Tabloları
Ogrenciler, Antrenorler, Havuzlar, KursGruplari, Kayitlar, Yoklamalar, Odemeler, GelisimDegerlendirmeleri

## Kurulum ve Çalıştırma
1. Repoyu klonlayın: `git clone <repo-adresi>`
2. Visual Studio 2026 ile `YuzmeKursuYonetim.slnx` dosyasını açın.
3. DevExpress WinForms (deneme veya lisanslı) kurulu olmalıdır.
4. `YuzmeKursu.UI` içindeki `appsettings.example.json` dosyasını `appsettings.json` olarak kopyalayıp
   kendi Gemini API anahtarınızı girin.
5. `YuzmeKursu.UI` projesini başlangıç projesi yapıp çalıştırın (veritabanı ilk açılışta otomatik oluşur).

## Geliştirici
Ad Soyad – Öğrenci No
