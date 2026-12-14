using Microsoft.EntityFrameworkCore;
using YuzmeKursu.Entities.Concrete;

namespace YuzmeKursu.DataAccess.Context
{
    /// <summary>
    /// Uygulamanın Entity Framework Core veritabanı bağlamı.
    /// Tablolar ve aralarındaki ilişkiler burada tanımlanır.
    /// </summary>
    public class YuzmeKursuContext : DbContext
    {
        public YuzmeKursuContext(DbContextOptions<YuzmeKursuContext> options) : base(options)
        {
        }

        public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
        public DbSet<Antrenor> Antrenorler => Set<Antrenor>();
        public DbSet<Havuz> Havuzlar => Set<Havuz>();
        public DbSet<KursGrubu> KursGruplari => Set<KursGrubu>();
        public DbSet<Kayit> Kayitlar => Set<Kayit>();
        public DbSet<Yoklama> Yoklamalar => Set<Yoklama>();
        public DbSet<Odeme> Odemeler => Set<Odeme>();
        public DbSet<GelisimDegerlendirmesi> GelisimDegerlendirmeleri => Set<GelisimDegerlendirmesi>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Öğrenci ----
            modelBuilder.Entity<Ogrenci>(e =>
            {
                e.ToTable("Ogrenciler");
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Soyad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Telefon).HasMaxLength(11);
                e.Property(x => x.Eposta).HasMaxLength(100);
                e.Property(x => x.VeliAdSoyad).HasMaxLength(100);
                e.Property(x => x.VeliTelefon).HasMaxLength(11);
                e.Property(x => x.SaglikNotu).HasMaxLength(500);
            });

            // ---- Antrenör ----
            modelBuilder.Entity<Antrenor>(e =>
            {
                e.ToTable("Antrenorler");
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Soyad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Telefon).HasMaxLength(11);
                e.Property(x => x.Eposta).HasMaxLength(100);
                e.Property(x => x.UzmanlikAlani).HasMaxLength(100);
                e.Property(x => x.LisansNo).HasMaxLength(30);
            });

            // ---- Havuz ----
            modelBuilder.Entity<Havuz>(e =>
            {
                e.ToTable("Havuzlar");
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.HasIndex(x => x.Ad).IsUnique();
            });

            // ---- Kurs Grubu: Antrenör (1-N), Havuz (1-N) ----
            modelBuilder.Entity<KursGrubu>(e =>
            {
                e.ToTable("KursGruplari");
                e.Property(x => x.Ad).HasMaxLength(80).IsRequired();

                e.HasOne(x => x.Antrenor)
                 .WithMany(a => a.Gruplar)
                 .HasForeignKey(x => x.AntrenorId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Havuz)
                 .WithMany(h => h.Gruplar)
                 .HasForeignKey(x => x.HavuzId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---- Kayıt: Öğrenci <-> Kurs Grubu (N-N ara tablo) ----
            modelBuilder.Entity<Kayit>(e =>
            {
                e.ToTable("Kayitlar");

                e.HasOne(x => x.Ogrenci)
                 .WithMany(o => o.Kayitlar)
                 .HasForeignKey(x => x.OgrenciId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.KursGrubu)
                 .WithMany(g => g.Kayitlar)
                 .HasForeignKey(x => x.KursGrubuId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---- Yoklama: Kayıt (1-N) ----
            modelBuilder.Entity<Yoklama>(e =>
            {
                e.ToTable("Yoklamalar");
                e.Property(x => x.Aciklama).HasMaxLength(250);

                e.HasOne(x => x.Kayit)
                 .WithMany(k => k.Yoklamalar)
                 .HasForeignKey(x => x.KayitId)
                 .OnDelete(DeleteBehavior.Cascade);

                // Aynı kayıt için aynı güne iki yoklama girilemez
                e.HasIndex(x => new { x.KayitId, x.DersTarihi }).IsUnique();
            });

            // ---- Ödeme: Kayıt (1-N) ----
            modelBuilder.Entity<Odeme>(e =>
            {
                e.ToTable("Odemeler");
                e.Property(x => x.DonemAciklamasi).HasMaxLength(100);

                e.HasOne(x => x.Kayit)
                 .WithMany(k => k.Odemeler)
                 .HasForeignKey(x => x.KayitId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---- Gelişim Değerlendirmesi: Öğrenci (1-N), Antrenör (1-N) ----
            modelBuilder.Entity<GelisimDegerlendirmesi>(e =>
            {
                e.ToTable("GelisimDegerlendirmeleri");
                e.Property(x => x.AntrenorNotu).HasMaxLength(1000);
                e.Property(x => x.YapayZekaYorumu).HasMaxLength(4000);

                e.HasOne(x => x.Ogrenci)
                 .WithMany(o => o.Degerlendirmeler)
                 .HasForeignKey(x => x.OgrenciId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Antrenor)
                 .WithMany()
                 .HasForeignKey(x => x.AntrenorId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
