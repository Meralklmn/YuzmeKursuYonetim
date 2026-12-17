using DevExpress.XtraGrid;

namespace YuzmeKursu.UI.Yardimcilar
{
    /// <summary>Grid verisini dosyaya aktarma işlemleri.</summary>
    public static class Disari
    {
        public static void Excel(IWin32Window sahip, GridControl grid, string dosyaAdi)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel dosyası (*.xlsx)|*.xlsx",
                FileName = $"{dosyaAdi}_{DateTime.Now:yyyyMMdd}.xlsx"
            };
            if (dialog.ShowDialog(sahip) != DialogResult.OK)
                return;
            if (Mesaj.Dene(sahip, () => grid.ExportToXlsx(dialog.FileName)))
                Mesaj.Bilgi(sahip, "Liste Excel'e aktarıldı.");
        }
    }
}
