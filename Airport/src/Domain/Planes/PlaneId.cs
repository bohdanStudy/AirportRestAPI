using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Planes
{
    public record PlaneId(Guid Value)
    {
        public static PlaneId Empty() => new(Guid.Empty);
        public static PlaneId New() => new(Guid.NewGuid());
        public override string ToString() => Value.ToString();
    }
}
