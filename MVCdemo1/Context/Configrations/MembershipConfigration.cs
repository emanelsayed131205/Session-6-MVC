using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVCdemo1.Entities;

namespace MVCdemo1.Context.Configrations
{
    public class MembershipConfigration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(X => X.CreatedAt)
               .HasDefaultValueSql("Getdate()");
            builder.HasKey(E => E.Id);
        }
    }
}
