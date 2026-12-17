using System.ComponentModel;
using System.Drawing.Drawing2D;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Kontroller
{
    /// <summary>
    /// Modern, yuvarlak köşeli düğme. Solda isteğe bağlı simge, sağda isteğe bağlı ok,
    /// fareyle üzerine gelince renk değiştirir. Menü öğesi olarak da kullanılır.
    /// </summary>
    public class YuvarlakButon : Control
    {
        private bool _uzerinde;
        private bool _secili;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? Ikon { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? SagIkon { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Dolgu { get; set; } = Color.White;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color UzerindeDolgu { get; set; } = Tema.AnaAcik;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SeciliDolgu { get; set; } = Tema.MenuSecili;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color YaziRengi { get; set; } = Tema.Baslik;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color IkonRengi { get; set; } = Color.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Kenar { get; set; } = Color.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Yaricap { get; set; } = Tema.Px(10);
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Ortala { get; set; } = true;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Rozet { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float IkonPunto { get; set; } = 11f;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Secili
        {
            get => _secili;
            set { _secili = value; Invalidate(); }
        }

        public YuvarlakButon()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = Tema.Kalin(10f);
            Height = Tema.Px(40);
        }

        /// <summary>Genişliği yazıya ve simgeye göre ayarlar.</summary>
        public YuvarlakButon Sigdir(int yatayBosluk = 18)
        {
            int w = TextRenderer.MeasureText(Text, Font).Width + Tema.Px(yatayBosluk * 2);
            if (!string.IsNullOrEmpty(Ikon)) w += Tema.Px(26);
            if (!string.IsNullOrEmpty(SagIkon)) w += Tema.Px(22);
            Width = w;
            return this;
        }

        protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            var dolgu = _secili ? SeciliDolgu : _uzerinde ? UzerindeDolgu : Dolgu;

            using (var yol = Tema.Yuvarlak(r, Yaricap))
            {
                if (dolgu.A > 0)
                {
                    using var firca = new SolidBrush(dolgu);
                    g.FillPath(firca, yol);
                }
                if (Kenar != Color.Empty)
                {
                    using var kalem = new Pen(Kenar);
                    g.DrawPath(kalem, yol);
                }
            }

            var ikonRengi = IkonRengi == Color.Empty ? YaziRengi : IkonRengi;
            using var ikonFont = Tema.Ikon(IkonPunto);
            int ikonG = string.IsNullOrEmpty(Ikon) ? 0 : Tema.Px(26);
            int sagG = string.IsNullOrEmpty(SagIkon) ? 0 : Tema.Px(20);
            var yaziBoyu = TextRenderer.MeasureText(Text, Font);
            int icerikG = ikonG + yaziBoyu.Width + sagG;
            int x = Ortala ? (Width - icerikG) / 2 : Tema.Px(16);

            if (ikonG > 0)
                TextRenderer.DrawText(g, Ikon, ikonFont, new Rectangle(x, 0, ikonG, Height), ikonRengi,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x + ikonG, 0, yaziBoyu.Width + 4, Height), YaziRengi,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
            if (sagG > 0)
            {
                using var okFont = Tema.Ikon(9f);
                TextRenderer.DrawText(g, SagIkon, okFont, new Rectangle(x + ikonG + yaziBoyu.Width + Tema.Px(8), 0, sagG, Height),
                    YaziRengi, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
            }

            if (Rozet > 0)
            {
                int cap = Tema.Px(20);
                var daire = new Rectangle(Width - cap - Tema.Px(14), (Height - cap) / 2, cap, cap);
                using var kirmizi = new SolidBrush(Tema.Kirmizi);
                g.FillEllipse(kirmizi, daire);
                using var rozetFont = Tema.Kalin(8f);
                TextRenderer.DrawText(g, Rozet.ToString(), rozetFont, daire, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
