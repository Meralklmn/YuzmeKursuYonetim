using YuzmeKursu.Business.Abstract;
using YuzmeKursu.DataAccess.Abstract;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;

namespace YuzmeKursu.Business.Concrete
{
    public class PanoServis : IPanoServis
    {
        private readonly IRepository<Ogrenci> _ogrenciRepo;
        private readonly IRepository<KursGrubu> _grupRepo;
        private readonly IRepository<Kayit> _kayitRepo;
        private readonly IRepository<Yoklama> _yoklamaRepo;

        public PanoServis(IRepository<Ogrenci> ogrenciRepo, IRepository<KursGrubu> grupRepo,
                          IRepository<Kayit> kayitRepo, IRepository<Yoklama> yoklamaRepo)
        {
            _ogrenciRepo = ogrenciRepo;
            _grupRepo = grupRepo;
            _kayitRepo = kayitRepo;
            _yoklamaRepo = yoklamaRepo;
        }

        public List<(string Ay, int Katilim)> AylikKatilim(DateTime bugun, int aySayisi)
        {
            var baslangic = new DateTime(bugun.Year, bugun.Month, 1).AddMonths(-(aySayisi - 1));
            var yoklamalar = _yoklamaRepo.GetirHepsi(y => y.DersTarihi >= baslangic && y.DersTarihi <= bugun
                && (y.Durum == YoklamaDurumu.Geldi || y.Durum == YoklamaDurumu.Gec));
            var sonuc = new List<(string, int)>();
            for (int i = 0; i < aySayisi; i++)
            {
                var ay = baslangic.AddMonths(i);
                int sayi = yoklamalar.Count(y => y.DersTarihi.Year == ay.Year && y.DersTarihi.Month == ay.Month);
                sonuc.Add((ay.ToString("MMM"), sayi));
            }
            return sonuc;
        }

        public PanoOzeti Getir(DateTime bugun)
        {
            var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
            var ozet = new PanoOzeti
            {
                AktifOgrenci = _ogrenciRepo.Say(o => o.AktifMi)
            };

            var kayitlar = _kayitRepo.GetirHepsi(k => k.AktifMi,
                k => k.Ogrenci!, k => k.KursGrubu!, k => k.Odemeler, k => k.Yoklamalar);
            ozet.BuAyYeniKayit = kayitlar.Count(k => k.KayitTarihi >= ayBasi);

            // ---- Gruplar ve doluluk ----
            var gruplar = _grupRepo.GetirHepsi(g => g.AktifMi, g => g.Antrenor!, g => g.Havuz!, g => g.Kayitlar);
            ozet.AktifGrup = gruplar.Count;
            int toplamKontenjan = gruplar.Sum(g => g.Kontenjan);
            ozet.DolulukOrani = toplamKontenjan == 0 ? 0 : (double)gruplar.Sum(g => g.AktifOgrenciSayisi) / toplamKontenjan;
            ozet.HaftalikProgram = gruplar
                .OrderBy(g => ((int)g.Gun + 6) % 7)   // Pazartesi ilk gün
                .ThenBy(g => g.BaslangicSaati)
                .ToList();

            // ---- Son 30 günün devam oranı ----
            var otuzGunOnce = bugun.AddDays(-30);
            var yoklamalar = _yoklamaRepo.GetirHepsi(y => y.DersTarihi >= otuzGunOnce && y.DersTarihi <= bugun);
            ozet.DevamOrani = yoklamalar.Count == 0 ? 0 :
                (double)yoklamalar.Count(y => y.Durum == YoklamaDurumu.Geldi || y.Durum == YoklamaDurumu.Gec) / yoklamalar.Count;

            // ---- Bu ayın tahsilatı ve gecikmeler ----
            ozet.BuAyTahsilat = kayitlar.SelectMany(k => k.Odemeler)
                                        .Where(o => o.OdemeTarihi >= ayBasi)
                                        .Sum(o => o.Tutar);
            var gecikenler = bugun.Day > 5
                ? kayitlar.Where(k => !k.Odemeler.Any(o => o.OdemeTarihi >= ayBasi)).ToList()
                : new List<Kayit>();
            ozet.GecikenOdeme = gecikenler.Count;

            // ---- Akıllı uyarılar ----
            foreach (var grup in gruplar.Where(g => g.DoluMu))
                ozet.Uyarilar.Add(new Uyari
                {
                    Tur = UyariTuru.Kontenjan,
                    Baslik = "Kontenjan dolu",
                    Metin = $"{grup.Ad} grubunda boş yer kalmadı ({grup.Kontenjan} kişi)."
                });

            foreach (var kayit in kayitlar)
            {
                var sonUc = kayit.Yoklamalar.OrderByDescending(y => y.DersTarihi).Take(3).ToList();
                if (sonUc.Count == 3 && sonUc.All(y => y.Durum == YoklamaDurumu.Gelmedi))
                    ozet.Uyarilar.Add(new Uyari
                    {
                        Tur = UyariTuru.Devamsizlik,
                        Baslik = "Devamsızlık",
                        Metin = $"{kayit.Ogrenci?.AdSoyad} son 3 derse katılmadı ({kayit.KursGrubu?.Ad})."
                    });
            }

            if (gecikenler.Count > 0)
                ozet.Uyarilar.Add(new Uyari
                {
                    Tur = UyariTuru.Odeme,
                    Baslik = "Ödeme",
                    Metin = $"{gecikenler.Count} kaydın {bugun:MMMM} ödemesi gecikmede: " +
                            string.Join(", ", gecikenler.Select(k => k.Ogrenci?.AdSoyad).Take(4)) +
                            (gecikenler.Count > 4 ? "..." : ".")
                });

            return ozet;
        }
    }
}
