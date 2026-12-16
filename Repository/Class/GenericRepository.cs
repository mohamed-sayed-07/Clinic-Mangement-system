using Clinic_Mangement_system.Contexts;
using Clinic_Mangement_system.Entities;
using Clinic_Mangement_system.Repository.Contract;
using Microsoft.EntityFrameworkCore;

namespace Clinic_Mangement_system.Repository.Class
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly ClinicDbContext _clinicDbContext;

        public GenericRepository(ClinicDbContext clinicDbContext) 
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
          return await  _clinicDbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }
        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        {
            return await _clinicDbContext.Set<TEntity>().FindAsync(id, ct);
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _clinicDbContext.Add(entity);
            return await SaveAsync(ct);
        }
        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _clinicDbContext.Update(entity);
            return await SaveAsync(ct);
        }
        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _clinicDbContext.Remove(entity);
            return await SaveAsync(ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct=default!)
        {
            try
            {
               return   await  _clinicDbContext.SaveChangesAsync();
            }
            catch(Exception ex) 
            { 
            Console.WriteLine(ex.Message);
                return 0;
            }
        }
            
    }
}
