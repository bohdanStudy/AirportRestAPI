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
            return await _dbContext.Flights.ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Flight>> Filter(
            string? flightNumber, 
            string? destination, 
            DateTime? departureDateFrom, 
            DateTime? departureDateTo,
            int? seatsCount,
            FlightStatus? status,
            CancellationToken cancellationToken)
        {

            var query = _dbContext.Flights.AsQueryable();

            if (!string.IsNullOrEmpty(flightNumber))
            {
                query = query.Where(f => f.FlightNumber.ToUpper().StartsWith(flightNumber.ToUpper()));
            }

            if(!string.IsNullOrEmpty(destination))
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

            if (seatsCount.HasValue)
            {
                query = query.Where(f => f.SeatsCount == seatsCount.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(f => f.Status == status.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<Option<Flight>> GetByFlightNumber(string flightNumber, CancellationToken cancellationToken)
        {
            var flight = await _dbContext.Flights
                .FirstOrDefaultAsync(x => x.FlightNumber == flightNumber, cancellationToken);

            return flight ?? Option<Flight>.None;
        }

        public async Task<Option<Flight>> GetById(FlightId id, CancellationToken cancellationToken)
        {
            var flight = await _dbContext.Flights.Include(f => f.Pilots)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return flight ?? Option<Flight>.None;
        }

        public async Task<Flight> Update(Flight flight, CancellationToken cancellationToken)
        {
            _dbContext.Flights.Update(flight);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return flight;
        }
    }
}
