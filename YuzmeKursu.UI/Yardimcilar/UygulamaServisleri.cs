using YuzmeKursu.Business.Abstract;
using YuzmeKursu.Business.Concrete;
using YuzmeKursu.DataAccess.Concrete;
using YuzmeKursu.DataAccess.Context;
using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.UI.Yardimcilar
{
    /// <summary>
    /// Uygulamanın tüm servislerini tek noktada oluşturur (composition root).
    /// Formlar repository'lere değil, yalnızca servis arayüzlerine bağımlıdır.
    /// </summary>
    public class UygulamaServisleri
    {
        public IOgrenciServis Ogrenci { get; }
        public IAntrenorServis Antrenor { get; }
        public IKursGrubuServis KursGrubu { get; }
        public IKayitServis Kayit { get; }

        private UygulamaServisleri(IOgrenciServis ogrenci, IAntrenorServis antrenor,
                                   IKursGrubuServis kursGrubu, IKayitServis kayit)
        {
            Ogrenci = ogrenci;
            Antrenor = antrenor;
            KursGrubu = kursGrubu;
            Kayit = kayit;
        }

        public static UygulamaServisleri Olustur(string veritabaniYolu)
        {
            var factory = new YuzmeKursuContextFactory($"Data Source={veritabaniYolu}");
            factory.VeritabaniniHazirla();

            var ogrenciRepo = new EfRepository<Ogrenci>(factory);
            var antrenorRepo = new EfRepository<Antrenor>(factory);
            var grupRepo = new EfRepository<KursGrubu>(factory);
            var kayitRepo = new EfRepository<Kayit>(factory);
            var havuzRepo = new EfRepository<Havuz>(factory);

            return new UygulamaServisleri(
                new OgrenciServis(ogrenciRepo),
                new AntrenorServis(antrenorRepo, grupRepo),
                new KursGrubuServis(grupRepo, kayitRepo, havuzRepo),
                new KayitServis(kayitRepo, grupRepo, ogrenciRepo));
        }
    }
}
