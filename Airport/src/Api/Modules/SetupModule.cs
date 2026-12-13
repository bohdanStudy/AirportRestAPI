using Api.Modules.Errors;

namespace Api.Modules
{
    public static class SetupModule
    {
        public static void SetupServices(this IServiceCollection services)
        {
            services.AddControllers(options => options.Filters.Add<ValidationExceptionFilter>());
            services.AddCors();

            services.AddControllers(options =>
            {
                options.Filters.Add<ValidationExceptionFilter>();
                options.Filters.Add<EmptyGuidFilter>();
            });
        }
        private static void AddCors(this IServiceCollection services)
        {
            services.AddCors(options =>
                options.AddDefaultPolicy(policy =>
                    policy.SetIsOriginAllowed(_ => true)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials()));
        }
    }
}
