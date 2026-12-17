using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraTabbedMdi;
using YuzmeKursu.UI.Formlar.Antrenor;
using YuzmeKursu.UI.Formlar.Grup;
using YuzmeKursu.UI.Formlar.Ogrenci;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Formlar
{
    /// <summary>
    /// Uygulamanın ana penceresi: Ribbon menü + sekmeli (MDI) çalışma alanı.
    /// </summary>
    public class AnaForm : RibbonForm
    {
        private readonly UygulamaServisleri _servisler;
        private readonly RibbonControl _ribbon;
        private readonly XtraTabbedMdiManager _sekmeler;

        public AnaForm(UygulamaServisleri servisler)
        {
            _servisler = servisler;

            Text = "Yüzme Kursu Yönetim ve Gelişim Takip Sistemi";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1024, 680);
            IsMdiContainer = true;

            _ribbon = new RibbonControl
            {
                ShowApplicationButton = DefaultBoolean.False,
                ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden,
                RibbonStyle = RibbonControlStyle.Office2019
            };
            Ribbon = _ribbon;

            // ---- Ana Sayfa sekmesi ----
            var anaSayfa = new RibbonPage("Ana Sayfa");
            _ribbon.Pages.Add(anaSayfa);

            var grpYonetim = new RibbonPageGroup("Kurs Yönetimi");
            anaSayfa.Groups.Add(grpYonetim);
            grpYonetim.ItemLinks.Add(Buton("Öğrenciler", "Customer;Size32x32",
                () => SekmeAc(() => new OgrenciListeForm(_servisler.Ogrenci))));
            grpYonetim.ItemLinks.Add(Buton("Antrenörler", "BOEmployee;Size32x32",
                () => SekmeAc(() => new AntrenorListeForm(_servisler.Antrenor))));
            grpYonetim.ItemLinks.Add(Buton("Kurs Grupları", "BOTask;Size32x32",
                () => SekmeAc(() => new GrupListeForm(_servisler.KursGrubu, _servisler.Antrenor))));

            var grpGorunum = new RibbonPageGroup("Görünüm");
            anaSayfa.Groups.Add(grpGorunum);
            var temaGaleri = new SkinRibbonGalleryBarItem { Caption = "Tema" };
            _ribbon.Items.Add(temaGaleri);
            grpGorunum.ItemLinks.Add(temaGaleri);

            // ---- Durum çubuğu ----
            var durum = new RibbonStatusBar { Ribbon = _ribbon };
            var bilgi = new BarStaticItem { Caption = $"Bugün: {DateTime.Today:dd MMMM yyyy, dddd}" };
            _ribbon.Items.Add(bilgi);
            durum.ItemLinks.Add(bilgi);

            Controls.Add(durum);
            Controls.Add(_ribbon);

            _sekmeler = new XtraTabbedMdiManager { MdiParent = this };

            Shown += (s, e) => SekmeAc(() => new OgrenciListeForm(_servisler.Ogrenci));
        }

        private BarButtonItem Buton(string baslik, string resim, Action tiklama)
        {
            var buton = new BarButtonItem { Caption = baslik, RibbonStyle = RibbonItemStyles.Large };
            buton.ImageOptions.ImageUri.Uri = resim;
            buton.ItemClick += (s, e) => tiklama();
            _ribbon.Items.Add(buton);
            return buton;
        }

        /// <summary>
        /// Form zaten açıksa o sekmeye geçer, değilse yeni sekme olarak açar.
        /// </summary>
        private void SekmeAc<TForm>(Func<TForm> olustur) where TForm : Form
        {
            var acik = MdiChildren.OfType<TForm>().FirstOrDefault();
            if (acik != null)
            {
                acik.Activate();
                return;
            }
            Mesaj.Dene(this, () =>
            {
                var form = olustur();
                form.MdiParent = this;
                form.Show();
            });
        }
    }
}
