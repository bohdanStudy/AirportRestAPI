using Api.Dtos;
using Application.Flights.Services.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("flights")]
    [ApiController]
    public class FlightsController : ControllerBase
    {
        private readonly IFlightService _flightService;

        public FlightsController(IFlightService flightService)
        {
            _flightService = flightService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<FlightDto>>> GetFlights(CancellationToken cancellationToken)
        {
            var flights = await _flightService.GetAllFlights(cancellationToken);
            var dtos = flights.Select(FlightDto.FromDomainModel).ToList();
            return Ok(dtos);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<FlightDto>> GetFlight(Guid id, CancellationToken cancellationToken)
        {
            var flight = await _flightService.GetFlight(id, cancellationToken);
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
            try
            {
                var flight = await _flightService.Add(
                    request.FlightNumber, request.Destination, request.DepartureTime,
                    request.SeatsCount, request.Status, cancellationToken);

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
                var flight = await _flightService.Update(
                    id, request.FlightNumber, request.Destination, request.DepartureTime,
                    request.SeatsCount, request.Status, cancellationToken);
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
            var deleted = await _flightService.Delete(id, cancellationToken);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
