//using Api.Dtos;
//using Api.Modules.Errors;
//using Application.Common.Interfaces.Queries;
//using Application.Flights.Commands;
//using Domain.Flights;
//using MediatR;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace Api.Controllers
//{
//    [Route("flights")]
//    [ApiController]
//    public class FlightsController : ControllerBase
//    {
//        private readonly ISender _flightSender;
//        private readonly IFlightQueries _flightQueries;

//        public FlightsController(ISender sender, IFlightQueries flightQueries)
//        {
//            _flightSender = sender;
//            _flightQueries = flightQueries; 
//        }

//        [HttpGet]
//        public async Task<ActionResult<IReadOnlyList<FlightDto>>> GetFlights(CancellationToken cancellationToken)
//        {
//            var flights = await _flightQueries.GetAll(cancellationToken);

//            return Ok(flights.Select(FlightDto.FromDomainModel).ToList());
//        }

//        [HttpPost("/filter")]
//        public async Task<ActionResult<IReadOnlyList<FlightDto>>> FilterFlights(
//            [FromBody] FilterFlightsDto request,
//            CancellationToken cancellationToken)
//        {
//            var flights = await _flightQueries.Filter(
//                request.FlightNumber,
//                request.Destination,
//                request.DepartureDateFrom,
//                request.DepartureDateTo,
//                request.SeatsCount,
//                request.Status,
//                cancellationToken);

//            return flights.Select(FlightDto.FromDomainModel).ToList();
//        }

//        [HttpGet("{id:guid}")]
//        public async Task<ActionResult<FlightDto>> GetFlight(Guid id, CancellationToken cancellationToken)
//        {
//            var flight = await _flightQueries.GetById(new FlightId(id), cancellationToken);

//            return flight.Match<ActionResult<FlightDto>>(
//                f => FlightDto.FromDomainModel(f),
//                () => NotFound());
//        }

//        [HttpPost]
//        public async Task<ActionResult<FlightDto>> CreateFlight(
//            [FromBody] CreateFlightDto request,
//            CancellationToken cancellationToken)
//        {
//            var command = new CreateFlightCommand
//            {
//                FlightNumber = request.FlightNumber,
//                Destination = request.Destination,
//                DepartureTime = request.DepartureTime,
//                SeatsCount = request.SeatsCount,
//                Status = request.Status
//            };

//            var result = await _flightSender.Send(command, cancellationToken);

//            return result.Match<ActionResult<FlightDto>>(
//                f => CreatedAtAction(nameof(GetFlight), new { id = f.Id.Value }, FlightDto.FromDomainModel(f)),
//                e => e.ToObjectResult());
//        }

//        [HttpPut("{id:guid}")]
//        public async Task<ActionResult<FlightDto>> UpdateFlight(
//            Guid id,
//            [FromBody] UpdateFlightDto request,
//            CancellationToken cancellationToken)
//        {
//            var command = new UpdateFlightCommand
//            {
//                Id = id,
//                FlightNumber = request.FlightNumber,
//                Destination = request.Destination,
//                DepartureTime = request.DepartureTime,
//                SeatsCount = request.SeatsCount,
//                Status = request.Status
//            };

//            var result = await _flightSender.Send(command, cancellationToken);

//            return result.Match<ActionResult<FlightDto>>(
//                f => FlightDto.FromDomainModel(f),
//                e => e.ToObjectResult());
//        }

//        [HttpDelete("{id:guid}")]
//        public async Task<ActionResult> DeleteFlight(Guid id, CancellationToken cancellationToken)
//        {
//            var deleted = await _flightSender.Send(new DeleteFlightCommand { Id = id }, cancellationToken);
            
//            return deleted.Match<ActionResult>(
//                f => NoContent(),
//                e => e.ToObjectResult());
//        }
//    }
//}
