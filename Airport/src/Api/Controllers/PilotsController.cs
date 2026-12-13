using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Pilots.Commands;
using Domain.Pilots;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("pilots")]
    [ApiController]
    public class PilotsController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly IPilotQueries _pilotQueries;

        public PilotsController(ISender sender, IPilotQueries pilotQueries)
        {
            _sender = sender;
            _pilotQueries = pilotQueries;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<PilotDto>>> GetPilots(CancellationToken cancellationToken)
        {
            var pilots = await _pilotQueries.GetAll(cancellationToken);

            return Ok(pilots.Select(PilotDto.FromDomainModel).ToList());
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PilotDto>> GetPilot(Guid id, CancellationToken cancellationToken)
        {
            var pilot = await _pilotQueries.GetById(new PilotId(id), cancellationToken);

            return pilot.Match<ActionResult<PilotDto>>(
                p => PilotDto.FromDomainModel(p),
                () => NotFound());
        }

        [HttpPost]
        public async Task<ActionResult<PilotDto>> CreatePilot(
            [FromBody] CreatePilotDto request,
            CancellationToken cancellationToken)
        {
            var command = new CreatePilotCommand
            {
                Name = request.Name,
                LicenseNumber = request.LicenseNumber
            };

            var result = await _sender.Send(command, cancellationToken);

            return result.Match<ActionResult<PilotDto>>(
                p => CreatedAtAction(nameof(GetPilot), new { id = p.Id.Value }, PilotDto.FromDomainModel(p)),
                e => e.ToObjectResult());
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<PilotDto>> UpdatePilot(
            Guid id,
            [FromBody] UpdatePilotDto request,
            CancellationToken cancellationToken)
        {
            var command = new UpdatePilotCommand
            {
                Id = id,
                Name = request.Name,
                LicenseNumber = request.LicenseNumber
            };

            var result = await _sender.Send(command, cancellationToken);

            return result.Match<ActionResult<PilotDto>>(
                p => PilotDto.FromDomainModel(p),
                e => e.ToObjectResult());
        }
    }
}
