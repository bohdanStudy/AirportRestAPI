using Domain.Pilots;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Flights
{
    public class FlightPilot
    {
        public FlightId FlightId { get; }
        public PilotId PilotId { get; }

        public Pilot? Pilot { get; } = null;

        private FlightPilot(FlightId flightId, PilotId pilotId)
        {
            FlightId = flightId;
            PilotId = pilotId;
        }

        public static FlightPilot New(FlightId flightId, PilotId pilotId) => new(flightId, pilotId);
    }
}
