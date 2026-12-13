namespace YuzmeKursu.Entities.Abstract
{
    /// <summary>
    /// Tüm varlıkların ortak alanlarını taşıyan soyut temel sınıf.
    /// </summary>
    public abstract class BaseEntity : IEntity
    {
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public bool AktifMi { get; set; } = true;
    }
}
