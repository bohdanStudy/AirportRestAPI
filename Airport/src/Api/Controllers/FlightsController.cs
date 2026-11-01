using Api.Dtos;
using Application.Common.Interfaces.Queries;
using Application.Flights.Commands;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("flights")]
    [ApiController]
    public class FlightsController : ControllerBase
    {
        private readonly ISender _flightSender;
        private readonly IFlightQueries _flightQueries;

        public FlightsController(ISender sender, IFlightQueries flightQueries)
        {
            _flightSender = sender;
            _flightQueries = flightQueries; 
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<FlightDto>>> GetFlights(CancellationToken cancellationToken)
        {
            var flights = await _flightQueries.GetAll(cancellationToken);
            var dtos = flights.Select(FlightDto.FromDomainModel).ToList();
            return Ok(dtos);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<FlightDto>> GetFlight(Guid id, CancellationToken cancellationToken)
        {
            var flight = await _flightQueries.GetById(id, cancellationToken);
            if (flight is null)
            {
                return NotFound();
            }

            return FlightDto.FromDomainModel(flight);
        }

        [HttpPost]
        public async Task<ActionResult<FlightDto>> CreateFlight(
            [FromBody] CreateFlightDto request,
            CancellationToken cancellationToken)
        {
            var command = new CreateFlightCommand
            {
                FlightNumber = request.FlightNumber,
                Destination = request.Destination,
                DepartureTime = request.DepartureTime,
                SeatsCount = request.SeatsCount,
                Status = request.Status
            };

            try
            {
                var flight = await _flightSender.Send(command, cancellationToken);
                var dto = FlightDto.FromDomainModel(flight);
                return CreatedAtAction(nameof(GetFlight), new { id = dto.Id }, dto);
            }
            catch (ArgumentException exception)
            {
                return Conflict(exception.Message);
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<FlightDto>> UpdateFlight(
            Guid id,
            [FromBody] UpdateFlightDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var flight = await _flightSender.Send(new UpdateFlightCommand
                {
                    Id = id,
                    FlightNumber = request.FlightNumber,
                    Destination = request.Destination,
                    DepartureTime = request.DepartureTime,
                    SeatsCount = request.SeatsCount,
                    Status = request.Status
                }, cancellationToken);

                if (flight is null)
                {
                    return NotFound();
                }
                var dto = FlightDto.FromDomainModel(flight);
                return Ok(dto);
            }
            catch (ArgumentException exception)
            {
                return Conflict(exception.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> DeleteFlight(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _flightSender.Send(new DeleteFlightCommand { Id = id }, cancellationToken);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
