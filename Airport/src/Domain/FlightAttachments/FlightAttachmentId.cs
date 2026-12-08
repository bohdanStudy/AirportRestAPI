using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.FlightAttachments
{
    public record FlightAttachmentId(Guid Value)
    {
        public static FlightAttachmentId Empty() => new(Guid.Empty);
        public static FlightAttachmentId New() => new(Guid.NewGuid());
        public override string ToString() => Value.ToString();
    }
}
