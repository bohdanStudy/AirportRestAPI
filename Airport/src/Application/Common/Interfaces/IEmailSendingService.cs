using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces
{
    public interface IEmailSendingService
    {
        Task SendAsync(string subject, string body, CancellationToken cancellationToken);
    }
}
