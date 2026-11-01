using Application.Common.Interfaces.Repositories;
using Domain.Flights;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Commands
{
    public record UpdateFlightCommand : IRequest<Flight?>
    {
        public required Guid Id { get; init; }
        public required string FlightNumber { get; init; }
        public required string Destination { get; init; }
        public required DateTime DepartureTime { get; init; }
        public required int SeatsCount { get; init; }
        public required FlightStatus Status { get; init; }
    }

    public class UpdateFlightCommandHandler : IRequestHandler<UpdateFlightCommand, Flight?>
    {
        private readonly IFlightRepository _flightRepository;
        public UpdateFlightCommandHandler(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }
        public async Task<Flight?> Handle(UpdateFlightCommand request, CancellationToken cancellationToken)
        {
            var flight = await _flightRepository.GetById(request.Id, cancellationToken);
            if (flight is null)
            {
                return null;
            }
            var flightNumber = request.FlightNumber.Trim().ToUpperInvariant();
            var existing = await _flightRepository.GetByFlightNumber(flightNumber, cancellationToken);
            if (existing is not null && existing.Id != request.Id)
            {
                throw new ArgumentException($"Flight with number '{flightNumber}' already exists");
            }
            flight.UpdateDetails(
                flightNumber,
                request.Destination,
                request.DepartureTime,
                request.SeatsCount,
                request.Status);
            return await _flightRepository.Update(flight, cancellationToken);
        }
    }
}
