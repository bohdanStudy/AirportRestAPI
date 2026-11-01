using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Flights;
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

        public async Task<Flight?> GetByFlightNumber(string flightNumber, CancellationToken cancellationToken)
        {
            return await _dbContext.Flights.FirstOrDefaultAsync(x => x.FlightNumber == flightNumber, cancellationToken);
        }

        public async Task<Flight?> GetById(Guid id, CancellationToken cancellationToken)
        {
            return await _dbContext.Flights.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<Flight> Update(Flight flight, CancellationToken cancellationToken)
        {
            _dbContext.Flights.Update(flight);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return flight;
        }
    }
}
