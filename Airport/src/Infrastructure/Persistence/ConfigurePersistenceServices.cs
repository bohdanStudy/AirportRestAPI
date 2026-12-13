using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public static class ConfigurePersistenceServices
    {
        public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
            dataSourceBuilder.EnableDynamicJson();
            var dataSource = dataSourceBuilder.Build();

            services.AddDbContext<ApplicationDbContext>(options => options
                .UseNpgsql(
                    dataSource,
                    builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
                .UseSnakeCaseNamingConvention()
                .ConfigureWarnings(warnings =>
                {
                    warnings.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning);
                    warnings.Ignore(RelationalEventId.PendingModelChangesWarning);
                }));

            services.AddScoped<ApplicationDbContextInitialiser>();
            services.AddRepositories();
        }

        private static void AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<FlightRepository>();
            services.AddScoped<IFlightRepository>(provider => provider.GetRequiredService<FlightRepository>());
            services.AddScoped<IFlightQueries>(provider => provider.GetRequiredService<FlightRepository>());

            services.AddScoped<PilotRepository>();
            services.AddScoped<IPilotRepository>(provider => provider.GetRequiredService<PilotRepository>());
            services.AddScoped<IPilotQueries>(provider => provider.GetRequiredService<PilotRepository>());

            services.AddScoped<PlaneRepository>();
            services.AddScoped<IPlaneRepository>(provider => provider.GetRequiredService<PlaneRepository>());
            services.AddScoped<IPlaneQueries>(provider => provider.GetRequiredService<PlaneRepository>());

            services.AddScoped<IFlightAttachmentRepository, FlightAttachmentRepository>();
            services.AddScoped<ITransactionManager, TransactionManager>();


        }
    }
}
