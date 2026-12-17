using System.ComponentModel;
using System.Drawing.Drawing2D;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Kontroller
{
    /// <summary>Renkli daire (veya yuvarlak kare) içinde simge ya da yazı.</summary>
    public class IkonDaire : Control
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Icerik { get; set; } = "";
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SimgeMi { get; set; } = true;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Dolgu { get; set; } = Tema.AnaAcik;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color IcerikRengi { get; set; } = Tema.Ana;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Punto { get; set; } = 14f;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Yaricap { get; set; } = -1; // -1: tam daire

        public IkonDaire()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(Tema.Px(48), Tema.Px(48));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var firca = new SolidBrush(Dolgu))
            {
                if (Yaricap < 0)
                    g.FillEllipse(firca, r);
                else
                {
                    using var yol = Tema.Yuvarlak(r, Yaricap);
                    g.FillPath(firca, yol);
                }
            }
            using var font = SimgeMi ? Tema.Ikon(Punto) : Tema.Kalin(Punto);
            TextRenderer.DrawText(g, Icerik, font, r, IcerikRengi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
