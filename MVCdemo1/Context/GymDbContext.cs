using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVCdemo1.Entities;
using System.Reflection;

namespace MVCdemo1.Context
{
    public class GymDbContext:DbContext
    {
        
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=. ;Database=GymSystem;Trusted_Connection=true;TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder) //api
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


        }
        #region DBSets
        public DbSet<Member> Members { get; set; }
        public DbSet<Membership> Membership { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Session { get; set; }




        #endregion
    }
}
