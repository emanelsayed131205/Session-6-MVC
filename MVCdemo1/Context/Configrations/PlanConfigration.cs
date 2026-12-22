using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVCdemo1.Entities;

namespace MVCdemo1.Context.Configrations
{
    public class PlanConfigration : IEntityTypeConfiguration<Plan>
    {

        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Price)
                .HasColumnType("decimal(10,2)");
            builder.Property(X => X.CreatedAt)
                .HasDefaultValueSql("Getdate()");
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("PlanDurationCheck", "DurationDays between 1 and 365");
                

            });
        }
    }
}
