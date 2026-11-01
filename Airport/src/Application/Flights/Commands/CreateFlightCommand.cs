using Application.Common.Interfaces.Repositories;
using Domain.Flights;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Commands
{
    public record CreateFlightCommand : IRequest<Flight>
    {
        public required string FlightNumber { get; init; }
        public required string Destination { get; init; }
        public required DateTime DepartureTime { get; init; }
        public required int SeatsCount { get; init; }
        public required FlightStatus Status { get; init; }
    }

    public class CreateFlightCommandHandler : IRequestHandler<CreateFlightCommand, Flight>
    {
        private readonly IFlightRepository _flightRepository;

        public CreateFlightCommandHandler(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }

        public async Task<Flight> Handle(CreateFlightCommand request, CancellationToken cancellationToken)
        {
            var flightNumber = request.FlightNumber.Trim().ToUpperInvariant();

            var existing = await _flightRepository.GetByFlightNumber(flightNumber, cancellationToken);
            if (existing is not null)
            {
                throw new ArgumentException($"Flight with number '{flightNumber}' already exists");
            }

            var flight = Flight.New(
                Guid.NewGuid(),
                flightNumber,
                request.Destination,
                request.DepartureTime,
                request.SeatsCount,
                request.Status);

            return await _flightRepository.Add(flight, cancellationToken);
        }
    }
}
