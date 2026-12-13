using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.Data.Flights
{
    public static class FlightAttachmentsTestData
    {
        public static FlightAttachment FirstTestAttachment(FlightId flightId)
        {
            return FlightAttachment.New(FlightAttachmentId.New(), "boarding-pass.png", flightId);
        }
    }
}
