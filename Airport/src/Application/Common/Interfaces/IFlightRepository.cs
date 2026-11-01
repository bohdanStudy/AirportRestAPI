using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces
{
    public interface IFlightRepository
    {
        Task<IReadOnlyList<Flight>> GetAll(CancellationToken cancellationToken);
        Task<Flight?> GetById(Guid id, CancellationToken cancellationToken);
        Task<Flight?> GetByFlightNumber(string flightNumber, CancellationToken cancellationToken);
        Task<Flight> Add(Flight flight, CancellationToken cancellationToken);
        Task<Flight> Update(Flight flight, CancellationToken cancellationToken);
        Task Delete(Flight flight, CancellationToken cancellationToken);
    }
}
