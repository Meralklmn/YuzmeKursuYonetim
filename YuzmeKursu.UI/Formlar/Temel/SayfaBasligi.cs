using System.ComponentModel;
using YuzmeKursu.UI.Kontroller;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Formlar.Temel
{
    /// <summary>
    /// Sayfaların üstündeki başlık şeridi: solda başlık ve alt başlık,
    /// sağda yuvarlak işlem düğmeleri.
    /// </summary>
    public class SayfaBasligi : Panel
    {
        private readonly Label _altBaslik;
        private readonly FlowLayoutPanel _dugmeler;

        public SayfaBasligi(string baslik)
        {
            Dock = DockStyle.Top;
            Height = Tema.Px(86);
            BackColor = Tema.Zemin;
            Padding = new Padding(Tema.Px(8), Tema.Px(6), Tema.Px(8), Tema.Px(10));

            var lbl = Tema.Etiket(baslik, Tema.Koyu(20f), Tema.Baslik);
            lbl.Location = new Point(Tema.Px(8), Tema.Px(6));
            _altBaslik = Tema.Etiket("", Tema.Yazi(10f), Tema.Ikincil);
            _altBaslik.Location = new Point(Tema.Px(10), Tema.Px(48));
            _dugmeler = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                BackColor = Tema.Zemin,
                Padding = new Padding(0, Tema.Px(14), 0, 0)
            };
            Controls.Add(lbl);
            Controls.Add(_altBaslik);
            Controls.Add(_dugmeler);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AltBaslik
        {
            get => _altBaslik.Text;
            set => _altBaslik.Text = value;
        }

        /// <summary>Sağa yeni bir düğme ekler (ilk eklenen en sağda durur).</summary>
        public YuvarlakButon Dugme(string metin, string simge, Action tiklama, bool birincil = false)
        {
            var b = new YuvarlakButon
            {
                Text = metin,
                Ikon = simge,
                Font = Tema.Kalin(9.5f),
                Height = Tema.Px(40),
                Yaricap = Tema.Px(20),
                Margin = new Padding(Tema.Px(8), 0, 0, 0),
                Dolgu = birincil ? Tema.Ana : Color.White,
                UzerindeDolgu = birincil ? Color.FromArgb(29, 78, 216) : Tema.AnaAcik,
                YaziRengi = birincil ? Color.White : Tema.Baslik,
                IkonRengi = birincil ? Color.White : Tema.Ana
            }.Sigdir(14);
            b.Click += (s, e) => tiklama();
            _dugmeler.Controls.Add(b);
            return b;
        }
    }
}
