using Application.Common.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure
{
    public static class ConfigureInfrastructureServices
    {
        public static void AddInfrastructureServices(this IServiceCollection
        services, IConfiguration configuration)
        {
            services.AddPersistenceServices(configuration);
            services.AddScoped<IEmailSendingService, EmailSendingService>();
            services.AddScoped<IFileStorage, FileStorage>();
        }
    }
}
