using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Domain.Flights;
using LanguageExt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Application.Flights.Commands
{
    public record UploadDocumentCommand : IRequest<Either<FlightException, FlightAttachment>>
    {
        public required Guid FlightId { get; init; }
        public required string OriginalName { get; init; }
        public required Stream Content { get; init; }
    }

    public class UploadDocumentCommandHandler :
        IRequestHandler<UploadDocumentCommand, Either<FlightException, FlightAttachment>>
    {
        private readonly IFlightRepository _flightRepository;
        private readonly IFlightAttachmentRepository _flightAttachmentRepository;
        private readonly IFileStorage _fileStorage;

        public UploadDocumentCommandHandler(IFlightRepository flightRepository, IFlightAttachmentRepository flightAttachmentRepository, IFileStorage fileStorage)
        {
            _flightRepository = flightRepository;
            _flightAttachmentRepository = flightAttachmentRepository;
            _fileStorage = fileStorage;
        }
        public async Task<Either<FlightException, FlightAttachment>> Handle(
            UploadDocumentCommand request,
            CancellationToken cancellationToken)
        {
            var flightId = new FlightId(request.FlightId);
            var flight = await _flightRepository.GetById(flightId, cancellationToken);

            return await flight.MatchAsync(
                f => UploadEntity(f.Id, request, cancellationToken),
                () => new FlightNotFoundException(flightId));
        }

        private async Task<Either<FlightException, FlightAttachment>> UploadEntity(
            FlightId flightId,
            UploadDocumentCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var attachment = FlightAttachment.New(
                    FlightAttachmentId.New(),
                    request.OriginalName,
                    flightId);

                await _flightAttachmentRepository.Add(attachment, cancellationToken);
                await _fileStorage.UploadAsync(request.Content, attachment.FilePath, cancellationToken);

                return attachment;
            }
            catch (Exception exception)
            {
                return new FlightUnhandledException(flightId, exception);
            }
        }
    }
}
