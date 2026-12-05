using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Flights
{
    public class FlightAttachmentId(Guid Value)
    {
        public static FlightId Empty() => new(Guid.Empty);
        public static FlightId New() => new(Guid.NewGuid());
        public override string ToString() => Value.ToString();
    }
}
