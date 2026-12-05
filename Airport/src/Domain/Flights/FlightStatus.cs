using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Flights
{
    public class FlightStatus : ValueObject
    {
        public string Value { get; }

        private FlightStatus(string value) => Value = value;

        public static FlightStatus Scheduled => new("Scheduled");
        public static FlightStatus Delayed => new("Delayed");
        public static FlightStatus Cancelled => new("Cancelled");
        public static FlightStatus Departed => new("Departed");
        public static FlightStatus Arrived => new("Arrived");

        private static IEnumerable<FlightStatus> Allowed
        {
            get
            {
                yield return Scheduled;
                yield return Delayed;
                yield return Cancelled;
                yield return Departed;
                yield return Arrived;
            }
        }

        public static bool IsValid(string? value)
            => Allowed.Any(x => x.Value == value);

        public static FlightStatus From(string value)
        {
            if (!IsValid(value))
            {
                throw new ArgumentException($"Invalid status: {value}");
            }

            return new FlightStatus(value);
        }

        public override string ToString() => Value;

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
