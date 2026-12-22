using ClinicMangementSystem.Entities;
using System.Linq.Expressions;

namespace ClinicMangementSystem.Repositories.Interfaces
{
    public interface IGenericRepository<Tentity,TKey> where Tentity:BaseEntity<TKey>
    {
        Task<IEnumerable<Tentity>> GetALLAsync(CancellationToken ct=default);
        Task <Tentity?> GetByIdAsync(TKey Id,CancellationToken ct = default);
        Task<int> AddAsync(Tentity entity, CancellationToken ct = default);
        Task<int> UpdateAsync(Tentity entity, CancellationToken ct = default);
        Task<int> DeleteAsync(Tentity entity, CancellationToken ct = default);
        Task <bool>AnyAsync(Expression<Func<Tentity,bool>>predicate,CancellationToken ct = default);



    }
}
