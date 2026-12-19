using System.Drawing.Drawing2D;
using DevExpress.Utils;
using DevExpress.Utils.Animation;
using DevExpress.XtraEditors;
using YuzmeKursu.UI.Formlar.Antrenor;
using YuzmeKursu.UI.Formlar.GelisimTakip;
using YuzmeKursu.UI.Formlar.Grup;
using YuzmeKursu.UI.Formlar.OdemeIslemleri;
using YuzmeKursu.UI.Formlar.YoklamaIslemleri;
using YuzmeKursu.UI.Formlar.Ogrenci;
using YuzmeKursu.UI.Formlar.Pano;
using YuzmeKursu.UI.Kontroller;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Formlar
{
    /// <summary>Sayfaların ana pencereden gezinme / işlem istemesi için arayüz.</summary>
    public interface IGezinti
    {
        void Git(string sayfa);
        void YeniOgrenci();
        void Yakinda(string modul, string tarih);
        void AsistanaOdaklan();
    }

    /// <summary>Sayfa tekrar gösterildiğinde verisini tazeleyebilen formlar.</summary>
    public interface IYenilenebilir
    {
        void Yenile();
    }

    /// <summary>Üst çubuktaki aramayı kabul eden sayfalar.</summary>
    public interface IAranabilir
    {
        void Ara(string metin);
    }

    /// <summary>
    /// Ana pencere: solda lacivert menü, üstte arama / bildirim / kullanıcı çubuğu,
    /// ortada seçilen sayfa.
    /// </summary>
    public class AnaForm : XtraForm, IGezinti
    {
        public const string AnaSayfa = "Ana Sayfa";
        public const string Ogrenciler = "Öğrenciler";
        public const string Antrenorler = "Antrenörler";
        public const string KursGruplari = "Kurs Grupları";
        public const string Yoklama = "Yoklama";
        public const string Odemeler = "Ödemeler";
        public const string GelisimAi = "Gelişim ve AI";
        public const string Raporlar = "Raporlar";
        public const string Bildirimler = "Bildirimler";

        private readonly UygulamaServisleri _servisler;
        private readonly Panel _icerik;
        private readonly FlowLayoutPanel _menuListesi;
        private readonly Dictionary<string, (YuvarlakButon Buton, Func<Form> Olustur)> _sayfalar = new();
        private readonly Dictionary<string, Form> _acikSayfalar = new();
        private readonly TransitionManager _gecis = new();
        private readonly TextBox _txtArama;
        private readonly Label _lblZilRozet;
        private Form? _aktifSayfa;

        public AnaForm(UygulamaServisleri servisler)
        {
            _servisler = servisler;

            Text = "AquaMind · Yüzme Kursu Yönetim ve Gelişim Takip Sistemi";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(Tema.Px(1280), Tema.Px(760));
            BackColor = Tema.Zemin;
            Font = Tema.Yazi(10f);

            // ================= Sol menü =================
            var menu = new MenuPaneli { Dock = DockStyle.Left, Width = Tema.Px(250) };

            var logo = new LogoKontrol { Dock = DockStyle.Top, Height = Tema.Px(130) };

            _menuListesi = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(Tema.Px(14), Tema.Px(4), Tema.Px(14), 0)
            };

            MenuOgesi(AnaSayfa, Simge.Ev, () => new PanoForm(_servisler, this));
            MenuOgesi(Ogrenciler, Simge.Kisiler, () => new OgrenciListeForm(_servisler.Ogrenci));
            MenuOgesi(Antrenorler, Simge.Egitmen, () => new AntrenorListeForm(_servisler.Antrenor));
            MenuOgesi(KursGruplari, Simge.Takvim, () => new GrupListeForm(_servisler.KursGrubu, _servisler.Antrenor));
            MenuOgesi(Yoklama, Simge.Liste, () => new YoklamaForm(_servisler.Yoklama, _servisler.KursGrubu));
            MenuOgesi(Odemeler, Simge.Para, () => new OdemeListeForm(_servisler.Odeme));
            MenuOgesi(GelisimAi, Simge.Grafik, () => new GelisimForm(_servisler));
            MenuOgesi(Raporlar, Simge.Rapor, () => new HazirlaniyorForm(Raporlar, "20 Aralık"));
            MenuOgesi(Bildirimler, Simge.Zil, () => new BildirimForm(_servisler.Pano));

            var asistanKarti = AsistanKarti();

            menu.Controls.Add(_menuListesi);
            menu.Controls.Add(asistanKarti);
            menu.Controls.Add(logo);

            // ================= Üst çubuk =================
            var ust = new Panel { Dock = DockStyle.Top, Height = Tema.Px(78), BackColor = Tema.Zemin, Padding = new Padding(Tema.Px(22), Tema.Px(16), Tema.Px(22), Tema.Px(10)) };

            var arama = new YuvarlakPanel { Dock = DockStyle.Left, Width = Tema.Px(440), Yaricap = Tema.Px(22), Padding = new Padding(Tema.Px(16), 0, Tema.Px(16), 0) };
            var aramaSimge = Tema.Etiket(Simge.Ara, Tema.Ikon(12f), Tema.Ikincil);
            aramaSimge.Dock = DockStyle.Left;
            aramaSimge.AutoSize = false;
            aramaSimge.Width = Tema.Px(30);
            aramaSimge.TextAlign = ContentAlignment.MiddleLeft;
            _txtArama = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = Tema.Yazi(10.5f),
                BackColor = Color.White,
                PlaceholderText = "Öğrenci, veli veya telefon ara... (Enter)",
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top
            };
            _txtArama.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                Git(Ogrenciler);
                (_aktifSayfa as IAranabilir)?.Ara(_txtArama.Text);
            };
            arama.Controls.Add(_txtArama);
            arama.Controls.Add(aramaSimge);
            arama.Resize += (s, e) =>
            {
                _txtArama.Width = arama.ClientSize.Width - aramaSimge.Width - Tema.Px(34);
                _txtArama.Location = new Point(Tema.Px(16) + aramaSimge.Width, (arama.Height - _txtArama.Height) / 2);
            };

            var kullanici = KullaniciKutusu();
            kullanici.Dock = DockStyle.Right;

            var zil = new YuvarlakButon
            {
                Dock = DockStyle.Right,
                Width = Tema.Px(48),
                Ikon = Simge.Zil,
                IkonPunto = 14f,
                Dolgu = Color.Transparent,
                UzerindeDolgu = Color.White,
                YaziRengi = Tema.Baslik,
                Yaricap = Tema.Px(22)
            };
            zil.Click += (s, e) => Git(Bildirimler);
            _lblZilRozet = new Label
            {
                AutoSize = false,
                Size = new Size(Tema.Px(10), Tema.Px(10)),
                BackColor = Tema.Kirmizi,
                Location = new Point(Tema.Px(28), Tema.Px(10)),
                Visible = false
            };
            zil.Controls.Add(_lblZilRozet);

            ust.Controls.Add(arama);
            ust.Controls.Add(new Panel { Dock = DockStyle.Right, Width = Tema.Px(12), BackColor = Color.Transparent });
            ust.Controls.Add(zil);
            ust.Controls.Add(new Panel { Dock = DockStyle.Right, Width = Tema.Px(12), BackColor = Color.Transparent });
            ust.Controls.Add(kullanici);

            // ================= İçerik =================
            _icerik = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Zemin, Padding = new Padding(Tema.Px(14), 0, Tema.Px(14), Tema.Px(14)) };
            _gecis.Transitions.Add(new Transition { Control = _icerik, TransitionType = new FadeTransition() });

            Controls.Add(_icerik);
            Controls.Add(ust);
            Controls.Add(menu);

            Shown += (s, e) =>
            {
                Git(AnaSayfa);
                BildirimSayisiniGuncelle();
            };
        }

        // ================= Menü =================

        private void MenuOgesi(string ad, string ikon, Func<Form> olustur)
        {
            var buton = new YuvarlakButon
            {
                Text = ad,
                Ikon = ikon,
                Ortala = false,
                Width = Tema.Px(222),
                Height = Tema.Px(46),
                Margin = new Padding(0, 0, 0, Tema.Px(4)),
                Font = Tema.Yazi(10.5f),
                IkonPunto = 13f,
                Dolgu = Color.Transparent,
                UzerindeDolgu = Color.FromArgb(22, 46, 84),
                SeciliDolgu = Tema.MenuSecili,
                YaziRengi = Tema.MenuYazi,
                Yaricap = Tema.Px(10)
            };
            buton.Click += (s, e) => Git(ad);
            _menuListesi.Controls.Add(buton);
            _sayfalar[ad] = (buton, olustur);
        }

        private Control AsistanKarti()
        {
            var dis = new Panel { Dock = DockStyle.Bottom, Height = Tema.Px(196), BackColor = Color.Transparent, Padding = new Padding(Tema.Px(14), Tema.Px(8), Tema.Px(14), Tema.Px(22)) };
            var kart = new YuvarlakPanel
            {
                Dock = DockStyle.Fill,
                Dolgu = Color.FromArgb(20, 44, 82),
                Kenar = Color.FromArgb(44, 74, 120),
                Yaricap = Tema.Px(14),
                Padding = new Padding(Tema.Px(12))
            };
            var simge = Tema.Etiket(Simge.Ampul, Tema.Ikon(16f), Tema.Camgobegi);
            var baslik = Tema.Etiket("Yapay Zekâ Asistanı", Tema.Kalin(10.5f), Color.White);
            var alt = Tema.Etiket("Her zaman yanınızda!", Tema.Yazi(9f), Tema.MenuYazi);
            var buton = new YuvarlakButon
            {
                Text = "Soru Sor",
                SagIkon = Simge.Ileri,
                Dolgu = Tema.Ana,
                UzerindeDolgu = Color.FromArgb(29, 78, 216),
                YaziRengi = Color.White,
                Yaricap = Tema.Px(18),
                Height = Tema.Px(36),
                Font = Tema.Kalin(9.5f)
            }.Sigdir(14);
            buton.Click += (s, e) => AsistanaOdaklan();

            kart.Controls.AddRange(new Control[] { simge, baslik, alt, buton });
            kart.Resize += (s, e) =>
            {
                int orta(Control c) => (kart.Width - c.Width) / 2;
                simge.Location = new Point(orta(simge), Tema.Px(12));
                baslik.Location = new Point(orta(baslik), simge.Bottom + Tema.Px(4));
                alt.Location = new Point(orta(alt), baslik.Bottom + Tema.Px(2));
                buton.Location = new Point(orta(buton), alt.Bottom + Tema.Px(12));
            };
            dis.Controls.Add(kart);
            return dis;
        }

        private Control KullaniciKutusu()
        {
            var kutu = new Panel { Width = Tema.Px(220), BackColor = Color.Transparent };
            var avatar = new IkonDaire
            {
                Icerik = "MK",
                SimgeMi = false,
                Punto = 10.5f,
                Dolgu = Tema.Ana,
                IcerikRengi = Color.White,
                Size = new Size(Tema.Px(42), Tema.Px(42))
            };
            var ad = Tema.Etiket("Meral Kölemen", Tema.Kalin(10f), Tema.Baslik);
            var rol = Tema.Etiket("Yönetici", Tema.Yazi(8.5f), Tema.Ikincil);
            kutu.Controls.AddRange(new Control[] { avatar, ad, rol });
            kutu.Resize += (s, e) =>
            {
                avatar.Location = new Point(0, (kutu.Height - avatar.Height) / 2);
                ad.Location = new Point(avatar.Right + Tema.Px(10), kutu.Height / 2 - ad.Height + Tema.Px(2));
                rol.Location = new Point(avatar.Right + Tema.Px(10), kutu.Height / 2);
            };
            return kutu;
        }

        // ================= Gezinti =================

        public void Git(string sayfa)
        {
            if (!_sayfalar.TryGetValue(sayfa, out var kayit))
                return;

            foreach (var (b, _) in _sayfalar.Values)
                b.Secili = b == kayit.Buton;

            bool animasyon = _aktifSayfa != null && IsHandleCreated;
            if (animasyon)
                _gecis.StartTransition(_icerik);

            Mesaj.Dene(this, () =>
            {
                if (!_acikSayfalar.TryGetValue(sayfa, out var form) || form.IsDisposed)
                {
                    form = kayit.Olustur();
                    form.TopLevel = false;
                    form.FormBorderStyle = FormBorderStyle.None;
                    form.Dock = DockStyle.Fill;
                    form.BackColor = Tema.Zemin;
                    _icerik.Controls.Add(form);
                    form.Show();
                    _acikSayfalar[sayfa] = form;
                }
                else if (form is IYenilenebilir y)
                {
                    y.Yenile();
                }
                form.BringToFront();
                _aktifSayfa = form;
            });

            if (animasyon)
                _gecis.EndTransition();
            BildirimSayisiniGuncelle();
        }

        public void YeniOgrenci()
        {
            using var form = new OgrenciDuzenleForm(_servisler.Ogrenci, null);
            if (form.ShowDialog(this) == DialogResult.OK)
                (_aktifSayfa as IYenilenebilir)?.Yenile();
        }

        public void Yakinda(string modul, string tarih) =>
            Mesaj.Bilgi(this, $"{modul} modülü yapım aşamasında, {tarih} itibarıyla kullanılabilir olacak.");

        public void AsistanaOdaklan()
        {
            Git(AnaSayfa);
            (_aktifSayfa as PanoForm)?.AsistanaOdaklan();
        }

        private void BildirimSayisiniGuncelle()
        {
            try
            {
                int sayi = _servisler.Pano.Getir(DateTime.Today).Uyarilar.Count;
                _sayfalar[Bildirimler].Buton.Rozet = sayi;
                _sayfalar[Bildirimler].Buton.Invalidate();
                _lblZilRozet.Visible = sayi > 0;
            }
            catch
            {
                // Bildirim sayısı alınamazsa rozet gösterilmez
            }
        }

        // ================= Yardımcı çizim kontrolleri =================

        /// <summary>Lacivert, altında dalgalar olan menü zemini.</summary>
        private class MenuPaneli : Panel
        {
            public MenuPaneli()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
                BackColor = Tema.MenuZemin;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                for (int i = 0; i < 3; i++)
                {
                    float y = Height - Tema.Px(70 - i * 18);
                    using var yol = new GraphicsPath();
                    yol.AddLine(0, Height, 0, y);
                    yol.AddBezier(0, y, Width * 0.3f, y - Tema.Px(26), Width * 0.6f, y + Tema.Px(26), Width, y - Tema.Px(6));
                    yol.AddLine(Width, y, Width, Height);
                    yol.CloseFigure();
                    using var firca = new SolidBrush(Color.FromArgb(18 + i * 10, 59, 130, 246));
                    g.FillPath(firca, yol);
                }
            }
        }

        /// <summary>Menünün üstündeki dalga simgeli logo.</summary>
        private class LogoKontrol : Control
        {
            public LogoKontrol()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
                BackColor = Tema.MenuZemin;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.Clear(BackColor);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int ortaX = Width / 2;
                int y = Tema.Px(26);
                // Dalga simgesi
                using (var kalem = new Pen(Tema.Camgobegi, Tema.Px(4)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float yy = y + i * Tema.Px(10);
                        g.DrawBezier(kalem, ortaX - Tema.Px(40), yy + Tema.Px(6), ortaX - Tema.Px(20), yy - Tema.Px(6),
                                     ortaX + Tema.Px(5), yy + Tema.Px(14), ortaX + Tema.Px(40), yy);
                    }
                }
                using (var top = new SolidBrush(Tema.Camgobegi))
                    g.FillEllipse(top, ortaX + Tema.Px(18), y - Tema.Px(16), Tema.Px(12), Tema.Px(12));

                using var baslikFont = Tema.Koyu(17f);
                using var altFont = Tema.Yazi(8.5f);
                TextRenderer.DrawText(g, "AquaMind", baslikFont, new Rectangle(0, y + Tema.Px(26), Width, Tema.Px(36)), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "Yüzme Kursu Yönetim Sistemi", altFont, new Rectangle(0, y + Tema.Px(60), Width, Tema.Px(22)), Tema.MenuYazi,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }

    /// <summary>Henüz tamamlanmamış modüller için geçici sayfa.</summary>
    public class HazirlaniyorForm : XtraForm
    {
        public HazirlaniyorForm(string modul, string tarih)
        {
            Text = modul;
            BackColor = Tema.Zemin;
            var kart = new YuvarlakPanel { Dock = DockStyle.Fill };
            var simge = Tema.Etiket(Simge.Saat, Tema.Ikon(36f), Tema.Ana);
            var baslik = Tema.Etiket(modul, Tema.Koyu(20f), Tema.Baslik);
            var alt = Tema.Etiket($"Bu modül yapım aşamasında. Planlanan tarih: {tarih}", Tema.Yazi(11f), Tema.Ikincil);
            kart.Controls.AddRange(new Control[] { simge, baslik, alt });
            kart.Resize += (s, e) =>
            {
                int orta(Control c) => (kart.Width - c.Width) / 2;
                int y = kart.Height / 2 - Tema.Px(80);
                simge.Location = new Point(orta(simge), y);
                baslik.Location = new Point(orta(baslik), simge.Bottom + Tema.Px(10));
                alt.Location = new Point(orta(alt), baslik.Bottom + Tema.Px(8));
            };
            Controls.Add(kart);
        }
    }
}
