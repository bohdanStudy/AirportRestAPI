using Domain.Flights;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class FlightAttachmentsConfiguration : IEntityTypeConfiguration<FlightAttachment>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<FlightAttachment> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasConversion(x => x.Value, x => new FlightAttachmentId(x));

            builder.Property(x => x.FlightId).HasConversion(x => x.Value, x => new FlightId(x)).IsRequired();

            builder.Property(x => x.OriginalName)
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Ignore(x => x.FilePath);

            builder.HasOne<Flight>()
                .WithMany(f => f.Attachments)
                .HasForeignKey(x => x.FlightId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.CreatedAt)
                .HasConversion(new DateTimeUtcConverter())
                .HasDefaultValueSql("timezone('utc', now())")
                .IsRequired();
        }
    }
}
