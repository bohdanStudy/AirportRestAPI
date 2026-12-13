using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class EmailSendingService : IEmailSendingService
    {
        private readonly ILogger<EmailSendingService> _logger;

        public EmailSendingService(ILogger<EmailSendingService> logger)
        {
            _logger = logger;
        }
        public Task SendAsync(string subject, string body, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Sending email with subject: {Subject}", subject);
            return Task.CompletedTask;
        }
    }
}
