using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Exceptions
{
    public abstract class FlightException : Exception
    {
        public FlightId FlightId { get; }

        protected FlightException(FlightId flightId, string message, Exception? innerException = null)
            : base(message, innerException)
        {
            FlightId = flightId;
        }
    }

    public class FlightAlreadyExistsException : FlightException
    {
        public FlightAlreadyExistsException(FlightId flightId)
            : base(flightId, $"Flight already exists under id {flightId}") { }
    }

    public class FlightNotFoundException : FlightException
    {
        public FlightNotFoundException(FlightId flightId)
            : base(flightId, $"Flight not found under id {flightId}") { }
    }

    public class FlightUnhandledException : FlightException
    {
        public FlightUnhandledException(FlightId flightId, Exception? innerException = null)
            : base(flightId, $"Unhandled exception under id {flightId}", innerException) { }
    }
}
