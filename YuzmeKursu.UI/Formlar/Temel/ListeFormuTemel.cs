using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using YuzmeKursu.Entities.Abstract;
using YuzmeKursu.UI.Kontroller;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Formlar.Temel
{
    /// <summary>
    /// Tüm liste sayfalarının ortak soyut (abstract) temel formu.
    /// Başlık, grid, arama ve hata yönetimi burada; her alt form yalnızca
    /// kendi verisini, kolonlarını ve işlemlerini tanımlar (Template Method).
    /// </summary>
    public abstract class ListeFormuTemel<T> : XtraForm, IYenilenebilir, IListeIslemleri, IAranabilir where T : class, IEntity
    {
        protected readonly GridControl Grid;
        protected readonly GridView View;
        private readonly LabelControl _lblAltBaslik;

        protected ListeFormuTemel(string baslik)
        {
            Text = baslik;

            BackColor = Tema.Zemin;

            // ---- Sayfa başlığı ve işlem düğmeleri ----
            var ust = new Panel { Dock = DockStyle.Top, Height = Tema.Px(86), BackColor = Tema.Zemin, Padding = new Padding(Tema.Px(8), Tema.Px(6), Tema.Px(8), Tema.Px(10)) };
            var lblBaslik = Tema.Etiket(baslik, Tema.Koyu(20f), Tema.Baslik);
            lblBaslik.Location = new Point(Tema.Px(8), Tema.Px(6));
            _lblAltBaslik = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Horizontal };
            _lblAltBaslik.Appearance.Font = Tema.Yazi(10f);
            _lblAltBaslik.Appearance.ForeColor = Tema.Ikincil;
            _lblAltBaslik.Appearance.BackColor = Color.Transparent;
            _lblAltBaslik.Location = new Point(Tema.Px(10), Tema.Px(48));

            var dugmeler = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                BackColor = Tema.Zemin,
                Padding = new Padding(0, Tema.Px(14), 0, 0)
            };
            dugmeler.Controls.Add(IslemButonu("Yeni", Simge.Ekle, YeniKayit, birincil: true));
            dugmeler.Controls.Add(IslemButonu("Düzenle", Simge.Duzenle, SeciliyiDuzenle));
            dugmeler.Controls.Add(IslemButonu(SilMetni, Simge.Sil, SeciliyiSil));
            dugmeler.Controls.Add(IslemButonu("Yenile", Simge.Yenile, Yenile));
            dugmeler.Controls.Add(IslemButonu("Excel", Simge.Excel, ExceleAktar));

            ust.Controls.Add(lblBaslik);
            ust.Controls.Add(_lblAltBaslik);
            ust.Controls.Add(dugmeler);

            // ---- Grid ----
            Grid = new GridControl { Dock = DockStyle.Fill };
            View = new GridView(Grid);
            Grid.MainView = View;
            Grid.ViewCollection.Add(View);

            View.OptionsBehavior.Editable = false;
            View.OptionsView.ShowGroupPanel = false;
            View.OptionsDetail.EnableMasterViewMode = false;
            View.OptionsFind.AlwaysVisible = true;
            View.OptionsFind.ShowFindButton = false;
            View.OptionsFind.ShowClearButton = false;
            View.OptionsFind.FindNullPrompt = "Ara...";
            Gosterim.ModernTablo(View);
            View.DoubleClick += (s, e) => SeciliyiDuzenle();
            View.CustomColumnDisplayText += (s, e) => Gosterim.GridMetni(e);
            View.CustomDrawCell += (s, e) =>
            {
                Gosterim.SeviyeEtiketiCiz(e);
                if (!e.Handled)
                    Gosterim.AvatarCiz(e);
            };

            var gridKutusu = new YuvarlakPanel { Dock = DockStyle.Fill, Padding = new Padding(Tema.Px(14)) };
            gridKutusu.Controls.Add(Grid);

            // Dock sırası: önce Fill, sonra Top eklenir
            Controls.Add(gridKutusu);
            Controls.Add(ust);

            Load += (s, e) =>
            {
                KolonlariOlustur(View);
                Yenile();
            };
        }

        // ---- Alt formların doldurması gereken soyut metotlar ----
        protected abstract List<T> VerileriGetir();
        protected abstract void KolonlariOlustur(GridView view);
        protected abstract bool YeniKayitAc();
        protected abstract bool DuzenlemeAc(T kayit);
        protected abstract void Sil(T kayit);

        // ---- İsteğe bağlı olarak ezilebilen (virtual) üyeler ----
        public virtual string SilMetni => "Sil";
        protected virtual string SilmeOnayMetni(T kayit) => "Seçili kayıt silinsin mi?";
        protected virtual string AltBaslikMetni(int kayitSayisi) => $"{kayitSayisi} kayıt";

        protected T? SeciliKayit => View.GetFocusedRow() as T;

        public void Yenile()
        {
            Mesaj.Dene(this, () =>
            {
                var veriler = VerileriGetir();
                Grid.DataSource = veriler;
                View.BestFitColumns();
                _lblAltBaslik.Text = AltBaslikMetni(veriler.Count);
            });
        }

        public void YeniKayit()
        {
            if (YeniKayitAc())
                Yenile();
        }

        public void SeciliyiDuzenle()
        {
            var kayit = SeciliKayit;
            if (kayit == null)
            {
                Mesaj.Uyari(this, "Lütfen listeden bir kayıt seçin.");
                return;
            }
            if (DuzenlemeAc(kayit))
                Yenile();
        }

        public void SeciliyiSil()
        {
            var kayit = SeciliKayit;
            if (kayit == null)
            {
                Mesaj.Uyari(this, "Lütfen listeden bir kayıt seçin.");
                return;
            }
            if (!Mesaj.Onay(this, SilmeOnayMetni(kayit)))
                return;
            if (Mesaj.Dene(this, () => Sil(kayit)))
                Yenile();
        }

        public void ExceleAktar() => Disari.Excel(this, Grid, Text);

        public void Ara(string metin)
        {
            View.ApplyFindFilter(metin);
        }

        private static YuvarlakButon IslemButonu(string metin, string simge, Action tiklama, bool birincil = false)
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
            return b;
        }
    }
}
