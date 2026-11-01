using Domain.Flights;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class FlightsConfiguration : IEntityTypeConfiguration<Flight>
    {
        public void Configure(EntityTypeBuilder<Flight> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasConversion(x => x.Value, x => new FlightId(x));

            builder.Property(x => x.FlightNumber)
                .HasColumnType("varchar(10)")
                .IsRequired();

            builder.HasIndex(x => x.FlightNumber)
                .IsUnique();

            builder.Property(x => x.Destination)
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(x => x.DepartureTime)
                .HasConversion(new DateTimeUtcConverter())
                .IsRequired();

            builder.Property(x => x.SeatsCount)
                .HasColumnType("integer")
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .HasConversion(new DateTimeUtcConverter())
                .HasDefaultValueSql("timezone('utc', now())")
                .IsRequired();
        }
    }
}