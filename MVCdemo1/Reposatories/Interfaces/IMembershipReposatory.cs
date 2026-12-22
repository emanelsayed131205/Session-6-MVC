using MVCdemo1.Entities;
using System.Linq.Expressions;

namespace MVCdemo1.Reposatories.Interfaces
{
    public interface IMembershipReposatory
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default);
    }
}
