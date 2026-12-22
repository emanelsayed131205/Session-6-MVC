using MVCdemo1.Entities;

namespace MVCdemo1.Reposatories.Interfaces
{
    public interface IplanReposatory
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct=default); //cancellationtoken here will cancel any working operation after the request terminated
        Task<Plan?> GetByIdAsync(int id , CancellationToken ct=default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
