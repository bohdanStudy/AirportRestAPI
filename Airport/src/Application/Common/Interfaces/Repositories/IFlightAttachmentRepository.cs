using Domain.Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces.Repositories
{
    public interface IFlightAttachmentRepository
    {
        Task<FlightAttachment> Add(FlightAttachment attachment, CancellationToken cancellationToken);
    }
}
