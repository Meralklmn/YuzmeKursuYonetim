using YuzmeKursu.UI.Kontroller;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Formlar.Pano
{
    /// <summary>
    /// Ana sayfanın sağındaki sohbet tarzı yapay zekâ asistanı paneli:
    /// karşılama mesajı, hazır soru önerileri ve serbest soru kutusu.
    /// </summary>
    public class AsistanPaneli : YuvarlakPanel
    {
        private readonly AsistanBot _bot;
        private readonly FlowLayoutPanel _sohbet;
        private readonly TextBox _txtSoru;

        public AsistanPaneli(AsistanBot bot)
        {
            _bot = bot;
            Dolgu = Color.FromArgb(232, 241, 255);
            Dolgu2 = Color.FromArgb(205, 224, 255);
            DegradeAcisi = 90f;
            Padding = new Padding(Tema.Px(18));

            // ---- Başlık ----
            var ust = new Panel { Dock = DockStyle.Top, Height = Tema.Px(104), BackColor = Color.Transparent };
            var simge = Tema.Etiket(Simge.Ampul, Tema.Ikon(14f), Tema.Ana);
            simge.Location = new Point(0, Tema.Px(4));
            var baslik = Tema.Etiket("AquaMind AI", Tema.Koyu(13f), Tema.Baslik);
            baslik.Location = new Point(Tema.Px(28), 0);
            var durum = bot.YapayZekaHazir
                ? Tema.Etiket("●  Gemini bağlı", Tema.Yazi(9f), Tema.Yesil)
                : Tema.Etiket("●  Çevrimdışı (API anahtarı yok)", Tema.Yazi(9f), Tema.Turuncu);
            durum.Location = new Point(Tema.Px(30), Tema.Px(28));
            var robot = new IkonDaire
            {
                Icerik = Simge.Robot,
                Punto = 30f,
                Dolgu = Color.White,
                IcerikRengi = Tema.Ana,
                Size = new Size(Tema.Px(84), Tema.Px(84))
            };
            ust.Controls.AddRange(new Control[] { simge, baslik, durum, robot });
            ust.Resize += (s, e) => robot.Location = new Point(ust.Width - robot.Width, Tema.Px(4));

            // ---- Soru kutusu ----
            var giris = new YuvarlakPanel
            {
                Dock = DockStyle.Bottom,
                Height = Tema.Px(50),
                Yaricap = Tema.Px(25),
                Padding = new Padding(Tema.Px(16), 0, Tema.Px(6), 0)
            };
            _txtSoru = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = Tema.Yazi(10f),
                BackColor = Color.White,
                PlaceholderText = "Mesajınızı yazın..."
            };
            var gonder = new YuvarlakButon
            {
                Ikon = Simge.Gonder,
                IkonPunto = 12f,
                Size = new Size(Tema.Px(38), Tema.Px(38)),
                Dolgu = Tema.Ana,
                UzerindeDolgu = Color.FromArgb(29, 78, 216),
                YaziRengi = Color.White,
                Yaricap = Tema.Px(19)
            };
            gonder.Click += (s, e) => Sor(_txtSoru.Text);
            _txtSoru.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                Sor(_txtSoru.Text);
            };
            giris.Controls.Add(_txtSoru);
            giris.Controls.Add(gonder);
            giris.Resize += (s, e) =>
            {
                gonder.Location = new Point(giris.Width - gonder.Width - Tema.Px(6), (giris.Height - gonder.Height) / 2);
                _txtSoru.Location = new Point(Tema.Px(18), (giris.Height - _txtSoru.Height) / 2);
                _txtSoru.Width = gonder.Left - Tema.Px(26);
            };
            var bosluk = new Panel { Dock = DockStyle.Bottom, Height = Tema.Px(12), BackColor = Color.Transparent };

            // ---- Sohbet alanı ----
            _sohbet = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            _sohbet.Resize += (s, e) => HizalamayiGuncelle();

            Controls.Add(_sohbet);
            Controls.Add(bosluk);
            Controls.Add(giris);
            Controls.Add(ust);

            BotMesaji("Merhaba! Size nasıl yardımcı olabilirim? Aşağıdaki sorulardan birini seçebilir ya da kendi sorunuzu yazabilirsiniz.");
            Oneri(Simge.Takvim, "Bu hafta hangi dersler var?");
            Oneri(Simge.Uyari, "Devamsızlık yapanlar kimler?");
            Oneri(Simge.Kisiler, "Grupların doluluğu nasıl?");
            Oneri(Simge.Grafik, "Zeynep'in gelişimi nasıl?");
        }

        public void Odaklan() => _txtSoru.Focus();

        private bool _bekleniyor;

        private async void Sor(string soru)
        {
            if (string.IsNullOrWhiteSpace(soru) || _bekleniyor)
                return;
            _bekleniyor = true;
            _txtSoru.Clear();
            KullaniciMesaji(soru.Trim());
            var dusunuyor = Balon("Düşünüyorum...", Color.White, Tema.Ikincil, sagda: false);
            string cevap;
            try
            {
                cevap = await _bot.CevaplaAsync(soru);
            }
            catch (Exception ex)
            {
                cevap = "Cevap hazırlanırken bir hata oluştu: " + ex.Message;
            }
            finally
            {
                _bekleniyor = false;
            }
            _sohbet.Controls.Remove(dusunuyor);
            dusunuyor.Dispose();
            BotMesaji(Gosterim.MarkdownTemizle(cevap));
        }

        private void Oneri(string simge, string metin)
        {
            var b = new YuvarlakButon
            {
                Text = metin,
                Ikon = simge,
                Ortala = false,
                Font = Tema.Yazi(9.5f),
                IkonPunto = 10f,
                Height = Tema.Px(38),
                Yaricap = Tema.Px(19),
                Dolgu = Color.FromArgb(235, 244, 255),
                UzerindeDolgu = Color.White,
                YaziRengi = Tema.Baslik,
                IkonRengi = Tema.Ana,
                Margin = new Padding(0, 0, 0, Tema.Px(8)),
                Tag = "oneri"
            }.Sigdir(12);
            b.Click += (s, e) => Sor(metin);
            _sohbet.Controls.Add(b);
        }

        private void BotMesaji(string metin) => Balon(metin, Color.White, Tema.Baslik, sagda: false);

        private void KullaniciMesaji(string metin) => Balon(metin, Tema.Ana, Color.White, sagda: true);

        private Control Balon(string metin, Color zemin, Color yazi, bool sagda)
        {
            int maks = Math.Max(Tema.Px(160), _sohbet.Width - SystemInformation.VerticalScrollBarWidth - Tema.Px(46));
            var etiket = Tema.Etiket(metin, Tema.Yazi(10f), yazi);
            etiket.MaximumSize = new Size(maks - Tema.Px(28), 0);
            etiket.Location = new Point(Tema.Px(14), Tema.Px(10));

            var balon = new YuvarlakPanel
            {
                Dolgu = zemin,
                Yaricap = Tema.Px(14),
                Padding = new Padding(0),
                Tag = sagda ? "sag" : "sol",
                Margin = new Padding(0, 0, 0, Tema.Px(10))
            };
            balon.Controls.Add(etiket);
            BalonuBoyutlandir(balon, etiket, maks);

            _sohbet.Controls.Add(balon);
            HizalamayiGuncelle();
            _sohbet.ScrollControlIntoView(balon);
            return balon;
        }

        private static void BalonuBoyutlandir(Control balon, Label etiket, int maks)
        {
            etiket.MaximumSize = new Size(maks - Tema.Px(28), 0);
            var tercih = etiket.GetPreferredSize(new Size(maks - Tema.Px(28), 0));
            etiket.Size = tercih;
            balon.Size = new Size(tercih.Width + Tema.Px(28), tercih.Height + Tema.Px(20));
        }

        /// <summary>Balonları panel genişliğine göre boyutlandırır, kullanıcı mesajlarını sağa yaslar.</summary>
        private void HizalamayiGuncelle()
        {
            int genislik = _sohbet.Width - SystemInformation.VerticalScrollBarWidth - Tema.Px(6);
            if (genislik < Tema.Px(120))
                return;
            int maks = Math.Max(Tema.Px(160), genislik - Tema.Px(40));
            foreach (Control c in _sohbet.Controls)
            {
                if (c.Tag is "sag" or "sol" && c.Controls.Count > 0 && c.Controls[0] is Label etiket)
                    BalonuBoyutlandir(c, etiket, maks);
                if (Equals(c.Tag, "sag"))
                    c.Margin = new Padding(Math.Max(0, genislik - c.Width), 0, 0, Tema.Px(10));
            }
        }
    }
}
