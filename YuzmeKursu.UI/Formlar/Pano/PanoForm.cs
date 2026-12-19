using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;
using YuzmeKursu.UI.Kontroller;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Formlar.Pano
{
    /// <summary>
    /// Ana sayfa: karşılama bandı, özet kartları, yaklaşan dersler, katılım grafiği,
    /// yapay zekâ asistanı, kurs grupları ve hızlı işlemler.
    /// </summary>
    public class PanoForm : XtraForm, IYenilenebilir
    {
        private readonly UygulamaServisleri _s;
        private readonly IGezinti _gezinti;
        private readonly TableLayoutPanel _kok;
        private readonly AsistanPaneli _asistan;

        private readonly Label _lblOgrenci = Deger(), _lblOgrenciAlt = Degisim();
        private readonly Label _lblGrup = Deger(), _lblGrupAlt = Degisim();
        private readonly Label _lblDevam = Deger(), _lblDevamAlt = Degisim();
        private readonly Label _lblTahsilat = Deger(), _lblTahsilatAlt = Degisim();

        private readonly Panel _derslerGovde = new() { Dock = DockStyle.Fill, BackColor = Color.White };
        private readonly ChartControl _grafik = new();
        private readonly ComboBoxEdit _cmbDonem = new();
        private readonly TableLayoutPanel _kurslar = new() { Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 4, RowCount = 1 };

        public PanoForm(UygulamaServisleri servisler, IGezinti gezinti)
        {
            _s = servisler;
            _gezinti = gezinti;
            Text = "Ana Sayfa";
            BackColor = Tema.Zemin;
            AutoScroll = true;

            _asistan = new AsistanPaneli(new AsistanBot(servisler)) { Dock = DockStyle.Fill, Margin = Bosluk() };

            _kok = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, RowCount = 4, BackColor = Tema.Zemin };
            _kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _kok.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Tema.Px(380)));
            _kok.RowStyles.Add(new RowStyle(SizeType.Absolute, Tema.Px(236)));
            _kok.RowStyles.Add(new RowStyle(SizeType.Absolute, Tema.Px(116)));
            _kok.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            _kok.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            _kok.Controls.Add(Karsilama(), 0, 0);
            _kok.Controls.Add(_asistan, 1, 0);
            _kok.SetRowSpan(_asistan, 3);
            _kok.Controls.Add(OzetKartlari(), 0, 1);
            _kok.Controls.Add(OrtaSatir(), 0, 2);
            _kok.Controls.Add(KursGruplari(), 0, 3);
            _kok.Controls.Add(HizliIslemler(), 1, 3);

            Controls.Add(_kok);
            Resize += (s, e) => YuksekligiAyarla();
            Load += (s, e) => { YuksekligiAyarla(); Yenile(); };
        }

        public void AsistanaOdaklan() => _asistan.Odaklan();

        private void YuksekligiAyarla()
        {
            _kok.Height = Math.Max(ClientSize.Height, Tema.Px(960));
        }

        private static Padding Bosluk() => new(Tema.Px(8));

        // =============================== Bölümler ===============================

        private Control Karsilama()
        {
            var band = new YuvarlakPanel
            {
                Dock = DockStyle.Fill,
                Margin = Bosluk(),
                Dolgu = Color.FromArgb(10, 42, 94),
                Dolgu2 = Color.FromArgb(14, 120, 200),
                DegradeAcisi = 0f,
                Dalgalar = true,
                Yaricap = Tema.Px(18)
            };
            var ust = Tema.Etiket("Daha Sağlıklı Bir Sen İçin", Tema.Koyu(16f), Color.White);
            var buyuk = Tema.Etiket("Yüzme!", Tema.Koyu(32f, FontStyle.Bold | FontStyle.Italic), Tema.Camgobegi);
            var alt = Tema.Etiket("Yüzme kurslarınızı kolayca yönetin,\nöğrencilerinizin gelişimini takip edin.", Tema.Yazi(10.5f), Color.FromArgb(225, 236, 250));
            var buton = new YuvarlakButon
            {
                Text = "Yeni Öğrenci Ekle",
                SagIkon = Simge.Ileri,
                Dolgu = Color.White,
                UzerindeDolgu = Tema.AnaAcik,
                YaziRengi = Tema.Baslik,
                Yaricap = Tema.Px(20),
                Height = Tema.Px(40),
                Font = Tema.Kalin(10f)
            }.Sigdir(16);
            buton.Click += (s, e) => _gezinti.YeniOgrenci();

            band.Controls.AddRange(new Control[] { ust, buyuk, alt, buton });
            band.Resize += (s, e) =>
            {
                int x = Tema.Px(30);
                ust.Location = new Point(x, Tema.Px(18));
                buyuk.Location = new Point(x - Tema.Px(4), ust.Bottom - Tema.Px(6));
                alt.Location = new Point(x, buyuk.Bottom - Tema.Px(4));
                buton.Location = new Point(x, alt.Bottom + Tema.Px(10));
            };
            return band;
        }

        private Control OzetKartlari()
        {
            var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0), BackColor = Tema.Zemin };
            for (int i = 0; i < 4; i++)
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tablo.Controls.Add(KpiKart(Simge.Kisiler, Tema.Ana, Tema.AnaAcik, "Aktif Öğrenci", _lblOgrenci, _lblOgrenciAlt), 0, 0);
            tablo.Controls.Add(KpiKart(Simge.Takvim, Tema.Mor, Tema.MorAcik, "Aktif Kurs Grubu", _lblGrup, _lblGrupAlt), 1, 0);
            tablo.Controls.Add(KpiKart(Simge.Yildiz, Tema.Turuncu, Tema.TuruncuAcik, "Devam (30 gün)", _lblDevam, _lblDevamAlt), 2, 0);
            tablo.Controls.Add(KpiKart(Simge.Para, Tema.Yesil, Tema.YesilAcik, $"{DateTime.Today:MMMM} Tahsilatı", _lblTahsilat, _lblTahsilatAlt), 3, 0);
            return tablo;
        }

        private static Control KpiKart(string simge, Color renk, Color zemin, string baslik, Label deger, Label alt)
        {
            var kart = new YuvarlakPanel { Dock = DockStyle.Fill, Margin = Bosluk(), Padding = new Padding(Tema.Px(16)) };
            var ikon = new IkonDaire { Icerik = simge, Dolgu = zemin, IcerikRengi = renk, Punto = 14f, Size = new Size(Tema.Px(46), Tema.Px(46)) };
            var lblBaslik = Tema.Etiket(baslik, Tema.Yazi(9.5f), Tema.Ikincil);
            kart.Controls.AddRange(new Control[] { ikon, lblBaslik, deger, alt });
            void Yerlestir()
            {
                ikon.Location = new Point(Tema.Px(14), (kart.Height - ikon.Height) / 2);
                int x = ikon.Right + Tema.Px(12);
                int ustY = (kart.Height - (lblBaslik.Height + deger.Height + alt.Height - Tema.Px(6))) / 2;
                lblBaslik.Location = new Point(x, ustY);
                deger.Location = new Point(x - Tema.Px(2), lblBaslik.Bottom - Tema.Px(2));
                alt.Location = new Point(x, deger.Bottom - Tema.Px(4));
            }
            kart.Resize += (s, e) => Yerlestir();
            deger.SizeChanged += (s, e) => Yerlestir();
            return kart;
        }

        private Control OrtaSatir()
        {
            var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0), BackColor = Tema.Zemin };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ---- Yaklaşan dersler ----
            var dersler = Kart(Simge.Takvim, "Yaklaşan Dersler", "Tümünü Gör", () => _gezinti.Git(AnaForm.KursGruplari), _derslerGovde);

            // ---- Katılım grafiği ----
            _cmbDonem.Properties.Items.AddRange(new object[] { "Son 3 Ay", "Son 6 Ay" });
            _cmbDonem.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            _cmbDonem.SelectedIndex = 0;
            _cmbDonem.Width = Tema.Px(110);
            _cmbDonem.SelectedIndexChanged += (s, e) => GrafigiCiz();

            _grafik.Dock = DockStyle.Fill;
            _grafik.BackColor = Color.White;
            _grafik.BorderOptions.Visibility = DefaultBoolean.False;
            _grafik.Legend.Visibility = DefaultBoolean.False;
            _grafik.CrosshairEnabled = DefaultBoolean.True;
            var grafikKart = Kart(Simge.Grafik, "Katılım Analizi", null, null, _grafik, _cmbDonem);

            tablo.Controls.Add(dersler, 0, 0);
            tablo.Controls.Add(grafikKart, 1, 0);
            return tablo;
        }

        private Control KursGruplari() =>
            Kart(Simge.Yildiz, "Kurs Gruplarım", "Tüm Gruplar", () => _gezinti.Git(AnaForm.KursGruplari), _kurslar);

        private Control HizliIslemler()
        {
            var izgara = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Color.White };
            izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            izgara.Controls.Add(new KutuButon(Simge.KisiEkle, "Yeni Öğrenci Ekle", _gezinti.YeniOgrenci), 0, 0);
            izgara.Controls.Add(new KutuButon(Simge.Rapor, "Rapor Al", () => _gezinti.Yakinda("Raporlama", "20 Aralık")), 1, 0);
            izgara.Controls.Add(new KutuButon(Simge.Takvim, "Ders Programı", () => _gezinti.Git(AnaForm.KursGruplari)), 0, 1);
            izgara.Controls.Add(new KutuButon(Simge.Liste, "Yoklama Al", () => _gezinti.Git(AnaForm.Yoklama)), 1, 1);
            return Kart(Simge.Ampul, "Hızlı İşlemler", null, null, izgara);
        }

        /// <summary>Başlıklı beyaz kart: solda simge + başlık, sağda bağlantı veya ek kontrol.</summary>
        private static Control Kart(string simge, string baslik, string? baglanti, Action? baglantiTik, Control govde, Control? sagKontrol = null)
        {
            var kart = new YuvarlakPanel { Dock = DockStyle.Fill, Margin = Bosluk(), Padding = new Padding(Tema.Px(18), Tema.Px(14), Tema.Px(18), Tema.Px(14)) };
            var ust = new Panel { Dock = DockStyle.Top, Height = Tema.Px(40), BackColor = Color.White };
            var ikon = Tema.Etiket(simge, Tema.Ikon(13f), Tema.Ana);
            ikon.Location = new Point(0, Tema.Px(6));
            var lbl = Tema.Etiket(baslik, Tema.Koyu(12f), Tema.Baslik);
            lbl.Location = new Point(Tema.Px(28), Tema.Px(2));
            ust.Controls.Add(ikon);
            ust.Controls.Add(lbl);

            Control? sag = sagKontrol;
            if (baglanti != null)
            {
                var link = new YuvarlakButon
                {
                    Text = baglanti,
                    SagIkon = Simge.Ileri,
                    Font = Tema.Kalin(9f),
                    Height = Tema.Px(30),
                    Dolgu = Color.White,
                    UzerindeDolgu = Tema.AnaAcik,
                    YaziRengi = Tema.Ana,
                    Yaricap = Tema.Px(15)
                }.Sigdir(8);
                link.Click += (s, e) => baglantiTik?.Invoke();
                sag = link;
            }
            if (sag != null)
            {
                ust.Controls.Add(sag);
                ust.Resize += (s, e) => sag.Location = new Point(ust.Width - sag.Width, Math.Max(0, (Tema.Px(34) - sag.Height) / 2));
            }

            govde.Dock = DockStyle.Fill;
            kart.Controls.Add(govde);
            kart.Controls.Add(ust);
            return kart;
        }

        // =============================== Veri ===============================

        public void Yenile()
        {
            Mesaj.Dene(this, () =>
            {
                var ozet = _s.Pano.Getir(DateTime.Today);

                _lblOgrenci.Text = ozet.AktifOgrenci.ToString();
                _lblOgrenciAlt.Text = $"↑ bu ay {ozet.BuAyYeniKayit} yeni kayıt";

                _lblGrup.Text = ozet.AktifGrup.ToString();
                _lblGrupAlt.Text = $"ortalama %{ozet.DolulukOrani * 100:0} dolu";
                _lblGrupAlt.ForeColor = Tema.Ikincil;

                _lblDevam.Text = $"%{ozet.DevamOrani * 100:0}";
                _lblDevamAlt.Text = ozet.DevamOrani >= 0.85 ? "hedefin üzerinde" : "hedef: %85";
                _lblDevamAlt.ForeColor = ozet.DevamOrani >= 0.85 ? Tema.Yesil : Tema.Turuncu;

                _lblTahsilat.Text = $"₺{ozet.BuAyTahsilat:#,0}";
                _lblTahsilatAlt.Text = ozet.GecikenOdeme > 0 ? $"{ozet.GecikenOdeme} ödeme gecikmede" : "geciken ödeme yok";
                _lblTahsilatAlt.ForeColor = ozet.GecikenOdeme > 0 ? Tema.Turuncu : Tema.Yesil;

                YaklasanDersleriDoldur(ozet.HaftalikProgram);
                KursKartlariniDoldur(ozet.HaftalikProgram);
                GrafigiCiz();
            });
        }

        private void YaklasanDersleriDoldur(List<KursGrubu> gruplar)
        {
            var simdi = DateTime.Now;
            var yaklasanlar = gruplar
                .Select(g =>
                {
                    int fark = ((int)g.Gun - (int)simdi.DayOfWeek + 7) % 7;
                    var zaman = simdi.Date.AddDays(fark).Add(g.BaslangicSaati);
                    if (zaman < simdi) zaman = zaman.AddDays(7);
                    return (Grup: g, Zaman: zaman);
                })
                .OrderBy(x => x.Zaman)
                .Take(3)
                .ToList();

            _derslerGovde.SuspendLayout();
            _derslerGovde.Controls.Clear();
            for (int i = yaklasanlar.Count - 1; i >= 0; i--)
                _derslerGovde.Controls.Add(new DersSatiri(yaklasanlar[i].Grup, yaklasanlar[i].Zaman) { Dock = DockStyle.Top });
            if (yaklasanlar.Count == 0)
                _derslerGovde.Controls.Add(Tema.Etiket("Planlanmış ders yok.", Tema.Yazi(10f), Tema.Ikincil));
            _derslerGovde.ResumeLayout();
        }

        private void KursKartlariniDoldur(List<KursGrubu> gruplar)
        {
            _kurslar.SuspendLayout();
            _kurslar.Controls.Clear();
            _kurslar.ColumnStyles.Clear();
            _kurslar.RowStyles.Clear();
            _kurslar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int i = 0; i < 4; i++)
                _kurslar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var secilenler = gruplar.OrderByDescending(g => g.AktifOgrenciSayisi).Take(4).ToList();
            for (int i = 0; i < secilenler.Count; i++)
                _kurslar.Controls.Add(new KursKarti(secilenler[i]) { Dock = DockStyle.Fill, Margin = new Padding(Tema.Px(5)) }, i, 0);
            _kurslar.ResumeLayout();
        }

        private void GrafigiCiz()
        {
            int ay = _cmbDonem.SelectedIndex == 1 ? 6 : 3;
            var veri = _s.Pano.AylikKatilim(DateTime.Today, ay);

            _grafik.Series.Clear();
            var seri = new Series("Katılım", ViewType.SplineArea) { ArgumentScaleType = ScaleType.Qualitative };
            foreach (var (etiket, sayi) in veri)
                seri.Points.Add(new SeriesPoint(etiket, sayi));
            seri.LabelsVisibility = DefaultBoolean.False;
            seri.CrosshairLabelPattern = "{A}: {V} katılım";
            if (seri.View is SplineAreaSeriesView gorunum)
            {
                gorunum.Color = Tema.Ana;
                gorunum.Transparency = 175;
                gorunum.Border.Color = Tema.Ana;
                gorunum.Border.Thickness = 3;
                gorunum.Border.Visibility = DefaultBoolean.True;
                gorunum.MarkerVisibility = DefaultBoolean.True;
                gorunum.MarkerOptions.Color = Tema.Ana;
                gorunum.MarkerOptions.Size = 9;
            }
            _grafik.Series.Add(seri);

            if (_grafik.Diagram is XYDiagram d)
            {
                d.DefaultPane.BorderVisible = false;
                d.DefaultPane.BackColor = Color.White;
                d.AxisY.GridLines.Color = Tema.Cizgi;
                d.AxisY.Color = Color.White;
                d.AxisX.Color = Tema.Cizgi;
                d.AxisY.Label.TextColor = Tema.Ikincil;
                d.AxisX.Label.TextColor = Tema.Ikincil;
                d.AxisX.Tickmarks.Visible = false;
                d.AxisY.Tickmarks.Visible = false;
            }
        }

        // =============================== Küçük yardımcılar ===============================

        private static Label Deger()
        {
            var l = Tema.Etiket("-", Tema.Koyu(18f), Tema.Baslik);
            return l;
        }

        private static Label Degisim() => Tema.Etiket("", Tema.Kalin(9f), Tema.Yesil);

        private static YuvarlakButon Rozet(string metin, Color renk, Color zemin) => new YuvarlakButon
        {
            Text = metin,
            Font = Tema.Kalin(8.5f),
            Height = Tema.Px(26),
            Yaricap = Tema.Px(13),
            Dolgu = zemin,
            UzerindeDolgu = zemin,
            YaziRengi = renk,
            Cursor = Cursors.Default
        }.Sigdir(10);

        private static readonly string[] KisaAylar = { "Oca", "Şub", "Mar", "Nis", "May", "Haz", "Tem", "Ağu", "Eyl", "Eki", "Kas", "Ara" };
        private static readonly string[] KisaGunler = { "Paz", "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt" };

        /// <summary>Yaklaşan dersler listesindeki tek satır.</summary>
        private class DersSatiri : Panel
        {
            public DersSatiri(KursGrubu g, DateTime zaman)
            {
                Height = Tema.Px(74);
                BackColor = Color.White;

                var tarih = new TarihRozeti(zaman) { Size = new Size(Tema.Px(56), Tema.Px(60)) };

                var baslik = Tema.Etiket($"{g.Ad} · {g.Seviye.Aciklama()}", Tema.Kalin(10.5f), Tema.Baslik);
                var saatIkon = Tema.Etiket(Simge.Saat, Tema.Ikon(9f), Tema.Ikincil);
                var bitis = zaman.AddMinutes(g.SureDakika);
                var saat = Tema.Etiket($"{zaman:HH\\:mm} – {bitis:HH\\:mm}", Tema.Yazi(9f), Tema.Ikincil);
                var konumIkon = Tema.Etiket(Simge.Konum, Tema.Ikon(9f), Tema.Ikincil);
                var havuz = Tema.Etiket(g.Havuz?.Ad ?? "", Tema.Yazi(9f), Tema.Ikincil);

                var rozet = g.DoluMu ? Rozet("Dolu", Tema.Kirmizi, Tema.KirmiziAcik)
                          : zaman.Date == DateTime.Today ? Rozet("Bugün", Tema.Yesil, Tema.YesilAcik)
                          : Rozet("Planlandı", Tema.Ana, Tema.AnaAcik);
                var diger = Tema.Etiket(Simge.Diger, Tema.Ikon(11f), Tema.Ikincil);
                diger.Text = "\uE712";

                Controls.AddRange(new Control[] { tarih, baslik, saatIkon, saat, konumIkon, havuz, rozet, diger });
                Resize += (s, e) =>
                {
                    tarih.Location = new Point(0, (Height - tarih.Height) / 2);
                    int x = tarih.Right + Tema.Px(14);
                    baslik.Location = new Point(x, Tema.Px(12));
                    saatIkon.Location = new Point(x, baslik.Bottom + Tema.Px(6));
                    saat.Location = new Point(saatIkon.Right + Tema.Px(2), baslik.Bottom + Tema.Px(4));
                    konumIkon.Location = new Point(saat.Right + Tema.Px(16), saatIkon.Top);
                    havuz.Location = new Point(konumIkon.Right + Tema.Px(2), saat.Top);
                    diger.Location = new Point(Width - diger.Width, (Height - diger.Height) / 2);
                    rozet.Location = new Point(diger.Left - rozet.Width - Tema.Px(10), (Height - rozet.Height) / 2);
                };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                using var kalem = new Pen(Tema.Cizgi);
                e.Graphics.DrawLine(kalem, Tema.Px(68), Height - 1, Width, Height - 1);
            }
        }

        /// <summary>Yaklaşan ders satırındaki gün / ay / hafta günü kutusu.</summary>
        private class TarihRozeti : Control
        {
            private readonly DateTime _zaman;

            public TarihRozeti(DateTime zaman)
            {
                _zaman = zaman;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
                BackColor = Color.Transparent;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(0, 0, Width - 1, Height - 1);
                using (var yol = Tema.Yuvarlak(r, Tema.Px(10)))
                using (var firca = new SolidBrush(Color.FromArgb(241, 245, 249)))
                    g.FillPath(firca, yol);

                using var gunFont = Tema.Koyu(14f);
                using var kucukFont = Tema.Yazi(7.5f);
                int ust = (int)(Height * 0.08);
                TextRenderer.DrawText(g, _zaman.Day.ToString(), gunFont, new Rectangle(0, ust, Width, (int)(Height * 0.5)), Tema.Baslik,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, $"{KisaAylar[_zaman.Month - 1]} · {KisaGunler[(int)_zaman.DayOfWeek]}", kucukFont,
                    new Rectangle(0, ust + (int)(Height * 0.52), Width, (int)(Height * 0.35)), Tema.Ikincil,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);
            }
        }

        /// <summary>Kurs grubu kartı: degrade görsel alan, ad, öğrenci sayısı, durum.</summary>
        private class KursKarti : YuvarlakPanel
        {
            public KursKarti(KursGrubu g)
            {
                Kenar = Tema.Cizgi;
                Yaricap = Tema.Px(12);
                Padding = new Padding(1);

                var renk = Gosterim.SeviyeRengi(g.Seviye).Yazi;
                var gorsel = new YuvarlakPanel
                {
                    Dock = DockStyle.Top,
                    Height = Tema.Px(84),
                    Dolgu = Color.FromArgb(10, 60, 130),
                    Dolgu2 = Color.FromArgb(Math.Min(255, renk.R + 40), Math.Min(255, renk.G + 90), Math.Min(255, renk.B + 140)),
                    DegradeAcisi = 30f,
                    Dalgalar = true,
                    Yaricap = Tema.Px(11),
                    Padding = new Padding(0)
                };
                var seviye = Tema.Etiket(g.Seviye.Aciklama().ToUpper(new System.Globalization.CultureInfo("tr-TR")), Tema.Koyu(9f), Color.White);
                seviye.Location = new Point(Tema.Px(12), Tema.Px(10));
                gorsel.Controls.Add(seviye);

                var govde = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
                var ad = Tema.Etiket(g.Ad, Tema.Kalin(10.5f), Tema.Baslik);
                ad.Location = new Point(Tema.Px(12), Tema.Px(10));
                var kisiIkon = Tema.Etiket(Simge.Kisiler, Tema.Ikon(9f), Tema.Ikincil);
                kisiIkon.Location = new Point(Tema.Px(12), ad.Bottom + Tema.Px(8));
                var sayi = Tema.Etiket($"{g.AktifOgrenciSayisi}/{g.Kontenjan} öğrenci", Tema.Yazi(9f), Tema.Ikincil);
                sayi.Location = new Point(kisiIkon.Right + Tema.Px(2), ad.Bottom + Tema.Px(6));
                var rozet = g.DoluMu ? Rozet("Dolu", Tema.Kirmizi, Tema.KirmiziAcik) : Rozet("Devam Ediyor", Tema.Yesil, Tema.YesilAcik);
                rozet.Location = new Point(Tema.Px(10), sayi.Bottom + Tema.Px(8));
                govde.Controls.AddRange(new Control[] { ad, kisiIkon, sayi, rozet });

                Controls.Add(govde);
                Controls.Add(gorsel);
            }
        }

        /// <summary>Hızlı işlemler için ortası simgeli, altı yazılı kare düğme.</summary>
        private class KutuButon : Control
        {
            private readonly string _simge;
            private bool _uzerinde;

            public KutuButon(string simge, string metin, Action tiklama)
            {
                _simge = simge;
                Text = metin;
                Dock = DockStyle.Fill;
                Margin = new Padding(Tema.Px(5));
                Cursor = Cursors.Hand;
                Font = Tema.Kalin(9.5f);
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
                BackColor = Color.White;
                Click += (s, e) => tiklama();
            }

            protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(0, 0, Width - 1, Height - 1);
                using (var yol = Tema.Yuvarlak(r, Tema.Px(12)))
                {
                    using var firca = new SolidBrush(_uzerinde ? Tema.AnaAcik : Color.White);
                    g.FillPath(firca, yol);
                    using var kalem = new Pen(_uzerinde ? Tema.Ana : Tema.Cizgi);
                    g.DrawPath(kalem, yol);
                }
                using var ikon = Tema.Ikon(16f);
                TextRenderer.DrawText(g, _simge, ikon, new Rectangle(0, 0, Width, (int)(Height * 0.6)), Tema.Ana,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
                TextRenderer.DrawText(g, Text, Font, new Rectangle(Tema.Px(4), (int)(Height * 0.62), Width - Tema.Px(8), (int)(Height * 0.36)), Tema.Baslik,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak);
            }
        }
    }
}
