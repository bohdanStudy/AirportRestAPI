using Application.Common.Interfaces.Repositories;
using Application.Pilots.Exceptions;
using Application.Planes.Exceptions;
using Domain.Pilots;
using Domain.Planes;
using LanguageExt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Planes.Commands
{
    public record UpdatePlaneCommand : IRequest<Either<PlaneException, Plane>>
    {
        public required Guid Id { get; init; }
        public required string Model { get; init; }
        public required int YearOfManufacture { get; init; }
        public required int Capacity { get; init; }
        public required string Brand { get; init; }
    }

    public class UpdatePlaneCommandHandler
        : IRequestHandler<UpdatePlaneCommand, Either<PlaneException, Plane>>
    {
        private readonly IPlaneRepository _planeRepository;
        public UpdatePlaneCommandHandler(IPlaneRepository planeRepository)
        {
            _planeRepository = planeRepository;
        }
        public async Task<Either<PlaneException, Plane>> Handle(
            UpdatePlaneCommand request,
            CancellationToken cancellationToken)
        {
            var planeId = new PlaneId(request.Id);
            var plane = await _planeRepository.GetById(planeId, cancellationToken);
            return await plane.MatchAsync(
                p => UpdateEntity(p, request, cancellationToken),
                () => new PlaneNotFoundException(planeId));
        }
        private async Task<Either<PlaneException, Plane>> UpdateEntity(
            Plane plane,
            UpdatePlaneCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                plane.UpdateDetails(request.Model.Trim(), request.YearOfManufacture, request.Capacity, request.Brand.Trim());
                return await _planeRepository.Update(plane, cancellationToken);
            }
            catch (Exception exception)
            {
                return new PlaneUnhandledException(plane.Id, exception);
            }
        }
    }
}
