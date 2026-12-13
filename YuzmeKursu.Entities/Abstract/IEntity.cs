namespace YuzmeKursu.Entities.Abstract
{
    /// <summary>
    /// Veritabanında saklanan tüm varlıkların uyduğu sözleşme.
    /// Generic repository bu arayüzü kısıt olarak kullanacak (where T : class, IEntity).
    /// </summary>
    public interface IEntity
    {
        int Id { get; set; }
    }
}
