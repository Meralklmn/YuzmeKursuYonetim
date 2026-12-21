using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;
using YuzmeKursu.UI.Formlar.Temel;
using YuzmeKursu.UI.Kontroller;
using YuzmeKursu.UI.Yardimcilar;
using OgrenciVarligi = YuzmeKursu.Entities.Concrete.Ogrenci;

namespace YuzmeKursu.UI.Formlar.GelisimTakip
{
    /// <summary>
    /// Öğrencilerin gelişim takibi: solda öğrenci listesi, sağda beceri puanları ve
    /// 25 m süresinin zaman içindeki grafiği ile değerlendirme geçmişi.
    /// </summary>
    public class GelisimForm : XtraForm, IYenilenebilir
    {
        private static readonly Color[] SeriRenkleri =
        {
            Color.FromArgb(37, 99, 235), Color.FromArgb(22, 163, 74),
            Color.FromArgb(217, 119, 6), Color.FromArgb(124, 58, 237)
        };

        private readonly UygulamaServisleri _s;
        private readonly SayfaBasligi _baslik = new("Gelişim Takibi");
        private readonly GridControl _gridOgrenci = new() { Dock = DockStyle.Fill };
        private readonly GridView _viewOgrenci;
        private readonly ChartControl _grafik = new() { Dock = DockStyle.Fill };
        private readonly GridControl _gridDegerlendirme = new() { Dock = DockStyle.Fill };
        private readonly GridView _viewDegerlendirme;
        private readonly Label _lblOgrenci = Tema.Etiket("", Tema.Koyu(13f), Tema.Baslik);

