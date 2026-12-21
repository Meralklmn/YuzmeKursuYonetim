using System.Diagnostics;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Entities.Enums;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Raporlar
{
    /// <summary>
    /// DevExpress XtraReports ile PDF raporlarını kodla oluşturur:
    /// öğrenci gelişim karnesi ve genel tablo raporları.
    /// </summary>
    public static class RaporOlusturucu
    {
        private const float Genislik = 747f;   // A4 (827) - kenar boşlukları (2 x 40), 1/100 inç
        private static readonly Color Lacivert = Color.FromArgb(12, 31, 61);
        private static readonly Color Mavi = Color.FromArgb(37, 99, 235);
        private static readonly Color Gri = Color.FromArgb(100, 116, 139);
        private static readonly Color AcikGri = Color.FromArgb(241, 245, 249);
        private static readonly Color Cizgi = Color.FromArgb(226, 232, 240);

        // ============================== Gelişim karnesi ==============================

        public static XtraReport GelisimKarnesi(KarneVerisi v)
        {
            var rapor = YeniRapor($"Gelişim Karnesi - {v.Ogrenci.AdSoyad}");
            var ust = BaslikBandi(rapor, "Öğrenci Gelişim Karnesi", $"Düzenlenme tarihi: {DateTime.Today:dd.MM.yyyy}");

            var detay = new DetailBand { HeightF = 900 };
            rapor.Bands.Add(detay);
            float y = 0;

            // ---- Öğrenci bilgileri ----
            detay.Controls.Add(Etiket(v.Ogrenci.AdSoyad, 0, y, Genislik, 30, 16, true, Lacivert));
            y += 34;
            var bilgiler = new List<(string, string)>
            {
                ("Yaş", v.Ogrenci.Yas.ToString()),
                ("Seviye", v.Ogrenci.MevcutSeviye.Aciklama()),
                ("Kurs grubu", v.Gruplar.Count == 0 ? "-" : string.Join(", ", v.Gruplar)),
                ("Devam", v.DevamToplam == 0 ? "Henüz yoklama yok" : $"{v.DevamGeldi} / {v.DevamToplam} derse katıldı (%{v.DevamOrani * 100:0})")
            };
            if (!string.IsNullOrWhiteSpace(v.Ogrenci.VeliAdSoyad))
                bilgiler.Add(("Veli", v.Ogrenci.VeliAdSoyad!));
            foreach (var (ad, deger) in bilgiler)
            {
                detay.Controls.Add(Etiket(ad, 0, y, 110, 20, 9.5f, true, Gri));
                detay.Controls.Add(Etiket(deger, 110, y, Genislik - 110, 20, 9.5f, false, Color.Black));
                y += 22;
            }
            y += 12;

            // ---- Özet kutuları ----
            var son = v.Degerlendirmeler.LastOrDefault();
            var ilk = v.Degerlendirmeler.FirstOrDefault();
            var kutular = new (string Baslik, string Deger)[]
            {
                ("Değerlendirme", v.Degerlendirmeler.Count.ToString()),
                ("Son ortalama", son == null ? "-" : $"{son.OrtalamaPuan:0.0} / 10"),
                ("25 m süresi", son?.Sure25mSaniye == null ? "-" : $"{son.Sure25mSaniye:0.#} sn"),
                ("Gelişim (25 m)", ilk?.Sure25mSaniye != null && son?.Sure25mSaniye != null && v.Degerlendirmeler.Count > 1
                                    ? $"{son.Sure25mSaniye - ilk.Sure25mSaniye:+0.#;-0.#;0} sn" : "-")
            };
            float kutuG = (Genislik - 30) / 4;
            for (int i = 0; i < kutular.Length; i++)
            {
                float x = i * (kutuG + 10);
                var kutu = new XRPanel { LocationF = new PointF(x, y), SizeF = new SizeF(kutuG, 58), BackColor = AcikGri, Borders = BorderSide.None };
                kutu.Controls.Add(Etiket(kutular[i].Baslik, 8, 6, kutuG - 16, 18, 8.5f, false, Gri));
                kutu.Controls.Add(Etiket(kutular[i].Deger, 8, 24, kutuG - 16, 28, 14, true, Lacivert));
                detay.Controls.Add(kutu);
            }
            y += 72;

            // ---- Grafik ----
            if (v.Degerlendirmeler.Count > 0)
            {
                detay.Controls.Add(Etiket("Gelişim Grafiği", 0, y, Genislik, 22, 11, true, Lacivert));
                y += 24;
                detay.Controls.Add(Grafik(v, y));
                y += 230;
            }

            // ---- Değerlendirme tablosu ----
            detay.Controls.Add(Etiket("Değerlendirme Geçmişi", 0, y, Genislik, 22, 11, true, Lacivert));
            y += 26;
            if (v.Degerlendirmeler.Count == 0)
            {
                detay.Controls.Add(Etiket("Henüz gelişim değerlendirmesi yapılmamış.", 0, y, Genislik, 20, 9.5f, false, Gri));
                y += 26;
            }
            else
            {
                var satirlar = v.Degerlendirmeler.Select(d => new[]
                {
                    d.Tarih.ToString("dd.MM.yyyy"), d.Antrenor?.AdSoyad ?? "", d.NefesPuani.ToString(), d.KulacPuani.ToString(),
                    d.AyakVurusPuani.ToString(), d.DayaniklilikPuani.ToString(), d.OrtalamaPuan.ToString("0.0"),
                    d.Sure25mSaniye?.ToString("0.#") ?? "-", d.OnerilenSeviye.Aciklama()
                });
                var tablo = Tablo(new[] { "Tarih", "Antrenör", "Nefes", "Kulaç", "Ayak", "Dayan.", "Ort.", "25 m", "Önerilen" },
                                  new[] { 80f, 130f, 60f, 60f, 60f, 65f, 60f, 60f, 172f }, satirlar, y);
                detay.Controls.Add(tablo);
                y += tablo.SizeF.Height + 16;
            }

            // ---- Antrenör notları ----
            var notlar = v.Degerlendirmeler.Where(d => !string.IsNullOrWhiteSpace(d.AntrenorNotu)).ToList();
            if (notlar.Count > 0)
            {
                detay.Controls.Add(Etiket("Antrenör Notları", 0, y, Genislik, 22, 11, true, Lacivert));
                y += 24;
                foreach (var d in notlar)
                {
                    detay.Controls.Add(Etiket($"{d.Tarih:dd.MM.yyyy}  –  {d.AntrenorNotu}", 0, y, Genislik, 18, 9, false, Color.Black));
                    y += 19;
                }
                y += 12;
            }

            // ---- Yapay zekâ yorumu ----
            if (!string.IsNullOrWhiteSpace(v.YapayZekaYorumu))
            {
                detay.Controls.Add(Etiket("Yapay Zekâ Antrenör Yorumu", 0, y, Genislik, 22, 11, true, Color.FromArgb(124, 58, 237)));
                y += 24;
                var yorum = Etiket(Gosterim.MarkdownTemizle(v.YapayZekaYorumu!), 0, y, Genislik, 40, 9.5f, false, Color.Black);
                yorum.BackColor = Color.FromArgb(246, 241, 253);
                yorum.Padding = new PaddingInfo(10, 10, 8, 8);
                yorum.Multiline = true;
                yorum.CanGrow = true;
                yorum.WordWrap = true;
                detay.Controls.Add(yorum);
                y += 50;
                detay.Controls.Add(Etiket("Bu yorum Google Gemini yapay zekâsı ile üretilmiştir; antrenör değerlendirmesinin yerine geçmez.",
                                          0, y, Genislik, 16, 7.5f, false, Gri));
                y += 20;
            }

            detay.HeightF = y + 10;
            return rapor;
        }

        private static XRChart Grafik(KarneVerisi v, float y)
        {
            var grafik = new XRChart { LocationF = new PointF(0, y), SizeF = new SizeF(Genislik, 220), BorderColor = Cizgi };
            grafik.Legend.Visibility = DefaultBoolean.True;
            grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            grafik.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            grafik.Legend.Direction = LegendDirection.LeftToRight;

            var ortalama = new Series("Ortalama puan", ViewType.Line) { ArgumentScaleType = ScaleType.Qualitative };
            var sure = new Series("25 m süresi (sn)", ViewType.Line) { ArgumentScaleType = ScaleType.Qualitative };
            foreach (var d in v.Degerlendirmeler)
            {
                ortalama.Points.Add(new SeriesPoint(d.Tarih.ToString("dd.MM"), Math.Round(d.OrtalamaPuan, 1)));
                if (d.Sure25mSaniye.HasValue)
                    sure.Points.Add(new SeriesPoint(d.Tarih.ToString("dd.MM"), (double)d.Sure25mSaniye.Value));
            }
            ortalama.LabelsVisibility = DefaultBoolean.True;
            if (ortalama.View is LineSeriesView ov) { ov.Color = Mavi; ov.LineStyle.Thickness = 3; ov.MarkerVisibility = DefaultBoolean.True; }
            if (sure.View is LineSeriesView sv) { sv.Color = Color.FromArgb(220, 38, 38); sv.LineStyle.DashStyle = DevExpress.XtraCharts.DashStyle.Dash; sv.MarkerVisibility = DefaultBoolean.True; }
            grafik.Series.Add(ortalama);
            grafik.Series.Add(sure);

            if (grafik.Diagram is XYDiagram diyagram)
            {
                diyagram.AxisY.WholeRange.SetMinMaxValues(0, 10);
                diyagram.AxisY.VisualRange.SetMinMaxValues(0, 10);
                diyagram.AxisY.Title.Text = "Puan";
                diyagram.AxisY.Title.Visibility = DefaultBoolean.True;
                var ikinci = new SecondaryAxisY("sure");
                ikinci.Title.Text = "Saniye";
                ikinci.Title.Visibility = DefaultBoolean.True;
                ikinci.WholeRange.AlwaysShowZeroLevel = false;
                diyagram.SecondaryAxesY.Add(ikinci);
                if (sure.View is LineSeriesView sv2) sv2.AxisY = ikinci;
            }
            return grafik;
        }

        // ============================== Tablo raporu ==============================

        /// <summary>Başlık + tablo şeklinde genel bir PDF raporu (ödemeler, ders programı vb.).</summary>
        public static XtraReport TabloRaporu(string baslik, string altBaslik, string[] kolonlar, float[] oranlar,
                                             IEnumerable<string[]> satirlar, string? altNot = null)
        {
            var rapor = YeniRapor(baslik);
            BaslikBandi(rapor, baslik, altBaslik);
            var detay = new DetailBand();
            rapor.Bands.Add(detay);

            float toplam = oranlar.Sum();
            var genislikler = oranlar.Select(o => o / toplam * Genislik).ToArray();
            var liste = satirlar.ToList();
            var tablo = Tablo(kolonlar, genislikler, liste, 0);
            detay.Controls.Add(tablo);
            float y = tablo.SizeF.Height + 10;
            detay.Controls.Add(Etiket($"Toplam {liste.Count} kayıt" + (altNot == null ? "" : "  ·  " + altNot), 0, y, Genislik, 20, 9, true, Gri));
            detay.HeightF = y + 30;
            return rapor;
        }

        // ============================== Ortak parçalar ==============================

        private static XtraReport YeniRapor(string ad)
        {
            var rapor = new XtraReport
            {
                PaperKind = DXPaperKind.A4,
                Margins = new DXMargins(40, 40, 40, 40),
                Font = new DXFont("Segoe UI", 9f),
                DisplayName = ad
            };
            var alt = new PageFooterBand { HeightF = 30 };
            alt.Controls.Add(Etiket("AquaMind · Yüzme Kursu Yönetim ve Gelişim Takip Sistemi", 0, 8, 500, 18, 7.5f, false, Gri));
            alt.Controls.Add(new XRPageInfo
            {
                LocationF = new PointF(Genislik - 150, 8),
                SizeF = new SizeF(150, 18),
                PageInfo = PageInfo.NumberOfTotal,
                TextFormatString = "Sayfa {0} / {1}",
                TextAlignment = TextAlignment.MiddleRight,
                Font = new DXFont("Segoe UI", 7.5f),
                ForeColor = Gri
            });
            rapor.Bands.Add(alt);
            return rapor;
        }

        private static ReportHeaderBand BaslikBandi(XtraReport rapor, string baslik, string altBaslik)
        {
            var ust = new ReportHeaderBand { HeightF = 112 };
            var serit = new XRPanel { LocationF = new PointF(0, 0), SizeF = new SizeF(Genislik, 92), BackColor = Lacivert, Borders = BorderSide.None };
            serit.Controls.Add(Etiket("AquaMind", 16, 8, 300, 20, 10, true, Color.FromArgb(103, 214, 255)));
            serit.Controls.Add(Etiket(baslik, 16, 28, Genislik - 32, 34, 17, true, Color.White));
            serit.Controls.Add(Etiket(altBaslik, 16, 64, Genislik - 32, 20, 8.5f, false, Color.FromArgb(203, 216, 235)));
            ust.Controls.Add(serit);
            rapor.Bands.Add(ust);
            return ust;
        }

        private static XRLabel Etiket(string metin, float x, float y, float g, float h, float punto, bool kalin, Color renk) => new()
        {
            Text = metin,
            LocationF = new PointF(x, y),
            SizeF = new SizeF(g, h),
            Font = new DXFont("Segoe UI", punto, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
            ForeColor = renk,
            Padding = new PaddingInfo(2, 2, 0, 0),
            TextAlignment = TextAlignment.MiddleLeft,
            Borders = BorderSide.None,
            CanGrow = true,
            WordWrap = true
        };

        private static XRTable Tablo(string[] kolonlar, float[] genislikler, IEnumerable<string[]> satirlar, float y)
        {
            var tablo = new XRTable { LocationF = new PointF(0, y), Borders = BorderSide.Bottom, BorderColor = Cizgi };
            tablo.BeginInit();
            tablo.Rows.Add(Satir(kolonlar, genislikler, baslik: true));
            int i = 0;
            foreach (var s in satirlar)
                tablo.Rows.Add(Satir(s, genislikler, baslik: false, zebra: i++ % 2 == 1));
            tablo.SizeF = new SizeF(genislikler.Sum(), 24 * tablo.Rows.Count);
            tablo.EndInit();
            return tablo;
        }

        private static XRTableRow Satir(string[] hucreler, float[] genislikler, bool baslik, bool zebra = false)
        {
            var satir = new XRTableRow { HeightF = 24 };
            for (int i = 0; i < genislikler.Length; i++)
            {
                satir.Cells.Add(new XRTableCell
                {
                    Text = i < hucreler.Length ? hucreler[i] : "",
                    WidthF = genislikler[i],
                    Font = new DXFont("Segoe UI", baslik ? 8.5f : 9f, baslik ? DXFontStyle.Bold : DXFontStyle.Regular),
                    ForeColor = baslik ? Color.White : Color.Black,
                    BackColor = baslik ? Mavi : zebra ? AcikGri : Color.White,
                    Padding = new PaddingInfo(5, 5, 0, 0),
                    TextAlignment = TextAlignment.MiddleLeft,
                    BorderColor = Cizgi,
                    Borders = BorderSide.Bottom
                });
            }
            return satir;
        }

        // ============================== Kaydetme ==============================

        /// <summary>Raporu PDF olarak kaydettirir ve isterse açar.</summary>
        public static void PdfKaydet(IWin32Window sahip, XtraReport rapor, string dosyaAdi)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "PDF dosyası (*.pdf)|*.pdf",
                FileName = $"{dosyaAdi}_{DateTime.Now:yyyyMMdd}.pdf"
            };
            if (dialog.ShowDialog(sahip) != DialogResult.OK)
                return;
            if (!Mesaj.Dene(sahip, () => rapor.ExportToPdf(dialog.FileName)))
                return;
            if (Mesaj.Onay(sahip, "PDF oluşturuldu. Şimdi açılsın mı?"))
                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
        }

        /// <summary>Raporu DevExpress önizleme penceresinde gösterir (yazdır / PDF / Excel).</summary>
        public static void Onizle(XtraReport rapor)
        {
            using var arac = new ReportPrintTool(rapor);
            arac.ShowRibbonPreviewDialog();
        }
    }
}
