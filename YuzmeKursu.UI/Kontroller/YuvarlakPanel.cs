using System.ComponentModel;
using System.Drawing.Drawing2D;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Kontroller
{
    /// <summary>
    /// Köşeleri yuvarlatılmış kart. Düz renk veya degrade dolgu,
    /// isteğe bağlı kenar çizgisi ve dekoratif su dalgaları çizebilir.
    /// </summary>
    public class YuvarlakPanel : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Yaricap { get; set; } = Tema.Px(16);
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Dolgu { get; set; } = Color.White;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? Dolgu2 { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float DegradeAcisi { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Kenar { get; set; } = Color.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Dalgalar { get; set; }

        public YuvarlakPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Padding = new Padding(Tema.Px(18));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            if (r.Width <= 2 || r.Height <= 2)
                return;

            using var yol = Tema.Yuvarlak(r, Yaricap);
            using (Brush firca = Dolgu2.HasValue
                       ? new LinearGradientBrush(r, Dolgu, Dolgu2.Value, DegradeAcisi)
                       : new SolidBrush(Dolgu))
                g.FillPath(firca, yol);

            if (Dalgalar)
                DalgalariCiz(g, yol, r);

            if (Kenar != Color.Empty)
            {
                using var kalem = new Pen(Kenar);
                g.DrawPath(kalem, yol);
            }
            base.OnPaint(e);
        }

        private static void DalgalariCiz(Graphics g, GraphicsPath sinir, Rectangle r)
        {
            g.SetClip(sinir);
            var katmanlar = new[] { (0.62f, 28), (0.74f, 40), (0.86f, 55) };
            int i = 0;
            foreach (var (yukseklikOrani, alfa) in katmanlar)
            {
                float y = r.Height * yukseklikOrani;
                float genlik = r.Height * 0.07f;
                using var dalga = new GraphicsPath();
                dalga.AddLine(r.Left, r.Bottom, r.Left, y);
                float adim = r.Width / 3f;
                for (int k = 0; k < 3; k++)
                {
                    float x0 = r.Left + k * adim;
                    float yon = (k + i) % 2 == 0 ? -1 : 1;
                    dalga.AddBezier(x0, y, x0 + adim / 3, y + yon * genlik, x0 + 2 * adim / 3, y - yon * genlik, x0 + adim, y);
                }
                dalga.AddLine(r.Right, y, r.Right, r.Bottom);
                dalga.CloseFigure();
                using var firca = new SolidBrush(Color.FromArgb(alfa, Color.White));
                g.FillPath(firca, dalga);
                i++;
            }
            // Sağ üstte ışık halkaları
            for (int k = 0; k < 3; k++)
            {
                int cap = (int)(r.Height * (0.9f + k * 0.35f));
                var halka = new Rectangle(r.Right - cap / 2 - Tema.Px(60), -cap / 3, cap, cap);
                using var kalem = new Pen(Color.FromArgb(22, Color.White), Tema.Px(2));
                g.DrawEllipse(kalem, halka);
            }
            g.ResetClip();
        }
    }
}
