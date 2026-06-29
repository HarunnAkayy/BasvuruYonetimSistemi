using BasvuruYonetimSistemi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BasvuruYonetimSistemi.Infrastructure.Persistence.Configurations;

public class SupportApplicationConfiguration : IEntityTypeConfiguration<SupportApplication>
{
    public void Configure(EntityTypeBuilder<SupportApplication> builder)
    {
        builder.ToTable("Applications");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ApplicationNumber).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.ApplicationNumber).IsUnique();
        builder.Property(x => x.Description).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.SupportType).HasConversion<int>().IsRequired();
        builder.Property(x => x.Status).HasConversion<int>().IsRequired();
        builder.Property(x => x.CreatedDate).IsRequired();

        builder.HasIndex(x => new { x.CitizenId, x.SupportType, x.CreatedDate });

        builder.HasOne(x => x.Citizen)
            .WithMany(x => x.Applications)
            .HasForeignKey(x => x.CitizenId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AssignedPersonnel)
            .WithMany(x => x.AssignedApplications)
            .HasForeignKey(x => x.AssignedPersonnelId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
