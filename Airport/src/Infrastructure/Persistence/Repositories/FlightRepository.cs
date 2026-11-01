using Application.Common.Interfaces;
using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class FlightRepository : IFlightRepository
    {
        private readonly List<Flight> _flights = [];
        public Task<Flight> Add(Flight flight, CancellationToken cancellationToken)
        {
            _flights.Add(flight);
            return Task.FromResult(flight);
        }

        public Task Delete(Flight flight, CancellationToken cancellationToken)
        {
            _flights.Remove(flight);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Flight>> GetAll(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Flight>>(_flights.ToList());
        }

        public Task<Flight?> GetByFlightNumber(string flightNumber, CancellationToken cancellationToken)
        {
            return Task.FromResult(_flights.FirstOrDefault(x => x.FlightNumber == flightNumber));
        }

        public Task<Flight?> GetById(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(_flights.FirstOrDefault(x => x.Id == id));
        }

        public Task<Flight> Update(Flight flight, CancellationToken cancellationToken)
        {
            var index = _flights.FindIndex(x => x.Id == flight.Id);
            if (index >= 0)
            {
                _flights[index] = flight;
            }

            return Task.FromResult(flight);
        }
    }
}
