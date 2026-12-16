namespace YuzmeKursu.Business.Exceptions
{
    /// <summary>
    /// Bir iş kuralı ihlal edildiğinde fırlatılır (ör. kontenjan dolu).
    /// Arayüz bu istisnayı yakalayıp mesajını kullanıcıya uyarı olarak gösterir.
    /// </summary>
    public class IsKuraliException : Exception
    {
        public IsKuraliException(string mesaj) : base(mesaj)
        {
        }
    }
}
