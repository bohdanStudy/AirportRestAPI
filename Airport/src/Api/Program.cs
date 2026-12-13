using Api.Modules;
using Api.Settings;
using Application;
using Infrastructure;

namespace Api
{
    public partial class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.SetupServices();
            builder.Services.Configure<UploadSettings>(
                builder.Configuration.GetSection(UploadSettings.SectionName));
            builder.Services.AddApplicationServices();
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            await app.InitialiseDatabaseAsync();

            app.UseCors();
            app.MapControllers();
            app.Run();
        }
    }
    public partial class Program { }
}
