using Clinic_Mangement_system.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_Mangement_system.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctors>
    {
        public void Configure(EntityTypeBuilder<Doctors> builder)
        {
            builder.Property(c => c.FullName).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(c => c.Phone).IsUnique();
            builder.Property(c => c.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(c => c.Email).IsUnique();
            builder.Property(d => d.title)
            .HasConversion<string>()
            .HasMaxLength(20);
            builder.HasOne(ms => ms.clinic)
                .WithMany(ms => ms.Doctors)
                .HasForeignKey(ms => ms.ClinicId).
                OnDelete(DeleteBehavior.Restrict);

        }
    }
}
