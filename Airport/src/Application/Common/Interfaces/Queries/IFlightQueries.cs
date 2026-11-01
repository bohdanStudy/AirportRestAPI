using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces.Queries
{
    public interface IFlightQueries
    {
        Task<IReadOnlyList<Flight>> GetAll(CancellationToken cancellationToken);
        Task<Flight?> GetById(Guid id, CancellationToken cancellationToken);
    }
}
