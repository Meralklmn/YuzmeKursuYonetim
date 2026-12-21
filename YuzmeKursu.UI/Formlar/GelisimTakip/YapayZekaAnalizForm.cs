using DevExpress.XtraEditors;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Entities.Enums;
using YuzmeKursu.UI.Kontroller;
using YuzmeKursu.UI.Yardimcilar;
using OgrenciVarligi = YuzmeKursu.Entities.Concrete.Ogrenci;

namespace YuzmeKursu.UI.Formlar.GelisimTakip
{
    /// <summary>
    /// Yapay zekânın gelişim analizini gösteren pencere: yorum, seviye önerisi ve
    /// haftalık antrenman önerileri. Seviye önerisi tek tıkla uygulanabilir.
    /// </summary>
    public class YapayZekaAnalizForm : XtraForm
    {
        public YapayZekaAnalizForm(OgrenciVarligi ogrenci, GelisimAnalizi analiz, Action<SeviyeTuru> seviyeUygula)
        {
            Text = $"Yapay Zekâ Gelişim Analizi – {ogrenci.AdSoyad}";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(Tema.Px(620), Tema.Px(560));
            BackColor = Tema.Zemin;

            var kart = new YuvarlakPanel
            {
                Dock = DockStyle.Fill,
                Dolgu = Color.FromArgb(246, 241, 253),
                Dolgu2 = Color.White,
                DegradeAcisi = 90f,
                Padding = new Padding(Tema.Px(22))
            };

            var baslik = Tema.Etiket("  Yapay Zekâ Antrenör Yorumu", Tema.Koyu(14f), Tema.Mor);
            baslik.Dock = DockStyle.Top;
            baslik.AutoSize = false;
            baslik.Height = Tema.Px(36);

            var metin = new System.Text.StringBuilder();
            metin.AppendLine(Gosterim.MarkdownTemizle(analiz.Yorum));
            if (analiz.OnerilenSeviye.HasValue)
            {
                metin.AppendLine();
                metin.AppendLine($"Önerilen seviye: {analiz.OnerilenSeviye.Value.Aciklama()}" +
                                 (analiz.SeviyeGerekcesi.Length > 0 ? $" – {analiz.SeviyeGerekcesi}" : ""));
            }
            if (analiz.HaftalikOneriler.Count > 0)
            {
                metin.AppendLine();
                metin.AppendLine("Önümüzdeki hafta için öneriler:");
                foreach (var o in analiz.HaftalikOneriler)
                    metin.AppendLine("• " + o);
            }

            var icerik = new MemoEdit
            {
                Dock = DockStyle.Fill,
                Text = metin.ToString().TrimEnd()
            };
            icerik.Properties.ReadOnly = true;
            icerik.Properties.ScrollBars = ScrollBars.Vertical;
            icerik.Properties.Appearance.Font = Tema.Yazi(11f);
            icerik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            var alt = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = Tema.Px(60),
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, Tema.Px(14), 0, 0),
                BackColor = Color.Transparent
            };
            var kapat = new YuvarlakButon { Text = "Kapat", Height = Tema.Px(40), Yaricap = Tema.Px(20), Kenar = Tema.Cizgi }.Sigdir(18);
            kapat.Click += (s, e) => Close();
            alt.Controls.Add(kapat);

            if (analiz.OnerilenSeviye is SeviyeTuru oneri && oneri != ogrenci.MevcutSeviye)
            {
                var uygula = new YuvarlakButon
                {
                    Text = $"Seviyeyi \"{oneri.Aciklama()}\" Yap",
                    Ikon = Simge.Onay,
                    Height = Tema.Px(40),
                    Yaricap = Tema.Px(20),
                    Dolgu = Tema.Mor,
                    UzerindeDolgu = Color.FromArgb(109, 40, 217),
                    YaziRengi = Color.White,
                    Margin = new Padding(0, 0, Tema.Px(10), 0)
                }.Sigdir(16);
                uygula.Click += (s, e) =>
                {
                    if (Mesaj.Dene(this, () => seviyeUygula(oneri)))
                    {
                        Mesaj.Bilgi(this, $"{ogrenci.AdSoyad} artık {oneri.Aciklama()} seviyesinde.");
                        Close();
                    }
                };
                alt.Controls.Add(uygula);
            }

            var bilgi = Tema.Etiket("Bu yorum Google Gemini yapay zekâsı tarafından üretildi; antrenörün kararını destekler, yerine geçmez.",
                                    Tema.Yazi(8.5f), Tema.Ikincil);
            bilgi.Dock = DockStyle.Bottom;
            bilgi.AutoSize = false;
            bilgi.Height = Tema.Px(22);

            kart.Controls.Add(icerik);
            kart.Controls.Add(bilgi);
            kart.Controls.Add(alt);
            kart.Controls.Add(baslik);
            Controls.Add(kart);
            Shown += (s, e) =>
            {
                icerik.SelectionStart = 0;
                icerik.SelectionLength = 0;
                kapat.Focus();
            };
        }
    }
}
