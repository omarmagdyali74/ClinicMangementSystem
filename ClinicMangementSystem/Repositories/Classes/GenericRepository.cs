using ClinicMangementSystem.Context;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicMangementSystem.Repositories.Classes
{
    public class GenericRepository<Tentity, TKey>(ClinicDbContext dbContext) : IGenericRepository<Tentity, TKey> where Tentity : BaseEntity<TKey>
    {
        public async Task<IEnumerable<Tentity>> GetALLAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<Tentity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<Tentity?> GetByIdAsync(TKey Id, CancellationToken ct = default)
        {
            return await dbContext.Set<Tentity>().FindAsync(Id, ct);
        }

        public async Task<int> AddAsync(Tentity entity, CancellationToken ct = default)
        {

            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(Tentity entity, CancellationToken ct = default)
        {
            dbContext.Update(entity);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Tentity entity, CancellationToken ct = default)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Tentity, bool>> predicate, CancellationToken ct = default)
        {
            return await dbContext.Set<Tentity>().AnyAsync(predicate, ct);
        }
    }
}
