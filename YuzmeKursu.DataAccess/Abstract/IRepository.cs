using System.Linq.Expressions;
using YuzmeKursu.Entities.Abstract;

namespace YuzmeKursu.DataAccess.Abstract
{
    /// <summary>
    /// Tüm tablolar için ortak CRUD sözleşmesi (generic arayüz).
    /// T yalnızca IEntity'yi uygulayan bir sınıf olabilir.
    /// </summary>
    public interface IRepository<T> where T : class, IEntity
    {
        List<T> GetirHepsi(Expression<Func<T, bool>>? filtre = null,
                           params Expression<Func<T, object>>[] dahilEt);

        T? GetirId(int id, params Expression<Func<T, object>>[] dahilEt);

        bool VarMi(Expression<Func<T, bool>> filtre);

        int Say(Expression<Func<T, bool>>? filtre = null);

        T Ekle(T varlik);

        void Guncelle(T varlik);

        void Sil(int id);
    }
}
