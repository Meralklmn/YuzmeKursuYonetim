using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Formlar.Temel
{
    /// <summary>
    /// Ekleme / düzenleme pencerelerinin soyut temel formu.
    /// Alanlar LayoutControl ile otomatik hizalanır; Kaydet'e basılınca
    /// alt formun Kaydet() metodu hata yönetimi içinde çağrılır.
    /// </summary>
    public abstract class DuzenlemeFormuTemel : XtraForm
    {
        protected readonly LayoutControl Yerlesim;

        protected DuzenlemeFormuTemel(string baslik, int genislik = 480, int yukseklik = 440)
        {
            Text = baslik;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(Tema.Px(genislik), Tema.Px(yukseklik));

            Yerlesim = new LayoutControl { Dock = DockStyle.Fill };

            var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 56 };
            var akis = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10, 10, 10, 0),
                BackColor = Color.Transparent
            };
            var btnKaydet = new SimpleButton { Text = "Kaydet", Size = new Size(110, 34) };
            btnKaydet.ImageOptions.ImageUri.Uri = "Save;Size16x16";
            btnKaydet.Click += (s, e) => KaydetTiklandi();
            var btnIptal = new SimpleButton { Text = "İptal", Size = new Size(100, 34), DialogResult = DialogResult.Cancel };
            akis.Controls.Add(btnKaydet);
            akis.Controls.Add(btnIptal);
            alt.Controls.Add(akis);

            Controls.Add(Yerlesim);
            Controls.Add(alt);
            CancelButton = btnIptal;
        }

        protected void AlanEkle(string etiket, Control kontrol)
        {
            Yerlesim.Root.AddItem(etiket, kontrol);
        }

        /// <summary>Alanlardaki değerleri nesneye aktarıp servise kaydeder.</summary>
        protected abstract void Kaydet();

        private void KaydetTiklandi()
        {
            if (Mesaj.Dene(this, Kaydet))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
