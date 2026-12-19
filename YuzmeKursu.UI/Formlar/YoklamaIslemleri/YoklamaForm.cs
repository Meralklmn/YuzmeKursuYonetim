using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Entities.Concrete;
using YuzmeKursu.Entities.Enums;
using YuzmeKursu.UI.Formlar.Temel;
using YuzmeKursu.UI.Kontroller;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI.Formlar.YoklamaIslemleri
{
    /// <summary>
    /// Grup ve tarih seçilerek o dersin yoklamasının alındığı sayfa.
    /// Durum sütunu doğrudan tablo içinde (RadioGroup) işaretlenir.
    /// </summary>
    public class YoklamaForm : XtraForm, IYenilenebilir
    {
        private readonly IYoklamaServis _servis;
        private readonly IKursGrubuServis _grupServis;
        private readonly SayfaBasligi _baslik = new("Yoklama");
        private readonly LookUpEdit _lkpGrup = new();
        private readonly DateEdit _dtTarih = new();
        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly Label _lblOzet = Tema.Etiket("", Tema.Kalin(10f), Tema.Ikincil);
        private Dictionary<int, KursGrubu> _gruplar = new();
        private bool _yukleniyor;

        public YoklamaForm(IYoklamaServis servis, IKursGrubuServis grupServis)
        {
            _servis = servis;
            _grupServis = grupServis;
            Text = "Yoklama";
            BackColor = Tema.Zemin;

            _baslik.Dugme("Kaydet", Simge.Onay, Kaydet, birincil: true);
            _baslik.Dugme("Tümü Geldi", Simge.Kisiler, TumuGeldi);

            // ---- Seçim çubuğu ----
            var secim = new YuvarlakPanel { Dock = DockStyle.Top, Height = Tema.Px(76), Padding = new Padding(Tema.Px(18), Tema.Px(14), Tema.Px(18), Tema.Px(14)) };
            var lblGrup = Tema.Etiket("Kurs grubu", Tema.Kalin(9.5f), Tema.Ikincil);
            var lblTarih = Tema.Etiket("Ders tarihi", Tema.Kalin(9.5f), Tema.Ikincil);
            _lkpGrup.Properties.DisplayMember = "Ad";
            _lkpGrup.Properties.ValueMember = "Id";
            _lkpGrup.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Grup"));
            _lkpGrup.Properties.Columns.Add(new LookUpColumnInfo("Program", "Gün / Saat"));
            _lkpGrup.Properties.NullText = "Grup seçin";
            _lkpGrup.Width = Tema.Px(300);
            _lkpGrup.EditValueChanged += (s, e) => GrupDegisti();
            _dtTarih.Width = Tema.Px(170);
            _dtTarih.Properties.MaxValue = DateTime.Today;
            _dtTarih.EditValueChanged += (s, e) => { if (!_yukleniyor) Listele(); };
            secim.Controls.AddRange(new Control[] { lblGrup, _lkpGrup, lblTarih, _dtTarih, _lblOzet });
            secim.Resize += (s, e) =>
            {
                int y = (secim.Height - _lkpGrup.Height) / 2;
                lblGrup.Location = new Point(Tema.Px(18), y + Tema.Px(3));
                _lkpGrup.Location = new Point(lblGrup.Right + Tema.Px(10), y);
                lblTarih.Location = new Point(_lkpGrup.Right + Tema.Px(24), y + Tema.Px(3));
                _dtTarih.Location = new Point(lblTarih.Right + Tema.Px(10), y);
                _lblOzet.Location = new Point(secim.Width - _lblOzet.Width - Tema.Px(20), y + Tema.Px(3));
            };
            _lblOzet.SizeChanged += (s, e) => _lblOzet.Left = secim.Width - _lblOzet.Width - Tema.Px(20);

            // ---- Yoklama tablosu ----
            _view = new GridView(_grid);
            _grid.MainView = _view;
            Gosterim.ModernTablo(_view);
            _view.OptionsView.ShowGroupPanel = false;
            _view.OptionsCustomization.AllowSort = false;
            _view.OptionsCustomization.AllowFilter = false;
            _view.RowHeight = Tema.Px(46);
            _view.CustomDrawCell += (s, e) => Gosterim.AvatarCiz(e);
            _view.CellValueChanged += (s, e) => OzetiGuncelle();

            var durumEditoru = new RepositoryItemRadioGroup { Columns = 4 };
            foreach (YoklamaDurumu d in Enum.GetValues<YoklamaDurumu>())
                durumEditoru.Items.Add(new RadioGroupItem(d, d.Aciklama()));
            durumEditoru.EditValueChanged += (s, e) => _view.PostEditor();
            _grid.RepositoryItems.Add(durumEditoru);

            var colAd = _view.Columns.AddVisible(nameof(YoklamaSatiri.OgrenciAdSoyad), "Öğrenci");
            colAd.OptionsColumn.AllowEdit = false;
            colAd.Width = Tema.Px(260);
            var colDurum = _view.Columns.AddVisible(nameof(YoklamaSatiri.Durum), "Durum");
            colDurum.ColumnEdit = durumEditoru;
            colDurum.Width = Tema.Px(420);
            var colAciklama = _view.Columns.AddVisible(nameof(YoklamaSatiri.Aciklama), "Açıklama");
            colAciklama.Width = Tema.Px(260);

            _view.RowCellStyle += (s, e) =>
            {
                if (_view.GetRow(e.RowHandle) is YoklamaSatiri satir && e.Column == colAd && satir.Durum == YoklamaDurumu.Gelmedi)
                    e.Appearance.ForeColor = Tema.Kirmizi;
            };

            var tabloKarti = new YuvarlakPanel { Dock = DockStyle.Fill, Padding = new Padding(Tema.Px(14)) };
            tabloKarti.Controls.Add(_grid);
            var bosluk = new Panel { Dock = DockStyle.Top, Height = Tema.Px(12), BackColor = Tema.Zemin };

            Controls.Add(tabloKarti);
            Controls.Add(bosluk);
            Controls.Add(secim);
            Controls.Add(_baslik);

            Load += (s, e) => Yenile();
        }

        public void Yenile()
        {
            Mesaj.Dene(this, () =>
            {
                var seciliId = _lkpGrup.EditValue as int?;
                var gruplar = _grupServis.Listele();
                _gruplar = gruplar.ToDictionary(g => g.Id);
                _lkpGrup.Properties.DataSource = gruplar
                    .Select(g => new { g.Id, g.Ad, Program = $"{g.Gun.Aciklama()} {g.BaslangicSaati:hh\\:mm}" })
                    .ToList();

                if (seciliId != null && _gruplar.ContainsKey(seciliId.Value))
                    Listele();
                else if (gruplar.Count > 0)
                    _lkpGrup.EditValue = gruplar[0].Id;   // GrupDegisti tetiklenir
            });
        }

        private void GrupDegisti()
        {
            if (_lkpGrup.EditValue is not int id || !_gruplar.TryGetValue(id, out var grup))
                return;
            // Grubun bugünden önceki (veya bugünkü) son ders günü
            var bugun = DateTime.Today;
            int geri = ((int)bugun.DayOfWeek - (int)grup.Gun + 7) % 7;
            _yukleniyor = true;
            _dtTarih.DateTime = bugun.AddDays(-geri);
            _yukleniyor = false;
            Listele();
        }

        private void Listele()
        {
            if (_lkpGrup.EditValue is not int id || _dtTarih.EditValue == null)
                return;
            Mesaj.Dene(this, () =>
            {
                var satirlar = _servis.GrubunYoklamasi(id, _dtTarih.DateTime);
                _grid.DataSource = satirlar;
                var grup = _gruplar[id];
                bool alindi = satirlar.Any(s => s.DahaOnceAlindi);
                _baslik.AltBaslik = $"{grup.Ad} · {_dtTarih.DateTime:dd MMMM yyyy, dddd}" +
                                    (alindi ? "  ·  Bu dersin yoklaması daha önce alınmış, değiştirebilirsiniz." : "  ·  Yeni yoklama");
                OzetiGuncelle();
            });
        }

        private List<YoklamaSatiri> Satirlar() => _grid.DataSource as List<YoklamaSatiri> ?? new();

        private void OzetiGuncelle()
        {
            var s = Satirlar();
            if (s.Count == 0)
            {
                _lblOzet.Text = "Bu grupta kayıtlı öğrenci yok";
                return;
            }
            int Say(YoklamaDurumu d) => s.Count(x => x.Durum == d);
            _lblOzet.Text = $"Geldi {Say(YoklamaDurumu.Geldi)}   ·   Gelmedi {Say(YoklamaDurumu.Gelmedi)}   ·   " +
                            $"İzinli {Say(YoklamaDurumu.Izinli)}   ·   Geç {Say(YoklamaDurumu.Gec)}";
        }

        private void TumuGeldi()
        {
            _view.CloseEditor();
            foreach (var s in Satirlar())
                s.Durum = YoklamaDurumu.Geldi;
            _view.RefreshData();
            OzetiGuncelle();
        }

        private void Kaydet()
        {
            if (_lkpGrup.EditValue is not int id)
            {
                Mesaj.Uyari(this, "Lütfen bir kurs grubu seçin.");
                return;
            }
            _view.CloseEditor();
            _view.UpdateCurrentRow();
            if (Mesaj.Dene(this, () => _servis.Kaydet(id, _dtTarih.DateTime, Satirlar())))
            {
                Mesaj.Bilgi(this, "Yoklama kaydedildi.");
                Listele();
            }
        }
    }
}
