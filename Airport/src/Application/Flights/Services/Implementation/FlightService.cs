using Application.Common.Interfaces;
using Application.Flights.Services.Abstract;
using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Services.Implementation
{
    public class FlightService : IFlightService
    {
        private readonly IFlightRepository _flightRepository;

        public FlightService(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }

        public async Task<Flight> Add(string flightNumber, string destination, DateTime departureTime,
            int seatsCount, FlightStatus status, CancellationToken cancellationToken)
        {
            var normalizedNumber = flightNumber.Trim().ToUpperInvariant();

            var existing = await _flightRepository.GetByFlightNumber(normalizedNumber, cancellationToken);
            if (existing is not null)
            {
                throw new ArgumentException($"Flight with number '{normalizedNumber}' already exists");
            }

            var flight = Flight.New(Guid.NewGuid(), normalizedNumber, destination, departureTime, seatsCount, status);
            return await _flightRepository.Add(flight, cancellationToken);
        }

        public async Task<bool> Delete(Guid id, CancellationToken cancellationToken)
        {
            var flight = await _flightRepository.GetById(id, cancellationToken);
            if (flight is null)
            {
                return false;
            }

            await _flightRepository.Delete(flight, cancellationToken);
            return true;
        }

        public async Task<IReadOnlyList<Flight>> GetAllFlights(CancellationToken cancellationToken)
        {
            return await _flightRepository.GetAll(cancellationToken);
        }

        public async Task<Flight?> GetFlight(Guid id, CancellationToken cancellationToken)
        {
            return await _flightRepository.GetById(id, cancellationToken);
        }

        public async Task<Flight?> Update(Guid id, string flightNumber, string destination, DateTime departureTime,
            int seatsCount, FlightStatus status, CancellationToken cancellationToken)
        {
            var flight = await _flightRepository.GetById(id, cancellationToken);
            if (flight is null)
            {
                return null;
            }

            var normalizedNumber = flightNumber.Trim().ToUpperInvariant();

            var sameNumber = await _flightRepository.GetByFlightNumber(normalizedNumber, cancellationToken);
            if (sameNumber is not null && sameNumber.Id != id)
            {
                throw new ArgumentException($"Flight with number '{normalizedNumber}' already exists");
            }

            flight.UpdateDetails(normalizedNumber, destination, departureTime, seatsCount, status);
            return await _flightRepository.Update(flight, cancellationToken);
        }
    }
}
