using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Pilots
{
    public record PilotId(Guid Value)
    {
        public static PilotId Empty() => new(Guid.Empty);
        public static PilotId New() => new(Guid.NewGuid());
        public override string ToString() => Value.ToString();
    }
}
