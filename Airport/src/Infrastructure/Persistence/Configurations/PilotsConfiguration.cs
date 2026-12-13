using Domain.Pilots;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class PilotsConfiguration : IEntityTypeConfiguration<Pilot>
    {
        public void Configure(EntityTypeBuilder<Pilot> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasConversion(x => x.Value, x => new PilotId(x));
            builder.Property(x => x.Name)
                .HasColumnType("varchar(255)")
                .IsRequired();
            builder.HasIndex(x => x.LicenseNumber).IsUnique();
            builder.Property(x => x.LicenseNumber)
                .HasColumnType("varchar(20)")
                .IsRequired();
            builder.Property(x => x.UpdatedAt)
                .HasConversion(new DateTimeUtcConverter());
            builder.Property(x => x.CreatedAt)
                .HasConversion(new DateTimeUtcConverter())
                .HasDefaultValueSql("timezone('utc', now())")
                .IsRequired();
        }
    }
}
