using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using MVCdemo1.Entities;

namespace MVCdemo1.Context.Configrations
{
    public class TrainerConfigration: GymUserConfigrations<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(X => X.CreatedAt)
                .HasColumnName("HireDate")
                .HasDefaultValueSql("Getdate()");
            base.Configure(builder); //apply congigration of gymuser (as a parent)
        }
    }
}
