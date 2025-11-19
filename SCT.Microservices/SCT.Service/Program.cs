using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SCT.Common.Models;
using Serilog;
using System;
using System.Diagnostics;
using System.IO;

namespace SCT.Service
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .Build();

            var loggerConfig = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .Enrich.WithCorrelationId()
                ;

            if (Debugger.IsAttached)
            {
                loggerConfig.WriteTo
                    .Console(outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}");
            }

            Log.Logger = loggerConfig.CreateLogger();
            
            try
            {
                Log.Information("Iniciando el servicio");
                CreateHostBuilder(args).Build().Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Fallo el servicio");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .UseWindowsService()
                .UseSerilog()
                .ConfigureServices((hostContext, services) =>
                {
                    Common.Models.AppSettings appSettings = new Common.Models.AppSettings();
                    IConfigurationSection appSettingsSection = hostContext.Configuration.GetSection("AppSettings");
                    appSettingsSection.Bind(appSettings);
                    services.Configure<Common.Models.AppSettings>(appSettingsSection);

                    services.AddSingleton(typeof(Common.Models.AppSettings), appSettings);

                    var secure = new AppSecureSettings();
                    secure.Secret = Environment.GetEnvironmentVariable("Secret");
                    secure.Key = Environment.GetEnvironmentVariable("Key");
                    services.AddSingleton(secure);

                    Logic.Startup.ConfigureServices(services);

                    services.AddHostedService<CancellationWorker>();
                    services.AddHostedService<ExpirationWorker>();
                });
    }
}
