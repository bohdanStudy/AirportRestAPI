using Domain.Flights;
using LanguageExt;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces.Queries
{
    public interface IFlightQueries
    {
        Task<IReadOnlyList<Flight>> GetAll(CancellationToken cancellationToken);
        Task<IReadOnlyList<Flight>> Filter(
            string? flightNumber,
            string? origin,
            string? destination,
            DateTime? departureDateFrom,
            DateTime? departureDateTo,
            DateTime? arrivalDateFrom,
            DateTime? arrivalDateTo,
            FlightStatus? status,
            CancellationToken cancellationToken);
        Task<Option<Flight>> GetById(FlightId id, CancellationToken cancellationToken);
    }
}
