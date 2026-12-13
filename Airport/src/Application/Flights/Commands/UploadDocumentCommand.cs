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
        private readonly ITransactionManager _transactionManager;

        public UploadDocumentCommandHandler(
            IFlightRepository flightRepository, 
            IFlightAttachmentRepository flightAttachmentRepository, 
            IFileStorage fileStorage, 
            ITransactionManager transactionManager)
        {
            _flightRepository = flightRepository;
            _flightAttachmentRepository = flightAttachmentRepository;
            _fileStorage = fileStorage;
            _transactionManager = transactionManager;
        }
        public async Task<Either<FlightException, FlightAttachment>> Handle(
            UploadDocumentCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var flightId = new FlightId(request.FlightId);
                var flight = await _flightRepository.GetById(flightId, cancellationToken);

                return await flight.MatchAsync(
                    f => UploadEntity(f.Id, request, cancellationToken),
                    () => new FlightNotFoundException(flightId));
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                return new FlightUnhandledException(new FlightId(request.FlightId), exception);
            }
        }

        private async Task<Either<FlightException, FlightAttachment>> UploadEntity(
            FlightId flightId, UploadDocumentCommand request, CancellationToken cancellationToken)
        {
            await using var transaction = await _transactionManager.BeginAsync(cancellationToken);
            try
            {
                var attachment = FlightAttachment.New(
                    FlightAttachmentId.New(), request.OriginalName, flightId);

                await _flightAttachmentRepository.Add(attachment, cancellationToken);
                await _fileStorage.UploadAsync(request.Content, attachment.FilePath, cancellationToken);

                await transaction.CommitAsync(cancellationToken);
                return attachment;
            }
            catch (OperationCanceledException)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            catch (Exception exception)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new FlightUnhandledException(flightId, exception);
            }
        }
    }
}
