using Assignment04.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment04.Configurations
{
    public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(x => x.id);

            builder.HasOne(x => x.Clinic)
               .WithMany(x => x.ClinicDoctors)
               .HasForeignKey(x => x.ClinicId)
               .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.Email).HasMaxLength(100);

           
            builder.Property(x => x.FullName).HasMaxLength(100);
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.Property(x => x.Title).HasConversion<string>();
            builder.Property(x => x.Title).HasMaxLength(20);
                
        }
    }
}
