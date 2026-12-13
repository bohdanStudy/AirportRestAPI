using Api.Dtos;
using Api.Modules.Errors;
using Api.Settings;
using Application.Common.Interfaces.Queries;
using Application.Flights.Commands;
using Domain.Flights;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Api.Controllers
{
    [Route("flights")]
    [ApiController]
    public class FlightsController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly IFlightQueries _flightQueries;
        private readonly UploadSettings _uploadSettings;

        public FlightsController(
            ISender sender,
            IFlightQueries flightQueries,
            IOptions<UploadSettings> uploadOptions)
        {
            _sender = sender;
            _flightQueries = flightQueries;
            _uploadSettings = uploadOptions.Value;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<FlightDto>>> GetFlights(CancellationToken cancellationToken)
        {
            var flights = await _flightQueries.GetAll(cancellationToken);

            return Ok(flights.Select(FlightDto.FromDomainModel).ToList());
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<FlightDto>> GetFlight(Guid id, CancellationToken cancellationToken)
        {
            var flight = await _flightQueries.GetById(new FlightId(id), cancellationToken);

            return flight.Match<ActionResult<FlightDto>>(
                f => FlightDto.FromDomainModel(f),
                () => NotFound());
        }

        [HttpPost("filter")]
        public async Task<ActionResult<IReadOnlyList<FlightDto>>> FilterFlights(
            [FromBody] FilterFlightsDto request,
            CancellationToken cancellationToken)
        {
            if (request.Status is not null && !FlightStatus.IsValid(request.Status))
            {
                var errors = new Dictionary<string, string[]>
                {
                    ["status"] = ["Unknown flight status."]
                };

                return BadRequest(new ValidationProblemDetails(errors));
            }

            FlightStatus? status = request.Status is null ? null : FlightStatus.From(request.Status);

            var flights = await _flightQueries.Filter(
                request.FlightNumber,
                request.Origin,
                request.Destination,
                ToUtc(request.DepartureDateFrom),
                ToUtc(request.DepartureDateTo),
                ToUtc(request.ArrivalDateFrom),
                ToUtc(request.ArrivalDateTo),
                status,
                cancellationToken);

            return Ok(flights.Select(FlightDto.FromDomainModel).ToList());
        }

        private static DateTime? ToUtc(DateTime? value)
        {
            if (value is null)
            {
                return null;
            }

            return value.Value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
                : value.Value.ToUniversalTime();
        }

        [HttpPost]
        public async Task<ActionResult<FlightDto>> CreateFlight(
            [FromBody] CreateFlightDto request,
            CancellationToken cancellationToken)
        {
            var command = new CreateFlightCommand
            {
                FlightNumber = request.FlightNumber,
                Origin = request.Origin,
                Destination = request.Destination,
                Description = request.Description,
                DepartureTime = request.DepartureTime,
                ArrivalTime = request.ArrivalTime,
                Status = request.Status,
                PlaneId = request.PlaneId,
                PilotIds = request.PilotIds,
                Attributes = request.Attributes?.ToDomainModel()
            };

            var result = await _sender.Send(command, cancellationToken);

            return await result.Match(
                f => CreatedResponse(f.Id, cancellationToken),
                e => Task.FromResult<ActionResult<FlightDto>>(e.ToObjectResult()));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<FlightDto>> UpdateFlight(
            Guid id,
            [FromBody] UpdateFlightDto request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateFlightCommand
            {
                Id = id,
                FlightNumber = request.FlightNumber,
                Origin = request.Origin,
                Destination = request.Destination,
                Description = request.Description,
                DepartureTime = request.DepartureTime,
                ArrivalTime = request.ArrivalTime,
                Status = request.Status,
                PlaneId = request.PlaneId,
                PilotIds = request.PilotIds,
                Attributes = request.Attributes?.ToDomainModel()
            };

            var result = await _sender.Send(command, cancellationToken);

            return await result.Match(
                f => OkResponse(f.Id, cancellationToken),
                e => Task.FromResult<ActionResult<FlightDto>>(e.ToObjectResult()));
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> DeleteFlight(Guid id, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new DeleteFlightCommand { Id = id }, cancellationToken);

            return result.Match<ActionResult>(
                f => NoContent(),
                e => e.ToObjectResult());
        }

        private async Task<ActionResult<FlightDto>> CreatedResponse(FlightId id, CancellationToken cancellationToken)
        {
            var flight = await _flightQueries.GetById(id, cancellationToken);

            return flight.Match<ActionResult<FlightDto>>(
                f => CreatedAtAction(nameof(GetFlight), new { id = f.Id.Value }, FlightDto.FromDomainModel(f)),
                () => NotFound());
        }

        private async Task<ActionResult<FlightDto>> OkResponse(FlightId id, CancellationToken cancellationToken)
        {
            var flight = await _flightQueries.GetById(id, cancellationToken);

            return flight.Match<ActionResult<FlightDto>>(
                f => FlightDto.FromDomainModel(f),
                () => NotFound());
        }

        [HttpPost("{id:guid}/documents")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<FlightAttachmentDto>> UploadDocument(
            Guid id,
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file.Length > _uploadSettings.MaxFileSizeBytes)
            {
                var errors = new Dictionary<string, string[]>
                {
                    ["file"] = [$"File size must not exceed {_uploadSettings.MaxFileSizeBytes} bytes."]
                };

                return BadRequest(new ValidationProblemDetails(errors));
            }

            await using var stream = file.OpenReadStream();

            var command = new UploadDocumentCommand
            {
                FlightId = id,
                OriginalName = file.FileName,
                Content = stream
            };

            var result = await _sender.Send(command, cancellationToken);

            return result.Match<ActionResult<FlightAttachmentDto>>(
                a => Ok(FlightAttachmentDto.FromDomainModel(a)),
                e => e.ToObjectResult());
        }
    }
}
