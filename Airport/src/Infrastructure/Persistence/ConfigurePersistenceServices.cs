using Application.Common.Interfaces;
using Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public static class ConfigurePersistenceServices
    {
        public static void AddPersistenceServices(this IServiceCollection services)
        {
            services.AddRepositories();
        }
        private static void AddRepositories(this IServiceCollection services)
        {
            services.AddSingleton<IFlightRepository, FlightRepository>();
        }
    }
}
