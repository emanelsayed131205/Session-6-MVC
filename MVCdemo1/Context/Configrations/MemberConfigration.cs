using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVCdemo1.Entities;

namespace MVCdemo1.Context.Configrations
{
    public class MemberConfigration : GymUserConfigrations<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(X => X.CreatedAt)
                .HasColumnName("JoinDate")
                .HasDefaultValueSql("Getdate()");
            base.Configure(builder); //apply congigration of gymuser (as a parent)
        }
    }
}
