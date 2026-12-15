namespace YuzmeKursu.DataAccess.Exceptions
{
    /// <summary>
    /// Veritabanı işlemlerinde oluşan teknik hataları, kullanıcıya gösterilebilecek
    /// anlaşılır bir mesajla sarmalayan özel istisna sınıfı.
    /// </summary>
    public class VeriErisimException : Exception
    {
        public VeriErisimException(string mesaj) : base(mesaj)
        {
        }

        public VeriErisimException(string mesaj, Exception icHata) : base(mesaj, icHata)
        {
        }
    }
}
