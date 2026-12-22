using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVCdemo1.Entities;

namespace MVCdemo1.Context.Configrations
{
    public class SessionConfigration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(X => X.CreatedAt)
                .HasDefaultValueSql("Getdate()");
            builder.HasOne(X => X.Trainer)
                .WithMany(X => X.Sessions)
                .OnDelete(DeleteBehavior.Restrict)
                .HasForeignKey(X => X.TrainerId);
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("SessionCapacityCheck", "Capacity between 1 and 25");
                T.HasCheckConstraint("SessionEndDateAfterStartDate", "EndDate > StartDate");

            });


        }
    }
}
