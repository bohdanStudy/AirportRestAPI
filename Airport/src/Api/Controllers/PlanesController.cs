using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Planes.Commands;
using Domain.Planes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("planes")]
    [ApiController]
    public class PlanesController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly IPlaneQueries _planeQueries;

        public PlanesController(ISender sender, IPlaneQueries planeQueries)
        {
            _sender = sender;
            _planeQueries = planeQueries;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<PlaneDto>>> GetPlanes(CancellationToken cancellationToken)
        {
            var planes = await _planeQueries.GetAll(cancellationToken);

            return Ok(planes.Select(PlaneDto.FromDomainModel).ToList());
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PlaneDto>> GetPlane(Guid id, CancellationToken cancellationToken)
        {
            var plane = await _planeQueries.GetById(new PlaneId(id), cancellationToken);

            return plane.Match<ActionResult<PlaneDto>>(
                p => PlaneDto.FromDomainModel(p),
                () => NotFound());
        }

        [HttpPost]
        public async Task<ActionResult<PlaneDto>> CreatePlane(
            [FromBody] CreatePlaneDto request,
            CancellationToken cancellationToken)
        {
            var command = new CreatePlaneCommand
            {
                Model = request.Model,
                RegistrationNumber = request.RegistrationNumber,
                YearOfManufacture = request.YearOfManufacture,
                Capacity = request.Capacity,
                Brand = request.Brand
            };

            var result = await _sender.Send(command, cancellationToken);

            return result.Match<ActionResult<PlaneDto>>(
                p => CreatedAtAction(nameof(GetPlane), new { id = p.Id.Value }, PlaneDto.FromDomainModel(p)),
                e => e.ToObjectResult());
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<PlaneDto>> UpdatePlane(
            Guid id,
            [FromBody] UpdatePlaneDto request,
            CancellationToken cancellationToken)
        {
            var command = new UpdatePlaneCommand
            {
                Id = id,
                Model = request.Model,
                YearOfManufacture = request.YearOfManufacture,
                Capacity = request.Capacity,
                Brand = request.Brand
            };

            var result = await _sender.Send(command, cancellationToken);

            return result.Match<ActionResult<PlaneDto>>(
                p => PlaneDto.FromDomainModel(p),
                e => e.ToObjectResult());
        }
    }
}
