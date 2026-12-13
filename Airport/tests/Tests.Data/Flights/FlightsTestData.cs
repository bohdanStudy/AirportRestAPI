//using Domain.Flights;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Tests.Data.Flights
//{
//    public static class FlightsTestData
//    {
//        public static Flight FirstTestFlight() => Flight.New(
//            FlightId.New(),
//            "AB123",
//            "London",
//            new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc),
//            300,
//            FlightStatus.Scheduled
//        );

//        public static Flight SecondTestFlight() => Flight.New(
//            FlightId.New(),
//            "STRING",
//            "New York",
//            new DateTime(2026, 1, 4, 12, 0, 0, DateTimeKind.Utc),
//            250,
//            FlightStatus.Scheduled
//        );

//        public static Flight ThirdTestFlight() => Flight.New(
//            FlightId.New(),
//            "EF789",
//            "Paris",
//            new DateTime(2026, 1, 5, 12, 0, 0, DateTimeKind.Utc),
//            200,
//            FlightStatus.Scheduled
//        );

//        public static Flight InvalidFlight() => Flight.New(
//            FlightId.New(),
//            String.Empty,
//            String.Empty,
//            new DateTime(2026, 1, 6, 12, 0, 0, DateTimeKind.Utc),
//            -1,
//            FlightStatus.Scheduled
//        );

//        public static Flight FlightToDelate() => Flight.New(
//            FlightId.New(),
//            "GH012",
//            "Tokyo",
//            new DateTime(2026, 1, 7, 12, 0, 0, DateTimeKind.Utc),
//            150,
//            FlightStatus.Scheduled
//        );

//        public static Flight FlightToSearch() => Flight.New(
//            FlightId.New(),
//            "IJ345",
//            "Berlin",
//            new DateTime(2026, 1, 8, 12, 0, 0, DateTimeKind.Utc),
//            180,
//            FlightStatus.Cancelled
//        );
//    }
//}
