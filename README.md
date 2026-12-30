# 🏊 AquaMind – Yapay Zekâ Destekli Yüzme Kursu Yönetim ve Gelişim Takip Sistemi

Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü, **YMH219 Nesne Tabanlı Programlama** dersi dönem projesi.

AquaMind; bir yüzme kursunun öğrenci, antrenör, havuz, kurs grubu, yoklama ve ödeme işlemlerini yöneten,
öğrencilerin gelişimini puan ve sürelerle takip eden ve **Google Gemini yapay zekâsı** ile gelişim yorumu,
seviye önerisi ve antrenman önerisi üreten bir Windows masaüstü uygulamasıdır.

## Özellikler

- **Ana sayfa (pano):** Aktif öğrenci, kurs grubu, 30 günlük devam oranı ve aylık tahsilat kartları; yaklaşan dersler; aylık katılım grafiği; kurs grubu kartları; hızlı işlemler
- **Öğrenci, antrenör, kurs grubu yönetimi:** Listeleme, arama, ekleme, düzenleme, silme / pasife alma, Excel'e aktarma
- **Yoklama:** Grup ve tarih seçerek tablo üzerinde Geldi / Gelmedi / İzinli / Geç işaretleme
- **Ödemeler:** Ödeme alma, toplam tahsilat, geciken ödeme takibi
- **Gelişim takibi:** Nefes, kulaç, ayak vuruşu, dayanıklılık (1-10) ve 25 m süresi; çift eksenli gelişim grafiği
- **Yapay zekâ (Google Gemini):**
  - Öğrencinin değerlendirme geçmişinden gelişim yorumu, seviye önerisi ve haftalık antrenman önerileri
  - Kurs verilerini bilen sohbet asistanı (serbest soru-cevap)
  - API anahtarı yoksa veya servis yoğunsa kural tabanlı cevaplara otomatik geri dönüş
- **Akıllı uyarılar:** Kontenjanı dolan gruplar, üst üste 3 derse gelmeyen öğrenciler, geciken ödemeler
- **PDF raporlar (DevExpress XtraReports):** Öğrenci gelişim karnesi, ödeme raporu, haftalık ders programı, öğrenci listesi
- **İş kuralları:** Kontenjan, yaş / veli zorunluluğu, seviye uyumu, havuz ve antrenör saat çakışması, ileri tarih kontrolleri vb.

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| IDE / Dil | Visual Studio 2026, C# (.NET 10, Windows Forms) |
| Arayüz | DevExpress WinForms v26.1 (GridControl, ChartControl, LayoutControl, LookUpEdit, TrackBarControl, RadioGroup, XtraReports, XtraMessageBox …) |
| Veritabanı | SQLite + Entity Framework Core 10 |
| Yapay zekâ | Google Gemini API (`generateContent`, HttpClient ile) |
| Kurulum | Inno Setup 6 |
| Sürüm kontrolü | Git / GitHub |

## Mimari

Katmanlı mimari kullanılmıştır:

```
YuzmeKursu.Entities     → Varlık sınıfları (BaseEntity, Kisi → Ogrenci / Antrenor, KursGrubu, Kayit, Yoklama, Odeme, GelisimDegerlendirmesi), enum'lar
YuzmeKursu.DataAccess   → EF Core DbContext, ilişkiler, generic repository (IRepository<T> / EfRepository<T>), örnek veriler
YuzmeKursu.Business     → Servisler ve iş kuralları (Ogrenci, Antrenor, KursGrubu, Kayit, Yoklama, Odeme, Gelisim, Pano, Rapor, Gemini)
YuzmeKursu.UI           → DevExpress WinForms arayüzü, özel çizimli bileşenler, PDF raporlar
```

**Kullanılan OOP kavramları:** soyut sınıflar (`BaseEntity`, `Kisi`, `ListeFormuTemel<T>`, `DuzenlemeFormuTemel`),
kalıtım ve çok biçimlilik (`Kisi.RolAciklamasi()`, `override` edilen form üyeleri), arayüzler (`IEntity`, `IRepository<T>`,
servis arayüzleri, `IYapayZekaServis`), generic yapılar, kapsülleme (property içinde doğrulama), özel istisna sınıfları
(`IsKuraliException`, `VeriErisimException`, `YapayZekaException`) ve try/catch ile hata yönetimi.

## Veritabanı

Tablolar: `Ogrenciler`, `Antrenorler`, `Havuzlar`, `KursGruplari`, `Kayitlar` (öğrenci–grup çoka-çok ara tablosu),
`Yoklamalar`, `Odemeler`, `GelisimDegerlendirmeleri`.
Veritabanı ilk açılışta `%LocalAppData%\AquaMind\yuzmekursu.db` konumunda otomatik oluşturulur ve örnek verilerle doldurulur.

## Kurulum ve Çalıştırma (geliştirici)

1. Repoyu klonlayın: `git clone https://github.com/Meralklmn/YuzmeKursuYonetim.git`
2. **DevExpress WinForms v26.1** kurulu olmalıdır (lisanslı veya 30 günlük deneme sürümü).
3. Visual Studio 2026 ile `YuzmeKursuYonetim.slnx` dosyasını açın.
4. **Yapay zekâ için (isteğe bağlı):** `YuzmeKursu.UI/appsettings.example.json` dosyasını aynı klasöre
   `appsettings.json` adıyla kopyalayın ve [Google AI Studio](https://aistudio.google.com)'dan aldığınız API anahtarını yazın.
   Bu dosya `.gitignore` ile repoya gönderilmez. Anahtar yoksa uygulama yapay zekâ olmadan çalışır.
5. `YuzmeKursu.UI` projesini başlangıç projesi yapıp çalıştırın (F5).

## Kurulum Dosyası (setup.exe) Oluşturma

1. [Inno Setup 6](https://jrsoftware.org/isinfo.php)'yı kurun.
2. `kurulum/yayinla.bat` dosyasını çalıştırın. Uygulama `yayin/` klasörüne yayınlanır ve
   `kurulum/cikti/AquaMind_Kurulum_1.0.0.exe` kurulum dosyası oluşturulur.
3. Kurulum sihirbazında Gemini API anahtarı isteğe bağlı olarak girilebilir; anahtar kullanıcının kendi klasörüne kaydedilir.

## Proje Raporu

YMH219 dersi final raporu `Rapor/` klasöründedir:

- [AquaMind_Proje_Raporu.pdf](Rapor/AquaMind_Proje_Raporu.pdf)
- [AquaMind_Proje_Raporu.docx](Rapor/AquaMind_Proje_Raporu.docx)

## Yapay Zekâ Kullanımı Hakkında

- Uygulamanın yapay zekâ özellikleri Google Gemini API'si ile çalışır; üretilen yorumlar antrenör kararını destekler, yerine geçmez.
- Proje geliştirilirken kod yazımında yapay zekâ asistanından (Claude) yardım alınmıştır.

## Geliştirici

Meral Kölemen – [@Meralklmn](https://github.com/Meralklmn)
