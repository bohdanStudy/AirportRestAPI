using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using Xunit;

namespace Tests.Common
{
    public abstract class BaseIntegrationTest : IClassFixture<IntegrationTestWebFactory>
    {
        protected readonly ApplicationDbContext Context;
        protected readonly HttpClient Client;
        protected readonly InMemoryEmailSendingService EmailSendingService;

        protected BaseIntegrationTest(IntegrationTestWebFactory factory)
        {
            var scope = factory.Services.CreateScope();
            Context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            EmailSendingService = factory.EmailSendingService;

            Client = factory.WithWebHostBuilderMock().CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(scheme: "TestScheme");
        }
    }
}
