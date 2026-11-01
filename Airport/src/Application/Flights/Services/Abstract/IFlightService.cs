using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Services.Abstract
{
    public interface IFlightService
    {
        Task<IReadOnlyList<Flight>> GetAllFlights(CancellationToken cancellationToken);
        Task<Flight?> GetFlight(Guid id, CancellationToken cancellationToken);
        Task<Flight> Add(string flightNumber, string destination, DateTime departureTime, 
            int seatsCount, FlightStatus status, CancellationToken cancellationToken);
        Task<Flight?> Update(Guid id, string flightNumber, string destination, DateTime departureTime,
            int seatsCount, FlightStatus status, CancellationToken cancellationToken);
        Task<bool> Delete(Guid id, CancellationToken cancellationToken);
    }
}
