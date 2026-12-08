using Domain.Flights;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Commands
{
    public record UploadDocumentCommand : IRequest
    {
        public required Stream FileStream { get; init; }
        public required string FileName { get; init; }
    }

    public class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand>
    {
        public async Task<Unit> Handle(
            UploadDocumentCommand request,
            CancellationToken cancellationToken)
        {
            // Implement the logic to handle the document upload
            // For example, you might want to save the file to a storage service
            // and associate it with a flight in the repository.
            // This is a placeholder for the actual implementation.

            var document = FlightAttachment

            await Task.CompletedTask;
            return Unit.Value;
        }
    }
}
