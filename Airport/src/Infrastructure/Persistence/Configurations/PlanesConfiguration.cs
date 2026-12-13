using Domain.Planes;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class PlanesConfiguration : IEntityTypeConfiguration<Plane>
    {
        public void Configure(EntityTypeBuilder<Plane> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasConversion(x => x.Value, x => new PlaneId(x));

            builder.Property(x => x.Model)
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.HasIndex(x => x.RegistrationNumber).IsUnique();
            builder.Property(x => x.RegistrationNumber)
                .HasColumnType("varchar(20)")
                .IsRequired();

            builder.Property(x => x.YearOfManufacture)
                .HasColumnType("integer")
                .IsRequired();

            builder.Property(x => x.Capacity)
                .HasColumnType("integer")
                .IsRequired();

            builder.Property(x => x.Brand)
                .HasColumnType("varchar(255)")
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
