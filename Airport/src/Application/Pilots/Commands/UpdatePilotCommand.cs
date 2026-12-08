using Application.Common.Interfaces.Repositories;
using Application.Pilots.Exceptions;
using Domain.Pilots;
using LanguageExt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Unit = LanguageExt.Unit;

namespace Application.Pilots.Commands
{
    public record UpdatePilotCommand : IRequest<Either<PilotException, Pilot>>
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required string LicenseNumber { get; init; }

    }

    public class UpdatePilotCommandHandler
        : IRequestHandler<UpdatePilotCommand, Either<PilotException, Pilot>>
    {
        private readonly IPilotRepository _pilotRepository;
        public UpdatePilotCommandHandler(IPilotRepository pilotRepository)
        {
            _pilotRepository = pilotRepository;
        }
        public async Task<Either<PilotException, Pilot>> Handle(
            UpdatePilotCommand request,
            CancellationToken cancellationToken)
        {
            var pilotId = new PilotId(request.Id);
            var licenseNumber = request.LicenseNumber.Trim().ToUpperInvariant();
            var pilot = await _pilotRepository.GetById(pilotId, cancellationToken);
            return await pilot.MatchAsync(
                p => CheckDuplicates(p.Id, licenseNumber, cancellationToken)
                    .BindAsync(_ => UpdateEntity(p, licenseNumber, request, cancellationToken)),
                () => new PilotNotFoundException(pilotId));
        }
        private async Task<Either<PilotException, Unit>> CheckDuplicates(
            PilotId currentPilotId,
            string licenseNumber,
            CancellationToken cancellationToken)
        {
            var existing = await _pilotRepository.GetByLicenseNumber(licenseNumber, cancellationToken);
            return existing.Match<Either<PilotException, Unit>>(
                p => p.Id == currentPilotId ? Unit.Default : new PilotAlreadyExistsException(p.Id),
                () => Unit.Default);
        }
        private async Task<Either<PilotException, Pilot>> UpdateEntity(
            Pilot pilot,
            string licenseNumber,
            UpdatePilotCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                pilot.UpdateDetails(request.Name.Trim(), licenseNumber);
                return await _pilotRepository.Update(pilot, cancellationToken);
            }
            catch (Exception exception)
            {
                return new PilotUnhandledException(pilot.Id, exception);
            }
        }
    }
}
