using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Domain.Flights;
using LanguageExt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Commands
{
    public record CreateFlightCommand : IRequest<Either<FlightException, Flight>>
    {
        public required string FlightNumber { get; init; }
        public required string Destination { get; init; }
        public required DateTime DepartureTime { get; init; }
        public required int SeatsCount { get; init; }
        public required FlightStatus Status { get; init; }
    }

    public class CreateFlightCommandHandler
        : IRequestHandler<CreateFlightCommand, Either<FlightException, Flight>>
    {
        private readonly IFlightRepository _flightRepository;

        public CreateFlightCommandHandler(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }

        public async Task<Either<FlightException, Flight>> Handle(
            CreateFlightCommand request,
            CancellationToken cancellationToken)
        {
            var flightNumber = request.FlightNumber.Trim().ToUpperInvariant();
            var existing = await _flightRepository.GetByFlightNumber(flightNumber, cancellationToken);

            return await existing.MatchAsync(
                f => new FlightAlreadyExistsException(f.Id),
                () => CreateEntity(request, flightNumber, cancellationToken));
        }

        private async Task<Either<FlightException, Flight>> CreateEntity(
            CreateFlightCommand request,
            string flightNumber,
            CancellationToken cancellationToken)
        {
            try
            {
                var flight = Flight.New(
                    FlightId.New(),
                    flightNumber,
                    request.Destination,
                    request.DepartureTime,
                    request.SeatsCount,
                    request.Status);

                return await _flightRepository.Add(flight, cancellationToken);
            }
            catch (Exception exception)
            {
                return new FlightUnhandledException(FlightId.Empty(), exception);
            }
        }
    }
}
