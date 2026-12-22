using Microsoft.EntityFrameworkCore;
using MVCdemo1.Context;
using MVCdemo1.Entities;
using MVCdemo1.Reposatories.Interfaces;
using System.Linq.Expressions;

namespace MVCdemo1.Reposatories.Classes
{
    public class MembershipReposatory : IMembershipReposatory
    {
        private readonly GymDbContext dbContext;

        public MembershipReposatory(GymDbContext dbContext) //DI container 
        {
            this.dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Membership.AnyAsync(expression, ct);
        }
    }
}
