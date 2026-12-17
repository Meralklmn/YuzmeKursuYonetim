using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using YuzmeKursu.Entities.Abstract;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Formlar.Temel
{
    /// <summary>
    /// Tüm liste ekranlarının ortak soyut (abstract) temel formu.
    /// Grid, araç çubuğu (Yeni / Düzenle / Sil / Yenile) ve hata yönetimi burada;
    /// her alt form yalnızca kendi verisini ve kolonlarını tanımlar (Template Method).
    /// </summary>
    public abstract class ListeFormuTemel<T> : XtraForm where T : class, IEntity
    {
        protected readonly GridControl Grid;
        protected readonly GridView View;

        protected ListeFormuTemel(string baslik)
        {
            Text = baslik;

            Grid = new GridControl { Dock = DockStyle.Fill };
            View = new GridView(Grid);
            Grid.MainView = View;
            Grid.ViewCollection.Add(View);

            View.OptionsBehavior.Editable = false;
            View.OptionsView.ShowGroupPanel = false;
            View.OptionsView.ShowAutoFilterRow = true;
            View.OptionsFind.AlwaysVisible = true;
            View.OptionsFind.FindNullPrompt = "Aramak için yazın...";
            View.OptionsSelection.EnableAppearanceFocusedCell = false;
            View.DoubleClick += (s, e) => SeciliyiDuzenle();
            View.CustomColumnDisplayText += (s, e) => Gosterim.GridMetni(e);

            var arac = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            var akis = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8, 7, 8, 0), BackColor = Color.Transparent };
            akis.Controls.Add(Buton("Yeni", "Add;Size16x16", (s, e) => YeniKayit()));
            akis.Controls.Add(Buton("Düzenle", "Edit;Size16x16", (s, e) => SeciliyiDuzenle()));
            akis.Controls.Add(Buton(SilButonMetni, "Delete;Size16x16", (s, e) => SeciliyiSil()));
            akis.Controls.Add(Buton("Yenile", "Refresh;Size16x16", (s, e) => Yenile()));
            akis.Controls.Add(Buton("Excel'e Aktar", "ExportToXLSX;Size16x16", (s, e) => ExceleAktar()));
            arac.Controls.Add(akis);

            // Dock sırası: önce Fill, sonra Top eklenir
            Controls.Add(Grid);
            Controls.Add(arac);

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
        protected virtual string SilButonMetni => "Sil";
        protected virtual string SilmeOnayMetni(T kayit) => "Seçili kayıt silinsin mi?";

        protected T? SeciliKayit => View.GetFocusedRow() as T;

        public void Yenile()
        {
            Mesaj.Dene(this, () =>
            {
                Grid.DataSource = VerileriGetir();
                View.BestFitColumns();
            });
        }

        private void YeniKayit()
        {
            if (YeniKayitAc())
                Yenile();
        }

        private void SeciliyiDuzenle()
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

        private void SeciliyiSil()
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

        private void ExceleAktar()
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel dosyası (*.xlsx)|*.xlsx",
                FileName = $"{Text}_{DateTime.Now:yyyyMMdd}.xlsx"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;
            if (Mesaj.Dene(this, () => Grid.ExportToXlsx(dialog.FileName)))
                Mesaj.Bilgi(this, "Liste Excel'e aktarıldı.");
        }

        private static SimpleButton Buton(string metin, string resim, EventHandler tiklama)
        {
            var b = new SimpleButton { Text = metin, Height = 34, AutoSize = true, Margin = new Padding(0, 0, 6, 0) };
            b.ImageOptions.ImageUri.Uri = resim;
            b.Click += tiklama;
            return b;
        }
    }
}
