using Domain.Flights;
using Domain.Planes;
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

            builder.Property(x => x.PlaneId)
                .HasConversion(x => x.Value, x => new PlaneId(x))
                .IsRequired();

            builder.HasIndex(x => x.FlightNumber).IsUnique();
            builder.Property(x => x.FlightNumber)
                .HasColumnType("varchar(10)")
                .IsRequired();

            builder.Property(x => x.Origin)
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(x => x.Destination)
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnType("varchar(500)")
                .IsRequired(false);

            builder.Property(x => x.DepartureTime)
                .HasConversion(new DateTimeUtcConverter())
                .IsRequired();

            builder.Property(x => x.ArrivalTime)
                .HasConversion(new DateTimeUtcConverter())
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion(x => x.Value, x => FlightStatus.From(x))
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.OwnsOne(x => x.Attributes, b => b.ToJson("attributes"));

            builder.HasOne<Plane>().WithMany().HasForeignKey(x => x.PlaneId).OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.UpdatedAt)
                .HasConversion(new DateTimeUtcConverter());

            builder.Property(x => x.CreatedAt)
                .HasConversion(new DateTimeUtcConverter())
                .HasDefaultValueSql("timezone('utc', now())")
                .IsRequired();
        }
    }
}