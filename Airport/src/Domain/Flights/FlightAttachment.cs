using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Flights
{
    public class FlightAttachment
    {
        public FlightAttachmentId Id { get; }
        public string OriginalName { get; }
        public FlightId FlightId { get; }
        public string FilePath => $"{FlightId}/{Id}{Path.GetExtension(OriginalName)}";
        public DateTime CreatedAt { get; }

        private FlightAttachment(FlightAttachmentId id, string originalName, FlightId flightId, DateTime createdAt)
        {
            Id = id;
            OriginalName = originalName;
            FlightId = flightId;
            CreatedAt = createdAt;
        }

        public static FlightAttachment New(FlightAttachmentId id, string originalName, FlightId flightId)
            => new(id, originalName, flightId, DateTime.UtcNow);
    }
}
