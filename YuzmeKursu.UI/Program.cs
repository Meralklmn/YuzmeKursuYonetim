using System.IO;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using YuzmeKursu.UI.Formlar;
using YuzmeKursu.UI.Yardimcilar;

namespace YuzmeKursu.UI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10f);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            try
            {
                Ayarlar.Yukle();
                // Veritabanı kullanıcının kendi klasöründe tutulur (Program Files'a yazılamaz)
                Directory.CreateDirectory(Ayarlar.VeriKlasoru);
                var veritabaniYolu = Path.Combine(Ayarlar.VeriKlasoru, "yuzmekursu.db");
                var servisler = UygulamaServisleri.Olustur(veritabaniYolu);
                Application.Run(new AnaForm(servisler));
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Uygulama başlatılamadı:\n\n" + ex.Message,
                    "Başlatma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
