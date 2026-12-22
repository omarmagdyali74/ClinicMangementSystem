using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicMangementSystem.Configrations
{
    public class PatientConfigurations : IEntityTypeConfiguration<Patient>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Patient> builder)
        {
            builder.Property(p=>p.FullName).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(p => p.Phone).IsUnique();
            builder.Property(p => p.Email).HasMaxLength(100);
            builder.ToTable(p =>
            {
                p.HasCheckConstraint("CK_Email", "Email LIKE '_%@_%._%'");

            });
            builder.Property(p => p.DateOfBirth).IsRequired();
            builder.Property(p => p.Gender).HasConversion<String>().IsRequired();


        }
    }
}
