using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraReports.UI;
using YuzmeKursu.Entities.Enums;
using YuzmeKursu.UI.Formlar;
using YuzmeKursu.UI.Formlar.Temel;
using YuzmeKursu.UI.Kontroller;
using YuzmeKursu.UI.Yardimcilar;
using OgrenciVarligi = YuzmeKursu.Entities.Concrete.Ogrenci;

namespace YuzmeKursu.UI.Raporlar
{
    /// <summary>PDF raporlarının seçilip önizlendiği / kaydedildiği sayfa.</summary>
    public class RaporlarForm : XtraForm, IYenilenebilir
    {
        private readonly UygulamaServisleri _s;
        private readonly LookUpEdit _lkpOgrenci = new();

        public RaporlarForm(UygulamaServisleri servisler)
        {
            _s = servisler;
            Text = "Raporlar";
            BackColor = Tema.Zemin;

            var baslik = new SayfaBasligi("Raporlar") { AltBaslik = "Raporları önizleyin, yazdırın veya PDF olarak kaydedin" };

            _lkpOgrenci.Properties.DisplayMember = nameof(OgrenciVarligi.AdSoyad);
            _lkpOgrenci.Properties.ValueMember = nameof(OgrenciVarligi.Id);
            _lkpOgrenci.Properties.Columns.Add(new LookUpColumnInfo(nameof(OgrenciVarligi.AdSoyad), "Öğrenci"));
            _lkpOgrenci.Properties.NullText = "Öğrenci seçin";
            _lkpOgrenci.Properties.ShowHeader = false;

            var izgara = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Tema.Zemin };
            izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            izgara.Controls.Add(RaporKarti(Simge.Grafik, Tema.Mor, Tema.MorAcik, "Öğrenci Gelişim Karnesi",
                "Veliye verilebilecek karne: öğrenci bilgileri, devam durumu, gelişim grafiği, değerlendirme geçmişi ve yapay zekâ yorumu.",
                KarneOlustur, _lkpOgrenci), 0, 0);
            izgara.Controls.Add(RaporKarti(Simge.Para, Tema.Yesil, Tema.YesilAcik, "Ödeme Raporu",
                "Tüm ödemelerin tarih, öğrenci, grup, dönem, yöntem ve tutar bilgileriyle toplam tahsilat.",
                OdemeRaporu), 1, 0);
            izgara.Controls.Add(RaporKarti(Simge.Takvim, Tema.Ana, Tema.AnaAcik, "Haftalık Ders Programı",
                "Kurs gruplarının gün, saat, havuz, antrenör ve doluluk bilgileri.",
                DersProgrami), 0, 1);
            izgara.Controls.Add(RaporKarti(Simge.Kisiler, Tema.Turuncu, Tema.TuruncuAcik, "Öğrenci Listesi",
                "Aktif öğrencilerin yaş, seviye, iletişim ve veli bilgileri.",
                OgrenciListesi), 1, 1);

            Controls.Add(izgara);
            Controls.Add(baslik);
            Load += (s, e) => Yenile();
        }

        public void Yenile()
        {
            Mesaj.Dene(this, () =>
            {
                var secili = _lkpOgrenci.EditValue;
                var ogrenciler = _s.Gelisim.AktifOgrenciler();
                _lkpOgrenci.Properties.DataSource = ogrenciler;
                _lkpOgrenci.EditValue = secili ?? _s.Gelisim.DegerlendirilenOgrenciler().FirstOrDefault()?.Id;
            });
        }

        // ---------------- Rapor üreticiler ----------------

        private XtraReport? KarneOlustur()
        {
            if (_lkpOgrenci.EditValue is not int id)
            {
                Mesaj.Uyari(this, "Lütfen karnesi hazırlanacak öğrenciyi seçin.");
                return null;
            }
            return RaporOlusturucu.GelisimKarnesi(_s.Rapor.GelisimKarnesi(id));
        }

        private XtraReport OdemeRaporu()
        {
            var odemeler = _s.Odeme.Listele();
            return RaporOlusturucu.TabloRaporu("Ödeme Raporu", $"{DateTime.Today:dd.MM.yyyy} itibarıyla tüm ödemeler",
                new[] { "Tarih", "Öğrenci", "Grup", "Dönem", "Yöntem", "Tutar" },
                new[] { 1f, 1.8f, 1.6f, 1.2f, 1.1f, 1f },
                odemeler.Select(o => new[]
                {
                    o.OdemeTarihi.ToString("dd.MM.yyyy"), o.Kayit?.Ogrenci?.AdSoyad ?? "", o.Kayit?.KursGrubu?.Ad ?? "",
                    o.DonemAciklamasi ?? "", o.Yontem.Aciklama(), $"₺{o.Tutar:#,0.##}"
                }),
                $"Toplam tutar: ₺{odemeler.Sum(o => o.Tutar):#,0.##}");
        }

