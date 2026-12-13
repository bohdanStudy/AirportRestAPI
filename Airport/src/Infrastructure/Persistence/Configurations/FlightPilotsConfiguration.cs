using Domain.Flights;
using Domain.Pilots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class FlightPilotsConfiguration : IEntityTypeConfiguration<FlightPilot>
    {
        public void Configure(EntityTypeBuilder<FlightPilot> builder)
        {
            builder.HasKey(x => new { x.FlightId, x.PilotId });

            builder.Property(x => x.FlightId).HasConversion(x => x.Value, x => new FlightId(x));

            builder.HasOne<Flight>()
                .WithMany(f => f.Pilots)
                .HasForeignKey(x => x.FlightId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_flight_pilots_flights_flight_id");

            builder.Property(x => x.PilotId).HasConversion(x => x.Value, x => new PilotId(x));

            builder.HasOne(x => x.Pilot)
                .WithMany()
                .HasForeignKey(x => x.PilotId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_flight_pilots_pilots_pilot_id");
        }
    }
}
