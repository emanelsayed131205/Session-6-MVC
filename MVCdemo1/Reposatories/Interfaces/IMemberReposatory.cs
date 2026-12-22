using MVCdemo1.Entities;

namespace MVCdemo1.Reposatories.Interfaces
{
    public interface IMemberReposatory
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        
    }
}
