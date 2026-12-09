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
    public record CreateFlightCommand : IRequest<Either<FlightException, Flight>>
    {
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

    public class CreateFlightCommandHandler
        : IRequestHandler<CreateFlightCommand, Either<FlightException, Flight>>
    {
        private readonly IFlightRepository _flightRepository;
        private readonly IPilotRepository _pilotRepository;
        private readonly IPlaneRepository _planeRepository;
        private readonly IEmailSendingService _emailSendingService;

        public CreateFlightCommandHandler(IFlightRepository flightRepository, 
            IPilotRepository pilotRepository, IPlaneRepository planeRepository, IEmailSendingService emailSendingService)
        {
            _flightRepository = flightRepository;
            _pilotRepository = pilotRepository;
            _planeRepository = planeRepository;
            _emailSendingService = emailSendingService;
        }

        public async Task<Either<FlightException, Flight>> Handle(
            CreateFlightCommand request,
            CancellationToken cancellationToken)
        {
            var flightNumber = request.FlightNumber.Trim().ToUpperInvariant();
            var planeId = new PlaneId(request.PlaneId);
            var pilotIds = request.PilotIds.Select(id => new PilotId(id)).ToList();

            return await CheckFlightNumber(flightNumber, cancellationToken)
                .BindAsync(_ => CheckPlane(planeId, cancellationToken))
                .BindAsync(_ => CheckPilots(pilotIds, cancellationToken))
                .BindAsync(_ => CreateEntity(request, flightNumber, planeId, pilotIds, cancellationToken))
                .BindAsync(flight => SendNotification(flight, cancellationToken));
        }

        private async Task<Either<FlightException, Unit>> CheckFlightNumber(
            string flightNumber,
            CancellationToken cancellationToken)
        {
            var existing = await _flightRepository.GetByFlightNumber(flightNumber, cancellationToken);

            return existing.Match<Either<FlightException, Unit>>(
                f => new FlightAlreadyExistsException(f.Id),
                () => Unit.Default);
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

        private async Task<Either<FlightException, Flight>> CreateEntity(
            CreateFlightCommand request,
            string flightNumber,
            PlaneId planeId,
            List<PilotId> pilotIds,
            CancellationToken cancellationToken)
        {
            try
            {
                var flight = Flight.New(
                    FlightId.New(),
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

                return await _flightRepository.Add(flight, cancellationToken);
            }
            catch (Exception exception)
            {
                return new FlightUnhandledException(FlightId.Empty(), exception);
            }
        }

        private async Task<Either<FlightException, Flight>> SendNotification(
            Flight flight,
            CancellationToken cancellationToken)
        {
            try
            {
                await _emailSendingService.SendAsync(
                    $"New flight created: {flight.FlightNumber}",
                    $"Flight {flight.FlightNumber} has been successfully created.",
                    cancellationToken);
            }
            catch (Exception)
            {
                // рейс уже збережено, невдале сповіщення не має скасовувати результат
            }

            return flight;
        }
    }
}
