using Domain.Pilots;
using Domain.Planes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Flights
{
    public class Flight
    {
        public FlightId Id { get; }
        public string FlightNumber { get; private set; }
        public string Origin { get; private set; }
        public string Destination { get; private set; }
        public string? Description { get; private set; }
        public DateTime DepartureTime { get; private set; }
        public DateTime ArrivalTime { get; private set; }
        public FlightStatus Status { get; private set; }

        public PlaneId PlaneId { get; private set; }
        public FlightAttributes Attributes { get; private set; } = FlightAttributes.Empty();

        private readonly List<FlightPilot> _pilots = [];
        public IReadOnlyCollection<FlightPilot> Pilots => _pilots;
        private readonly List<FlightAttachment> _attachments = [];
        public IReadOnlyCollection<FlightAttachment> Attachments => _attachments;

        public DateTime? UpdatedAt { get; private set; }
        public DateTime CreatedAt { get; }

        private Flight(
            FlightId id, string flightNumber, string origin, string destination,
            string? description, DateTime departureTime, DateTime arrivalTime,
            FlightStatus status, PlaneId planeId,
            DateTime? updatedAt, DateTime createdAt)
        {
            Id = id;
            FlightNumber = flightNumber;
            Origin = origin;
            Destination = destination;
            Description = description;
            DepartureTime = departureTime;
            ArrivalTime = arrivalTime;
            Status = status;
            PlaneId = planeId;
            UpdatedAt = updatedAt;
            CreatedAt = createdAt;
        }

        public static Flight New(
            FlightId id,
            string flightNumber,
            string origin, string
            destination,
            string? description,
            DateTime departureTime,
            DateTime arrivalTime,
            FlightStatus status,
            PlaneId planeId,
            FlightAttributes attributes) => new(id, flightNumber, origin, destination,
                description, ToUtc(departureTime), ToUtc(arrivalTime), status,
                planeId, null, DateTime.UtcNow)
            {
                Attributes = Normalize(attributes)
            };

        public void UpdateDetails(
            string flightNumber, string origin, string destination,
            string? description, DateTime departureTime, DateTime arrivalTime,
            FlightStatus status, PlaneId planeId, FlightAttributes attributes)
        {
            FlightNumber = flightNumber;
            Origin = origin;
            Destination = destination;
            Description = description;
            DepartureTime = ToUtc(departureTime);
            ArrivalTime = ToUtc(arrivalTime);
            Status = status;
            PlaneId = planeId;
            Attributes = Normalize(attributes);
            UpdatedAt = DateTime.UtcNow;
        }

        private static FlightAttributes Normalize(FlightAttributes attributes)
        {
            if (attributes.BoardingTime == null)
            {
                return attributes;
            }

            var boardingTime = ToUtc(attributes.BoardingTime.Value);

            return new FlightAttributes(
                attributes.Gate,
                attributes.Terminal,
                attributes.BaggageBelt,
                attributes.DelayMinutes,
                boardingTime);
        }

        private static DateTime ToUtc(DateTime value)
            => value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
                : value.ToUniversalTime();

        public void SetPilots(IEnumerable<PilotId> pilotIds)
        {
            var target = pilotIds.Distinct().ToList();

            _pilots.RemoveAll(p => !target.Contains(p.PilotId));

            foreach (var pilotId in target)
            {
                var alreadyLinked = _pilots.Any(p => p.PilotId == pilotId);
                if (!alreadyLinked)
                {
                    _pilots.Add(FlightPilot.New(Id, pilotId));
                }
            }
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddAttachment(FlightAttachment attachment)
        {
            _attachments.Add(attachment);
        }
    }
}