        private XtraReport DersProgrami()
        {
            var gruplar = _s.KursGrubu.Listele();
            return RaporOlusturucu.TabloRaporu("Haftalık Ders Programı", $"{DateTime.Today:dd MMMM yyyy} haftası",
                new[] { "Gün", "Saat", "Grup", "Seviye", "Antrenör", "Havuz", "Doluluk" },
                new[] { 1f, 0.8f, 1.5f, 1f, 1.4f, 1.3f, 0.9f },
                gruplar.Select(g => new[]
                {
                    g.Gun.Aciklama(), $"{g.BaslangicSaati:hh\\:mm} ({g.SureDakika} dk)", g.Ad, g.Seviye.Aciklama(),
                    g.Antrenor?.AdSoyad ?? "", g.Havuz?.Ad ?? "", $"{g.AktifOgrenciSayisi}/{g.Kontenjan}"
                }));
        }

        private XtraReport OgrenciListesi()
        {
            var ogrenciler = _s.Ogrenci.Listele().OrderBy(o => o.Ad).ToList();
            return RaporOlusturucu.TabloRaporu("Öğrenci Listesi", $"{ogrenciler.Count} aktif öğrenci",
                new[] { "Ad Soyad", "Yaş", "Seviye", "Telefon", "Veli", "Veli Telefonu" },
                new[] { 1.6f, 0.5f, 1f, 1.2f, 1.5f, 1.2f },
                ogrenciler.Select(o => new[]
                {
                    o.AdSoyad, o.Yas.ToString(), o.MevcutSeviye.Aciklama(), o.Telefon,
                    o.VeliAdSoyad ?? "-", o.VeliTelefon ?? "-"
                }));
        }

        // ---------------- Kart ----------------

        private Control RaporKarti(string simge, Color renk, Color zemin, string baslik, string aciklama,
                                   Func<XtraReport?> uret, Control? ekKontrol = null)
        {
            var kart = new YuvarlakPanel { Dock = DockStyle.Fill, Margin = new Padding(Tema.Px(8)), Padding = new Padding(Tema.Px(22)) };
            var ikon = new IkonDaire { Icerik = simge, Dolgu = zemin, IcerikRengi = renk, Punto = 16f, Size = new Size(Tema.Px(54), Tema.Px(54)) };
            var lblBaslik = Tema.Etiket(baslik, Tema.Koyu(14f), Tema.Baslik);
            var lblAciklama = Tema.Etiket(aciklama, Tema.Yazi(10f), Tema.Ikincil);

            var onizle = new YuvarlakButon { Text = "Önizle / Yazdır", Ikon = Simge.Rapor, Height = Tema.Px(40), Yaricap = Tema.Px(20), Kenar = Tema.Cizgi, IkonRengi = renk }.Sigdir(14);
            var pdf = new YuvarlakButon
            {
                Text = "PDF Olarak Kaydet", Ikon = Simge.Onay, Height = Tema.Px(40), Yaricap = Tema.Px(20),
                Dolgu = Tema.Ana, UzerindeDolgu = Color.FromArgb(29, 78, 216), YaziRengi = Color.White
            }.Sigdir(14);
            onizle.Click += (s, e) => Mesaj.Dene(this, () => { var r = uret(); if (r != null) RaporOlusturucu.Onizle(r); });
            pdf.Click += (s, e) => Mesaj.Dene(this, () => { var r = uret(); if (r != null) RaporOlusturucu.PdfKaydet(this, r, baslik.Replace(' ', '_')); });

            kart.Controls.AddRange(new Control[] { ikon, lblBaslik, lblAciklama, onizle, pdf });
            if (ekKontrol != null)
                kart.Controls.Add(ekKontrol);

            kart.Resize += (s, e) =>
            {
                int x = Tema.Px(22);
                ikon.Location = new Point(x, Tema.Px(22));
                lblBaslik.Location = new Point(ikon.Right + Tema.Px(14), ikon.Top + Tema.Px(4));
                lblAciklama.MaximumSize = new Size(kart.Width - lblBaslik.Left - Tema.Px(22), 0);
                lblAciklama.Location = new Point(lblBaslik.Left, lblBaslik.Bottom + Tema.Px(6));
                int y = Math.Max(lblAciklama.Bottom, ikon.Bottom) + Tema.Px(18);
                if (ekKontrol != null)
                {
                    ekKontrol.Location = new Point(lblBaslik.Left, y);
                    ekKontrol.Width = Math.Min(Tema.Px(320), kart.Width - lblBaslik.Left - Tema.Px(22));
                    y = ekKontrol.Bottom + Tema.Px(14);
                }
                onizle.Location = new Point(lblBaslik.Left, y);
                pdf.Location = new Point(onizle.Right + Tema.Px(10), y);
            };
            return kart;
        }
    }
}
