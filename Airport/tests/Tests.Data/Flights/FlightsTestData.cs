using Domain.Flights;
using Domain.Planes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.Data.Flights
{
    public static class FlightsTestData
    {
        public static Flight FirstTestFlight(PlaneId planeId)
        {
            return Flight.New(
                FlightId.New(),
                "SU101",
                "Kyiv",
                "London",
                "First test flight",
                new DateTime(2027, 1, 10, 8, 0, 0, DateTimeKind.Utc),
                new DateTime(2027, 1, 10, 11, 0, 0, DateTimeKind.Utc),
                FlightStatus.Scheduled,
                planeId,
                new FlightAttributes("A1", "T1", "B1", 0,
                    new DateTime(2027, 1, 10, 7, 30, 0, DateTimeKind.Utc)));
        }

        public static Flight SecondTestFlight(PlaneId planeId)
        {
            return Flight.New(
                FlightId.New(),
                "SU202",
                "Lviv",
                "Warsaw",
                "Second test flight",
                new DateTime(2027, 2, 15, 12, 0, 0, DateTimeKind.Utc),
                new DateTime(2027, 2, 15, 14, 0, 0, DateTimeKind.Utc),
                FlightStatus.Scheduled,
                planeId,
                new FlightAttributes("A2", "T2", "B2", 10,
                    new DateTime(2027, 2, 15, 11, 30, 0, DateTimeKind.Utc)));
        }

        public static Flight ThirdTestFlight(PlaneId planeId)
        {
            return Flight.New(
                FlightId.New(),
                "SU303",
                "Odesa",
                "Paris",
                "Third test flight",
                new DateTime(2027, 3, 20, 16, 0, 0, DateTimeKind.Utc),
                new DateTime(2027, 3, 20, 19, 0, 0, DateTimeKind.Utc),
                FlightStatus.Delayed,
                planeId,
                new FlightAttributes("C3", "T3", "B3", 45,
                    new DateTime(2027, 3, 20, 15, 30, 0, DateTimeKind.Utc)));
        }
    }
}
