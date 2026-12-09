using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Domain.Flights;
using Domain.Pilots;
using Domain.Planes;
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
        public required string Origin { get; init; }
        public required string Destination { get; init; }
        public required string? Description { get; init; }
        public required DateTime DepartureTime { get; init; }
        public required DateTime ArrivalTime { get; init; }
        public required string Status { get; init; }
        public required Guid PlaneId { get; init; }
        public required IReadOnlyList<Guid> PilotIds { get; init; }
        public FlightAttributes? Attributes { get; init; }
    }

    public class UpdateFlightCommandHandler
        : IRequestHandler<UpdateFlightCommand, Either<FlightException, Flight>>
    {
        private readonly IFlightRepository _flightRepository;
        private readonly IPilotRepository _pilotRepository;
        private readonly IPlaneRepository _planeRepository;
        private readonly ITransactionManager _transactionManager;

        public UpdateFlightCommandHandler(
            IFlightRepository flightRepository,
            IPilotRepository pilotRepository,
            IPlaneRepository planeRepository,
            ITransactionManager transactionManager)
        {
            _flightRepository = flightRepository;
            _pilotRepository = pilotRepository;
            _planeRepository = planeRepository;
            _transactionManager = transactionManager;
        }

        public async Task<Either<FlightException, Flight>> Handle(
            UpdateFlightCommand request,
            CancellationToken cancellationToken)
        {
            var flightId = new FlightId(request.Id);
            var flightNumber = request.FlightNumber.Trim().ToUpperInvariant();
            var planeId = new PlaneId(request.PlaneId);
            var pilotIds = request.PilotIds.Select(id => new PilotId(id)).ToList();

            await using var transaction = await _transactionManager.BeginAsync(cancellationToken);
            try
            {
                var flight = await _flightRepository.GetById(flightId, cancellationToken);

                var result = await flight.MatchAsync(
                    f => CheckDuplicates(f.Id, flightNumber, cancellationToken)
                        .BindAsync(_ => CheckPlane(planeId, cancellationToken))
                        .BindAsync(_ => CheckPilots(pilotIds, cancellationToken))
                        .BindAsync(_ => UpdateEntity(f, flightNumber, planeId, pilotIds, request, cancellationToken)),
                    () => new FlightNotFoundException(flightId));

                if (result.IsRight)
                {
                    await transaction.CommitAsync(cancellationToken);
                }
                else
                {
                    await transaction.RollbackAsync(cancellationToken);
                }

                return result;
            }
            catch (Exception exception)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new FlightUnhandledException(flightId, exception);
            }
        }

        private async Task<Either<FlightException, Unit>> CheckPilots(
            IReadOnlyList<PilotId> pilotIds,
            CancellationToken cancellationToken)
        {
            var found = await _pilotRepository.GetByIds(pilotIds, cancellationToken);

            var missing = pilotIds
                .Except(found.Select(p => p.Id))
                .ToList();

            if (missing.Count != 0)
            {
                return new FlightPilotsNotFoundException(missing);
            }

            return Unit.Default;
        }

        private async Task<Either<FlightException, Unit>> CheckPlane(
            PlaneId planeId,
            CancellationToken cancellationToken)
        {
            var plane = await _planeRepository.GetById(planeId, cancellationToken);

            return plane.Match<Either<FlightException, Unit>>(
                _ => Unit.Default,
                () => new FlightPlaneNotFoundException(planeId));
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
            PlaneId planeId,
            List<PilotId> pilotIds,
            UpdateFlightCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                flight.UpdateDetails(
                    flightNumber,
                    request.Origin.Trim(),
                    request.Destination.Trim(),
                    request.Description?.Trim(),
                    request.DepartureTime,
                    request.ArrivalTime,
                    FlightStatus.From(request.Status),
                    planeId,
                    request.Attributes ?? FlightAttributes.Empty());

                flight.SetPilots(pilotIds);

                return await _flightRepository.Update(flight, cancellationToken);
            }
            catch (Exception exception)
            {
                return new FlightUnhandledException(flight.Id, exception);
            }
        }
    }
}
