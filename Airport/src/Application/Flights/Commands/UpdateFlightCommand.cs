using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Domain.Flights;
using LanguageExt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Unit = LanguageExt.Unit;

namespace Application.Flights.Commands
{
    public record UpdateFlightCommand : IRequest<Either<FlightException, Flight>>
    {
        public required Guid Id { get; init; }
        public required string FlightNumber { get; init; }
        public required string Destination { get; init; }
        public required DateTime DepartureTime { get; init; }
        public required int SeatsCount { get; init; }
        public required FlightStatus Status { get; init; }
    }

    public class UpdateFlightCommandHandler
        : IRequestHandler<UpdateFlightCommand, Either<FlightException, Flight>>
    {
        private readonly IFlightRepository _flightRepository;

        public UpdateFlightCommandHandler(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }

        public async Task<Either<FlightException, Flight>> Handle(
            UpdateFlightCommand request,
            CancellationToken cancellationToken)
        {
            var flightId = new FlightId(request.Id);
            var flightNumber = request.FlightNumber.Trim().ToUpperInvariant();
            var flight = await _flightRepository.GetById(flightId, cancellationToken);

            return await flight.MatchAsync(
                f => CheckDuplicates(f.Id, flightNumber, cancellationToken)
                    .BindAsync(_ => UpdateEntity(f, flightNumber, request, cancellationToken)),
                () => new FlightNotFoundException(flightId));
        }

        private async Task<Either<FlightException, Unit>> CheckDuplicates(
            FlightId currentFlightId,
            string flightNumber,
            CancellationToken cancellationToken)
        {
            var existing = await _flightRepository.GetByFlightNumber(flightNumber, cancellationToken);

            return existing.Match<Either<FlightException, Unit>>(
                f => f.Id == currentFlightId ? Unit.Default : new FlightAlreadyExistsException(f.Id),
                () => Unit.Default);
        }

        private async Task<Either<FlightException, Flight>> UpdateEntity(
            Flight flight,
            string flightNumber,
            UpdateFlightCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                flight.UpdateDetails(
                    flightNumber,
                    request.Destination,
                    request.DepartureTime,
                    request.SeatsCount,
                    request.Status);

                return await _flightRepository.Update(flight, cancellationToken);
            }
            catch (Exception exception)
            {
                return new FlightUnhandledException(flight.Id, exception);
            }
        }
    }
}
