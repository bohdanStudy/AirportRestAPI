using Application.Common.Interfaces.Repositories;
using Application.Pilots.Exceptions;
using Domain.Pilots;
using LanguageExt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pilots.Commands
{
    public record CreatePilotCommand : IRequest<Either<PilotException, Pilot>>
    {
        public required string Name { get; init; }
        public required string LicenseNumber { get; init; }
    }

    public class CreatePilotCommandHandler
        : IRequestHandler<CreatePilotCommand, Either<PilotException, Pilot>>
    {
        private readonly IPilotRepository _pilotRepository;
        public CreatePilotCommandHandler(IPilotRepository pilotRepository)
        {
            _pilotRepository = pilotRepository;
        }
        public async Task<Either<PilotException, Pilot>> Handle(
            CreatePilotCommand request,
            CancellationToken cancellationToken)
        {
            var licenseNumber = request.LicenseNumber.Trim().ToUpperInvariant();
            var existing = await _pilotRepository.GetByLicenseNumber(licenseNumber, cancellationToken);
            return await existing.MatchAsync(
                p => new PilotAlreadyExistsException(p.Id),
                () => CreateEntity(request, licenseNumber, cancellationToken));
        }
        private async Task<Either<PilotException, Pilot>> CreateEntity(
            CreatePilotCommand request,
            string licenseNumber,
            CancellationToken cancellationToken)
        {
            try
            {
                var pilot = Pilot.New(
                    PilotId.New(),
                    request.Name.Trim(),
                    licenseNumber);
                return await _pilotRepository.Add(pilot, cancellationToken);
            }
            catch (Exception exception)
            {
                return new PilotUnhandledException(PilotId.Empty(), exception);
            }
        }
    }
}
