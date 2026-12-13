using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Flights;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class FlightRepository : IFlightRepository, IFlightQueries
    {
        private readonly ApplicationDbContext _dbContext;

        public FlightRepository(ApplicationDbContext context)
        {
            _dbContext = context;
        }
        public async Task<Flight> Add(Flight flight, CancellationToken cancellationToken)
        {
            await _dbContext.Flights.AddAsync(flight, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return flight;
        }

        public async Task Delete(Flight flight, CancellationToken cancellationToken)
        {
            _dbContext.Flights.Remove(flight);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Flight>> GetAll(CancellationToken cancellationToken)
        {
            return await _dbContext.Flights
                .Include(f => f.Pilots)
                .ThenInclude(fp => fp.Pilot)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Flight>> Filter(
            string? flightNumber,
            string? origin,
            string? destination,
            DateTime? departureDateFrom,
            DateTime? departureDateTo,
            DateTime? arrivalDateFrom,
            DateTime? arrivalDateTo,
            FlightStatus? status,
            CancellationToken cancellationToken)
        {
            var query = _dbContext.Flights.Include(f => f.Pilots).ThenInclude(fp => fp.Pilot).AsQueryable();

            if (!string.IsNullOrEmpty(flightNumber))
            {
                query = query.Where(f => f.FlightNumber.ToUpper().StartsWith(flightNumber.ToUpper()));
            }

            if (!string.IsNullOrEmpty(origin))
            {
                query = query.Where(f => f.Origin.ToUpper().StartsWith(origin.ToUpper()));
            }

            if (!string.IsNullOrEmpty(destination))
            {
                query = query.Where(f => f.Destination.ToUpper().StartsWith(destination.ToUpper()));
            }

            if (departureDateFrom.HasValue)
            {
                query = query.Where(f => f.DepartureTime >= departureDateFrom.Value);
            }

            if (departureDateTo.HasValue)
            {
                query = query.Where(f => f.DepartureTime <= departureDateTo.Value);
            }
            if (arrivalDateFrom.HasValue)
            {
                query = query.Where(f => f.ArrivalTime >= arrivalDateFrom.Value);
            }
            if (arrivalDateTo.HasValue)
            {
                query = query.Where(f => f.ArrivalTime <= arrivalDateTo.Value);
            }

            if (status != null)
            {
                query = query.Where(f => f.Status == status);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<Option<Flight>> GetByFlightNumber(string flightNumber, CancellationToken cancellationToken)
        {
            var flight = await _dbContext.Flights
                .Include(f => f.Pilots)
                .ThenInclude(fp => fp.Pilot)
                .FirstOrDefaultAsync(x => x.FlightNumber == flightNumber, cancellationToken);

            return flight ?? Option<Flight>.None;
        }

        public async Task<Option<Flight>> GetById(FlightId id, CancellationToken cancellationToken)
        {
            var flight = await _dbContext.Flights
                .Include(f => f.Pilots)
                .ThenInclude(fp => fp.Pilot)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return flight ?? Option<Flight>.None;
        }

        public async Task<Flight> Update(Flight flight, CancellationToken cancellationToken)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);

            return flight;
        }
    }
}
