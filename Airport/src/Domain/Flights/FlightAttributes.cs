using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Flights
{
    public record FlightAttributes(
        string? Gate,
        string? Terminal,
        string? BaggageBelt,
        int? DelayMinutes,
        DateTime? BoardingTime)
    {
        public static FlightAttributes Empty() => new(null, null, null, null, null);
    }
}