        public GelisimForm(UygulamaServisleri servisler)
        {
            _s = servisler;
            Text = "Gelişim Takibi";
            BackColor = Tema.Zemin;

            var ai = _baslik.Dugme("AI ile Analiz Et", Simge.Ampul, YapayZekaAnalizi);
            ai.Dolgu = Tema.Mor;
            ai.UzerindeDolgu = Color.FromArgb(109, 40, 217);
            ai.YaziRengi = Color.White;
            ai.IkonRengi = Color.White;
            _baslik.Dugme("Yeni Değerlendirme", Simge.Ekle, YeniDegerlendirme, birincil: true);
            _baslik.Dugme("Karne (PDF)", Simge.Rapor, KarnePdf);
            _baslik.Dugme("Düzenle", Simge.Duzenle, Duzenle);
            _baslik.Dugme("Sil", Simge.Sil, Sil);
            _baslik.AltBaslik = "Antrenör değerlendirmeleri ve öğrencinin zaman içindeki gelişimi";

            // ---- Öğrenci listesi ----
            _viewOgrenci = new GridView(_gridOgrenci);
            _gridOgrenci.MainView = _viewOgrenci;
            Gosterim.ModernTablo(_viewOgrenci);
            _viewOgrenci.OptionsBehavior.Editable = false;
            _viewOgrenci.OptionsView.ShowGroupPanel = false;
            _viewOgrenci.OptionsView.ShowColumnHeaders = false;
            _viewOgrenci.OptionsFind.AlwaysVisible = true;
            _viewOgrenci.OptionsFind.ShowFindButton = false;
            _viewOgrenci.OptionsFind.ShowClearButton = false;
            _viewOgrenci.OptionsFind.FindNullPrompt = "Öğrenci ara...";
            _viewOgrenci.Columns.AddVisible(nameof(OgrenciVarligi.AdSoyad), "Öğrenci");
            _viewOgrenci.CustomDrawCell += (s, e) => Gosterim.AvatarCiz(e);
            _viewOgrenci.FocusedRowChanged += (s, e) => SeciliOgrenciyiGoster();

            var solKart = new YuvarlakPanel { Dock = DockStyle.Fill, Padding = new Padding(Tema.Px(12)), Margin = new Padding(Tema.Px(8)) };
            solKart.Controls.Add(_gridOgrenci);

            // ---- Grafik ----
            _grafik.BackColor = Color.White;
            _grafik.BorderOptions.Visibility = DefaultBoolean.False;
            _grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            _grafik.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            _grafik.Legend.Direction = LegendDirection.LeftToRight;
            _grafik.Legend.Border.Visibility = DefaultBoolean.False;
            _grafik.CrosshairEnabled = DefaultBoolean.True;

            var grafikKart = new YuvarlakPanel { Dock = DockStyle.Fill, Padding = new Padding(Tema.Px(16)), Margin = new Padding(Tema.Px(8)) };
            var grafikUst = new Panel { Dock = DockStyle.Top, Height = Tema.Px(36), BackColor = Color.White };
            _lblOgrenci.Location = new Point(0, 0);
            grafikUst.Controls.Add(_lblOgrenci);
            grafikKart.Controls.Add(_grafik);
            grafikKart.Controls.Add(grafikUst);

            // ---- Değerlendirme geçmişi ----
            _viewDegerlendirme = new GridView(_gridDegerlendirme);
            _gridDegerlendirme.MainView = _viewDegerlendirme;
            Gosterim.ModernTablo(_viewDegerlendirme);
            _viewDegerlendirme.OptionsBehavior.Editable = false;
            _viewDegerlendirme.OptionsView.ShowGroupPanel = false;
            _viewDegerlendirme.CustomColumnDisplayText += (s, e) => Gosterim.GridMetni(e);
            _viewDegerlendirme.CustomDrawCell += (s, e) => Gosterim.SeviyeEtiketiCiz(e);
            _viewDegerlendirme.DoubleClick += (s, e) => Duzenle();
            var tarih = _viewDegerlendirme.Columns.AddVisible(nameof(GelisimDegerlendirmesi.Tarih), "Tarih");
            tarih.DisplayFormat.FormatType = FormatType.DateTime;
            tarih.DisplayFormat.FormatString = "dd.MM.yyyy";
            tarih.MinWidth = Tema.Px(100);
            _viewDegerlendirme.Columns.AddVisible("Antrenor.AdSoyad", "Antrenör").MinWidth = Tema.Px(110);
            _viewDegerlendirme.Columns.AddVisible(nameof(GelisimDegerlendirmesi.NefesPuani), "Nefes");
            _viewDegerlendirme.Columns.AddVisible(nameof(GelisimDegerlendirmesi.KulacPuani), "Kulaç");
            _viewDegerlendirme.Columns.AddVisible(nameof(GelisimDegerlendirmesi.AyakVurusPuani), "Ayak");
            _viewDegerlendirme.Columns.AddVisible(nameof(GelisimDegerlendirmesi.DayaniklilikPuani), "Dayanıklılık");
            var ort = _viewDegerlendirme.Columns.AddVisible(nameof(GelisimDegerlendirmesi.OrtalamaPuan), "Ortalama");
            ort.DisplayFormat.FormatType = FormatType.Numeric;
            ort.DisplayFormat.FormatString = "0.0";
            var sure = _viewDegerlendirme.Columns.AddVisible(nameof(GelisimDegerlendirmesi.Sure25mSaniye), "25 m (sn)");
            sure.DisplayFormat.FormatType = FormatType.Numeric;
            sure.DisplayFormat.FormatString = "0.#";
            _viewDegerlendirme.Columns.AddVisible(nameof(GelisimDegerlendirmesi.OnerilenSeviye), "Önerilen Seviye");
            _viewDegerlendirme.Columns.AddVisible(nameof(GelisimDegerlendirmesi.AntrenorNotu), "Not");
            _viewDegerlendirme.Columns.AddVisible(nameof(GelisimDegerlendirmesi.YapayZekaYorumu), "AI Yorumu");

            var gecmisKart = new YuvarlakPanel { Dock = DockStyle.Fill, Padding = new Padding(Tema.Px(12)), Margin = new Padding(Tema.Px(8)) };
            gecmisKart.Controls.Add(_gridDegerlendirme);

            // ---- Yerleşim ----
            var sag = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Margin = new Padding(0), BackColor = Tema.Zemin };
            sag.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            sag.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            sag.Controls.Add(grafikKart, 0, 0);
            sag.Controls.Add(gecmisKart, 0, 1);

