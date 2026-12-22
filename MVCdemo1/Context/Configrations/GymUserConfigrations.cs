using Microsoft.EntityFrameworkCore;
using MVCdemo1.Entities;

namespace MVCdemo1.Context.Configrations
{
    public class GymUserConfigrations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);
            builder.Property(X=>X.Phone)
                .HasColumnType("varchar")
                .HasMaxLength (11);
            builder.Property(X => X.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);
            builder.OwnsOne(X => X.Address, address =>
            {
                address.Property(a => a.Street).HasColumnName("Street");
                address.Property(a => a.Country).HasColumnName("Country");
                address.Property(a => a.BuildingNumber).HasColumnName("BuildingNumber");
            });
            builder.HasIndex(X => X.Email).IsUnique();
            builder.HasIndex(X => X.Phone).IsUnique();

            builder.ToTable(T =>
            {
                T.HasCheckConstraint("GymUser_EmailCheck", "Email like '%@%.com'");
                T.HasCheckConstraint("GymUser_PhoneCheck", "LEN (Phone)=11 AND (Phone like '010%' OR Phone like '011%' OR Phone like '012%' OR Phone like '015%')");


            });

        }
    }
}
