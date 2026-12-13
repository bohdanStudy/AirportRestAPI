using Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.Common
{
    public record SentEmail(string Subject, string Body);

    public class InMemoryEmailSendingService : IEmailSendingService
    {
        public List<SentEmail> SentEmails { get; } = new List<SentEmail>();

        public Task SendAsync(string subject, string body, CancellationToken cancellationToken)
        {
            SentEmails.Add(new SentEmail(subject, body));
            return Task.CompletedTask;
        }
    }
}
