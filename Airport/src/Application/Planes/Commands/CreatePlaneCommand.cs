using Application.Common.Interfaces.Repositories;
using Application.Planes.Exceptions;
using Domain.Planes;
using LanguageExt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Planes.Commands
{
    public record CreatePlaneCommand : IRequest<Either<PlaneException, Plane>>
    {
        public required string Model { get; init; }
        public required string RegistrationNumber { get; init; }
        public required int YearOfManufacture { get; init; }
        public required int Capacity { get; init; }
        public required string Brand { get; init; }
    }

    public class CreatePlaneCommandHandler
        : IRequestHandler<CreatePlaneCommand, Either<PlaneException, Plane>>
    {
        private readonly IPlaneRepository _planeRepository;
        public CreatePlaneCommandHandler(IPlaneRepository planeRepository)
        {
            _planeRepository = planeRepository;
        }
        public async Task<Either<PlaneException, Plane>> Handle(
            CreatePlaneCommand request,
            CancellationToken cancellationToken)
        {
            var registrationNumber = request.RegistrationNumber.Trim().ToUpperInvariant();
            var existing = await _planeRepository.GetByRegistrationNumber(registrationNumber, cancellationToken);
            return await existing.MatchAsync(
                p => new PlaneAlreadyExistsException(p.Id),
                () => CreateEntity(request, registrationNumber, cancellationToken));
        }
        private async Task<Either<PlaneException, Plane>> CreateEntity(
            CreatePlaneCommand request,
            string registrationNumber,
            CancellationToken cancellationToken)
        {
            try
            {
                var plane = Plane.New(
                    PlaneId.New(),
                    request.Model.Trim(),
                    registrationNumber,
                    request.YearOfManufacture,
                    request.Capacity,
                    request.Brand.Trim());
                return await _planeRepository.Add(plane, cancellationToken);
            }
            catch (Exception exception)
            {
                return new PlaneUnhandledException(PlaneId.Empty() ,exception);
            }
        }
    }
}
