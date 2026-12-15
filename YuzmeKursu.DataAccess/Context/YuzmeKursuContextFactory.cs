using Microsoft.EntityFrameworkCore;

namespace YuzmeKursu.DataAccess.Context
{
    /// <summary>
    /// Her işlem için yeni bir DbContext üretir.
    /// WinForms uygulamalarında uzun ömürlü tek bir context yerine
    /// kısa ömürlü context kullanmak önerilen yaklaşımdır.
    /// </summary>
    public class YuzmeKursuContextFactory
    {
        private readonly DbContextOptions<YuzmeKursuContext> _options;

        public YuzmeKursuContextFactory(string baglantiDizesi)
        {
            if (string.IsNullOrWhiteSpace(baglantiDizesi))
                throw new ArgumentException("Bağlantı dizesi boş olamaz.", nameof(baglantiDizesi));

            _options = new DbContextOptionsBuilder<YuzmeKursuContext>()
                .UseSqlite(baglantiDizesi)
                .Options;
        }

        public YuzmeKursuContext Olustur() => new YuzmeKursuContext(_options);

        /// <summary>
        /// Veritabanı dosyası yoksa tabloları ile birlikte oluşturur;
        /// istenirse boş veritabanına örnek veriler ekler.
        /// </summary>
        public void VeritabaniniHazirla(bool ornekVeriYukle = true)
        {
            using var context = Olustur();
            context.Database.EnsureCreated();

            if (ornekVeriYukle)
                Seed.OrnekVeriYukleyici.Yukle(context);
        }
    }
}
