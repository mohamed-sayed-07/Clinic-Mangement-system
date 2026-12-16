using Clinic_Mangement_system.Entities;

namespace Clinic_Mangement_system.Repository.Contract
{
    public interface IGenericRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct=default);
        Task<TEntity?> GetByIdAsync(TKey id,CancellationToken ct=default);
        Task<int> AddAsync(TEntity entity,CancellationToken ct=default);
        Task<int> UpdateAsync(TEntity entity,CancellationToken ct=default);
        Task<int> DeleteAsync(TEntity entity,CancellationToken ct=default);
       
    }
}
