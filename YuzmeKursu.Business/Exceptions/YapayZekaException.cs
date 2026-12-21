namespace YuzmeKursu.Business.Exceptions
{
    /// <summary>Yapay zekâ servisine ulaşılamadığında veya cevap anlaşılamadığında fırlatılır.</summary>
    public class YapayZekaException : Exception
    {
        public YapayZekaException(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
        {
        }
    }
}
