using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using YuzmeKursu.DataAccess.Abstract;
using YuzmeKursu.DataAccess.Context;
using YuzmeKursu.DataAccess.Exceptions;
using YuzmeKursu.Entities.Abstract;

namespace YuzmeKursu.DataAccess.Concrete
{
    /// <summary>
    /// IRepository arayüzünün Entity Framework Core ile yazılmış genel (generic) uygulaması.
    /// Her işlem kendi kısa ömürlü DbContext'ini açar ve kapatır.
    /// </summary>
    public class EfRepository<T> : IRepository<T> where T : class, IEntity
    {
        protected readonly YuzmeKursuContextFactory ContextFactory;

        public EfRepository(YuzmeKursuContextFactory contextFactory)
        {
            ContextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public virtual List<T> GetirHepsi(Expression<Func<T, bool>>? filtre = null,
                                          params Expression<Func<T, object>>[] dahilEt)
        {
            using var context = ContextFactory.Olustur();
            IQueryable<T> sorgu = context.Set<T>().AsNoTracking();

            foreach (var ifade in dahilEt)
                sorgu = sorgu.Include(ifade);

            if (filtre != null)
                sorgu = sorgu.Where(filtre);

            return sorgu.ToList();
        }

        public virtual T? GetirId(int id, params Expression<Func<T, object>>[] dahilEt)
        {
            using var context = ContextFactory.Olustur();
            IQueryable<T> sorgu = context.Set<T>().AsNoTracking();

            foreach (var ifade in dahilEt)
                sorgu = sorgu.Include(ifade);

            return sorgu.FirstOrDefault(x => x.Id == id);
        }

        public virtual bool VarMi(Expression<Func<T, bool>> filtre)
        {
            using var context = ContextFactory.Olustur();
            return context.Set<T>().Any(filtre);
        }

        public virtual int Say(Expression<Func<T, bool>>? filtre = null)
        {
            using var context = ContextFactory.Olustur();
            return filtre == null ? context.Set<T>().Count() : context.Set<T>().Count(filtre);
        }

        public virtual T Ekle(T varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);
            using var context = ContextFactory.Olustur();
            context.Set<T>().Add(varlik);
            Kaydet(context, "Kayıt eklenemedi");
            return varlik;
        }

        public virtual void Guncelle(T varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);
            using var context = ContextFactory.Olustur();
            context.Set<T>().Update(varlik);
            Kaydet(context, "Kayıt güncellenemedi");
        }

        public virtual void Sil(int id)
        {
            using var context = ContextFactory.Olustur();
            var varlik = context.Set<T>().Find(id)
                ?? throw new VeriErisimException($"Silinecek kayıt bulunamadı (Id: {id}).");

            context.Set<T>().Remove(varlik);
            Kaydet(context, "Kayıt silinemedi. Bu kayda bağlı başka kayıtlar olabilir");
        }

        /// <summary>
        /// Değişiklikleri kaydeder; veritabanı hatalarını anlaşılır bir istisnaya çevirir.
        /// </summary>
        protected static void Kaydet(DbContext context, string hataMesaji)
        {
            try
            {
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw new VeriErisimException($"{hataMesaji}.", ex);
            }
        }
    }
}
