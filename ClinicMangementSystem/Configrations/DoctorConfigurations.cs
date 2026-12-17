using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicMangementSystem.Configrations
{
    public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {

            builder.Property(d => d.FullName).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Phone).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Email).IsRequired().HasMaxLength(100);
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("CK_Email", "Email LIKE '_%@_%._%'");

            });
            builder.HasIndex(d => d.Email).IsUnique();
            builder.HasIndex(d => d.Phone).IsUnique();
            builder.Property(d=>d.title).HasConversion<string>().HasMaxLength(20);


            builder.HasOne(d => d.clinic).WithMany(c => c.Doctors).HasForeignKey(d => d.ClinicId);

        }
    }
}
