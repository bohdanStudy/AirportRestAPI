using Application.Common.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Commands
{
    public record DeleteFlightCommand : IRequest<bool>
    {
        public required Guid Id { get; init; }
    }
    public class DeleteFlightCommandHandler : IRequestHandler<DeleteFlightCommand, bool>
    {
        private readonly IFlightRepository _flightRepository;
        public DeleteFlightCommandHandler(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }
        public async Task<bool> Handle(DeleteFlightCommand request, CancellationToken cancellationToken)
        {
            var flight = await _flightRepository.GetById(request.Id, cancellationToken);
            if (flight is null)
            {
                return false;
            }
            await _flightRepository.Delete(flight, cancellationToken);
            return true;
        }
    }
}