            var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Tema.Zemin };
            govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Tema.Px(300)));
            govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            govde.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            govde.Controls.Add(solKart, 0, 0);
            govde.Controls.Add(sag, 1, 0);

            Controls.Add(govde);
            Controls.Add(_baslik);
            Load += (s, e) => Yenile();
        }

        private OgrenciVarligi? SeciliOgrenci => _viewOgrenci.GetFocusedRow() as OgrenciVarligi;
        private GelisimDegerlendirmesi? SeciliDegerlendirme => _viewDegerlendirme.GetFocusedRow() as GelisimDegerlendirmesi;

        public void Yenile()
        {
            Mesaj.Dene(this, () =>
            {
                var seciliId = SeciliOgrenci?.Id;
                var ogrenciler = _s.Gelisim.DegerlendirilenOgrenciler();
                _gridOgrenci.DataSource = ogrenciler;
                if (seciliId != null)
                {
                    int satir = _viewOgrenci.LocateByValue(nameof(OgrenciVarligi.Id), seciliId.Value);
                    if (satir >= 0) _viewOgrenci.FocusedRowHandle = satir;
                }
                SeciliOgrenciyiGoster();
            });
        }

        private void SeciliOgrenciyiGoster()
        {
            var ogrenci = SeciliOgrenci;
            if (ogrenci == null)
            {
                _lblOgrenci.Text = "Öğrenci seçin";
                _gridDegerlendirme.DataSource = null;
                _grafik.Series.Clear();
                return;
            }

            Mesaj.Dene(this, () =>
            {
                var liste = _s.Gelisim.Degerlendirmeler(ogrenci.Id);
                _lblOgrenci.Text = $"{ogrenci.AdSoyad}  ·  {ogrenci.Yas} yaş  ·  {ogrenci.MevcutSeviye.Aciklama()} seviye  ·  {liste.Count} değerlendirme";
                _gridDegerlendirme.DataSource = liste.OrderByDescending(d => d.Tarih).ToList();
                _viewDegerlendirme.BestFitColumns();
                GrafigiCiz(liste);
            });
        }

        private void GrafigiCiz(List<GelisimDegerlendirmesi> liste)
        {
            _grafik.Series.Clear();
            if (liste.Count == 0)
                return;

            var beceriler = new (string Ad, Func<GelisimDegerlendirmesi, int> Puan)[]
            {
                ("Nefes", d => d.NefesPuani),
                ("Kulaç", d => d.KulacPuani),
                ("Ayak vuruşu", d => d.AyakVurusPuani),
                ("Dayanıklılık", d => d.DayaniklilikPuani)
            };
            for (int i = 0; i < beceriler.Length; i++)
            {
                var seri = new Series(beceriler[i].Ad, ViewType.Line) { ArgumentScaleType = ScaleType.Qualitative };
                foreach (var d in liste)
                    seri.Points.Add(new SeriesPoint(d.Tarih.ToString("dd MMM"), beceriler[i].Puan(d)));
                if (seri.View is LineSeriesView v)
                {
                    v.Color = SeriRenkleri[i];
                    v.LineStyle.Thickness = 2;
                    v.MarkerVisibility = DefaultBoolean.True;
                }
                _grafik.Series.Add(seri);
            }

            // 25 m süresi ikinci eksende, kesikli çizgi
            var sureSerisi = new Series("25 m süresi (sn)", ViewType.Line) { ArgumentScaleType = ScaleType.Qualitative };
            foreach (var d in liste.Where(d => d.Sure25mSaniye.HasValue))
                sureSerisi.Points.Add(new SeriesPoint(d.Tarih.ToString("dd MMM"), (double)d.Sure25mSaniye!.Value));
            _grafik.Series.Add(sureSerisi);

            if (_grafik.Diagram is XYDiagram diyagram)
            {
                diyagram.DefaultPane.BorderVisible = false;
                diyagram.AxisY.WholeRange.SetMinMaxValues(0, 10);
                diyagram.AxisY.VisualRange.SetMinMaxValues(0, 10);
                diyagram.AxisY.Title.Text = "Puan";
                diyagram.AxisY.Title.Visibility = DefaultBoolean.True;
                diyagram.AxisY.GridLines.Color = Tema.Cizgi;

                diyagram.SecondaryAxesY.Clear();
                var sureEkseni = new SecondaryAxisY("sure");
                sureEkseni.Title.Text = "Saniye";
                sureEkseni.Title.Visibility = DefaultBoolean.True;
                sureEkseni.WholeRange.AlwaysShowZeroLevel = false;
                diyagram.SecondaryAxesY.Add(sureEkseni);
                if (sureSerisi.View is LineSeriesView sv)
                {
                    sv.AxisY = sureEkseni;
                    sv.Color = Tema.Kirmizi;
                    sv.LineStyle.DashStyle = DashStyle.Dash;
                    sv.LineStyle.Thickness = 2;
                    sv.MarkerVisibility = DefaultBoolean.True;
                }
            }
        }

        private bool _analizSuruyor;

        /// <summary>Seçili öğrencinin değerlendirme geçmişini Gemini'ye yorumlatır.</summary>
        private async void YapayZekaAnalizi()
        {
            var ogrenci = SeciliOgrenci;
            if (ogrenci == null)
            {
                Mesaj.Uyari(this, "Lütfen soldaki listeden bir öğrenci seçin.");
                return;
            }
            if (!_s.YapayZeka.Hazir)
            {
                Mesaj.Uyari(this, "Yapay zekâ için Gemini API anahtarı tanımlı değil.\n\n" +
                                  "Uygulama klasöründeki appsettings.json dosyasına anahtarınızı yazıp uygulamayı yeniden başlatın.");
                return;
            }
            if (_analizSuruyor)
                return;

            _analizSuruyor = true;
            Cursor = Cursors.WaitCursor;
            _baslik.AltBaslik = $"{ogrenci.AdSoyad} için yapay zekâ analizi hazırlanıyor...";
            try
            {
                var gecmis = _s.Gelisim.Degerlendirmeler(ogrenci.Id);
                var analiz = await _s.YapayZeka.GelisimAnaliziAsync(ogrenci, gecmis);
                _s.Gelisim.YapayZekaYorumuKaydet(ogrenci.Id, analiz.Yorum);

                using var form = new YapayZekaAnalizForm(ogrenci, analiz, seviye => _s.Gelisim.SeviyeGuncelle(ogrenci.Id, seviye));
                form.ShowDialog(this);
                Yenile();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(this, ex.Message);
            }
            finally
            {
                _analizSuruyor = false;
                Cursor = Cursors.Default;
                _baslik.AltBaslik = "Antrenör değerlendirmeleri ve öğrencinin zaman içindeki gelişimi";
            }
        }

        private void KarnePdf()
        {
            var ogrenci = SeciliOgrenci;
            if (ogrenci == null)
            {
                Mesaj.Uyari(this, "Lütfen soldaki listeden bir öğrenci seçin.");
                return;
            }
            Mesaj.Dene(this, () =>
            {
                var rapor = Raporlar.RaporOlusturucu.GelisimKarnesi(_s.Rapor.GelisimKarnesi(ogrenci.Id));
                Raporlar.RaporOlusturucu.PdfKaydet(this, rapor, $"Gelisim_Karnesi_{ogrenci.Ad}_{ogrenci.Soyad}");
            });
        }

        private void YeniDegerlendirme()
        {
            using var form = new DegerlendirmeForm(_s.Gelisim, _s.Antrenor, null, SeciliOgrenci?.Id);
            if (form.ShowDialog(this) == DialogResult.OK)
                Yenile();
        }

        private void Duzenle()
        {
            var d = SeciliDegerlendirme;
            if (d == null)
            {
                Mesaj.Uyari(this, "Lütfen alttaki listeden bir değerlendirme seçin.");
                return;
            }
            using var form = new DegerlendirmeForm(_s.Gelisim, _s.Antrenor, d.Id);
            if (form.ShowDialog(this) == DialogResult.OK)
                Yenile();
        }

        private void Sil()
        {
            var d = SeciliDegerlendirme;
            if (d == null)
            {
                Mesaj.Uyari(this, "Lütfen alttaki listeden bir değerlendirme seçin.");
                return;
            }
            if (!Mesaj.Onay(this, $"{d.Tarih:dd.MM.yyyy} tarihli değerlendirme silinsin mi?"))
                return;
            if (Mesaj.Dene(this, () => _s.Gelisim.Sil(d.Id)))
                Yenile();
        }
    }
}
