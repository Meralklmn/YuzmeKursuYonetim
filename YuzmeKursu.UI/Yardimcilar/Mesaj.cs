using DevExpress.XtraEditors;
using YuzmeKursu.Business.Exceptions;
using YuzmeKursu.DataAccess.Exceptions;

namespace YuzmeKursu.UI.Yardimcilar
{
    /// <summary>
    /// Kullanıcıya gösterilen mesajlar ve hata yakalama için ortak yardımcı.
    /// </summary>
    public static class Mesaj
    {
        public static void Bilgi(IWin32Window? sahip, string metin) =>
            XtraMessageBox.Show(sahip, metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Uyari(IWin32Window? sahip, string metin) =>
            XtraMessageBox.Show(sahip, metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Hata(IWin32Window? sahip, string metin) =>
            XtraMessageBox.Show(sahip, metin, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Onay(IWin32Window? sahip, string metin) =>
            XtraMessageBox.Show(sahip, metin, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>
        /// Bir işlemi çalıştırır; iş kuralı, doğrulama ve veritabanı hatalarını
        /// türüne göre uygun mesajla kullanıcıya gösterir.
        /// </summary>
        public static bool Dene(IWin32Window? sahip, Action islem)
        {
            try
            {
                islem();
                return true;
            }
            catch (IsKuraliException ex)
            {
                Uyari(sahip, ex.Message);
            }
            catch (ArgumentException ex)
            {
                Uyari(sahip, ex.Message);
            }
            catch (VeriErisimException ex)
            {
                Hata(sahip, ex.Message);
            }
            catch (Exception ex)
            {
                Hata(sahip, "Beklenmeyen bir hata oluştu:\n" + ex.Message);
            }
            return false;
        }
    }
}
