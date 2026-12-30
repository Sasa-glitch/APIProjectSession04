using Assignment04.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment04.Configurations
{
    public class PatientConfigurations : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(x => x.Gender).HasConversion<string>().HasMaxLength(10);

            builder.Property(x => x.FullName).HasMaxLength(100);

            builder.Property(x => x.Phone).HasMaxLength(20);
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.Property(x => x.Email).HasMaxLength(100);

        }
    }
}
