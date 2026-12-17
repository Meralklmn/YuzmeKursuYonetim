using DevExpress.XtraEditors;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.UI.Kontroller;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Formlar.Pano
{
    /// <summary>Akıllı uyarıların (bildirimlerin) listelendiği sayfa.</summary>
    public class BildirimForm : XtraForm, IYenilenebilir
    {
        private readonly IPanoServis _servis;
        private readonly FlowLayoutPanel _liste;

        public BildirimForm(IPanoServis servis)
        {
            _servis = servis;
            Text = "Bildirimler";
            BackColor = Tema.Zemin;

            var baslik = Tema.Etiket("Bildirimler", Tema.Koyu(20f), Tema.Baslik);
            baslik.Dock = DockStyle.Top;
            baslik.AutoSize = false;
            baslik.Height = Tema.Px(56);
            baslik.TextAlign = ContentAlignment.MiddleLeft;

            var kart = new YuvarlakPanel { Dock = DockStyle.Fill };
            _liste = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.White
            };
            _liste.Resize += (s, e) => { foreach (Control c in _liste.Controls) c.Width = _liste.ClientSize.Width - Tema.Px(10); };
            kart.Controls.Add(_liste);

            Controls.Add(kart);
            Controls.Add(baslik);
            Load += (s, e) => Yenile();
        }

        public void Yenile()
        {
            Mesaj.Dene(this, () =>
            {
                _liste.Controls.Clear();
                var uyarilar = _servis.Getir(DateTime.Today).Uyarilar;
                if (uyarilar.Count == 0)
                    _liste.Controls.Add(Satir(Simge.Onay, "Her şey yolunda", "Şu an dikkat gerektiren bir durum yok.", Tema.Yesil, Tema.YesilAcik));
                foreach (var u in uyarilar)
                {
                    var (renk, zemin, simge) = u.Tur switch
                    {
                        UyariTuru.Kontenjan => (Tema.Kirmizi, Tema.KirmiziAcik, Simge.Kisiler),
                        UyariTuru.Devamsizlik => (Tema.Turuncu, Tema.TuruncuAcik, Simge.Uyari),
                        _ => (Tema.Ana, Tema.AnaAcik, Simge.Para)
                    };
                    _liste.Controls.Add(Satir(simge, u.Baslik, u.Metin, renk, zemin));
                }
                foreach (Control c in _liste.Controls) c.Width = _liste.ClientSize.Width - Tema.Px(10);
            });
        }

        private static Control Satir(string simge, string baslik, string metin, Color renk, Color zemin)
        {
            var satir = new Panel { Height = Tema.Px(72), BackColor = Color.White, Margin = new Padding(0, 0, 0, Tema.Px(6)) };
            var ikon = new IkonDaire { Icerik = simge, Dolgu = zemin, IcerikRengi = renk, Location = new Point(0, Tema.Px(12)) };
            var lblBaslik = Tema.Etiket(baslik, Tema.Kalin(11f), Tema.Baslik);
            lblBaslik.Location = new Point(ikon.Right + Tema.Px(14), Tema.Px(14));
            var lblMetin = Tema.Etiket(metin, Tema.Yazi(10f), Tema.Ikincil);
            lblMetin.Location = new Point(ikon.Right + Tema.Px(14), Tema.Px(38));
            satir.Controls.AddRange(new Control[] { ikon, lblBaslik, lblMetin });
            return satir;
        }
    }
}
