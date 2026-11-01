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
    public record DeleteFlightCommand : IRequest<Either<FlightException, Flight>>
    {
        public required Guid Id { get; init; }
    }

    public class DeleteFlightCommandHandler
        : IRequestHandler<DeleteFlightCommand, Either<FlightException, Flight>>
    {
        private readonly IFlightRepository _flightRepository;

        public DeleteFlightCommandHandler(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }

        public async Task<Either<FlightException, Flight>> Handle(
            DeleteFlightCommand request,
            CancellationToken cancellationToken)
        {
            var flightId = new FlightId(request.Id);
            var existingFlight = await _flightRepository.GetById(flightId, cancellationToken);

            return await existingFlight.MatchAsync(
                f => DeleteEntity(f, cancellationToken),
                () => new FlightNotFoundException(flightId));
        }

        private async Task<Either<FlightException, Flight>> DeleteEntity(
            Flight flight,
            CancellationToken cancellationToken)
        {
            try
            {
                await _flightRepository.Delete(flight, cancellationToken);
                return flight;
            }
            catch (Exception exception)
            {
                return new FlightUnhandledException(flight.Id, exception);
            }
        }
    }
}
