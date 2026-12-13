using Application.Common.Interfaces.Repositories;
using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class FlightAttachmentRepository : IFlightAttachmentRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public FlightAttachmentRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<FlightAttachment> Add(FlightAttachment attachment, CancellationToken cancellationToken)
        {
            await _dbContext.FlightAttachments.AddAsync(attachment, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return attachment;
        }
    }
}
