
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace Chapter15
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


            #region HealthChecks

            builder. Services.AddHealthChecks()
               .AddNpgSql(connectionString)
               .AddRedis(builder.Configuration.GetConnectionString("RedisConnection"));

            builder.Services
                .AddHealthChecksUI()
                .AddInMemoryStorage();

            #endregion


            builder.Services.AddOpenTelemetryServices(builder.Configuration);
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }


            app
                .UseRouting()
                .UseEndpoints(config =>
                {
                    config.MapHealthChecks("/healthz", new HealthCheckOptions
                    {
                        Predicate = _ => true,
                        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
                    });
                });


            app.UseAuthorization();

            app.MapHealthChecks("/health");
            app.MapHealthChecksUI();
            app.MapControllers();

            app.Run();
        }
    }
}
