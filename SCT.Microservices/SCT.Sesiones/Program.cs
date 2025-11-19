using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SCT.Logic;
using NLog;
using NLog.Extensions;
using System;
using NLog.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using SCT.Sesiones.Runners;
using FastReport.Utils;

namespace SCT.Sesiones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var logger = LogManager.GetCurrentClassLogger();
            try
            {
                logger.Info("init main");

                if (args.Length == 1 || args.Length == 2)
                {
                    IHost host = CreateHostBuilder(args).Build();
                    var runner = host.Services.GetRequiredService<CreateSession>();
                    runner.Execute(args).Wait();
                }
                logger.Info("finish main");
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Programa detenido por causa de una excepción.");
                throw;
            }
            finally
            {
                LogManager.Shutdown();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    var env = hostingContext.HostingEnvironment;
                    config
                        .SetBasePath(System.IO.Directory.GetCurrentDirectory())
                        .AddUserSecrets("d1533c50-64da-4fb3-9fd6-348a87fd80eb", reloadOnChange: true)
                        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                })
                .ConfigureLogging((hostContext, loggingBuilder) =>
                {
                    loggingBuilder.ClearProviders();
                    loggingBuilder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
                    loggingBuilder.AddNLog(hostContext.Configuration);
                })
                .ConfigureServices((hostContext, services) =>
                {
                    Common.Models.AppSettings appSettings = new Common.Models.AppSettings();

                    IConfigurationSection appSettingsSection = hostContext.Configuration.GetSection("AppSettings");
                    appSettingsSection.Bind(appSettings);
                    services.Configure<Common.Models.AppSettings>(appSettingsSection);

                    services.AddSingleton(appSettings);
                    Startup.ConfigureServices(services);
                    services.AddTransient<CreateSession>();
                });
    }
}


//var config = new ConfigurationBuilder()
//    .SetBasePath(System.IO.Directory.GetCurrentDirectory())
//    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
//    .Build();

//var serviceCollection = new ServiceCollection()
//    .AddTransient<CreateSession>()
//    .AddLogging(loggingBuilder =>
//    {
//        loggingBuilder.ClearProviders();
//        loggingBuilder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
//        loggingBuilder.AddNLog(config);
//    });

//Common.Models.AppSettings appSettings = new Common.Models.AppSettings();
//IConfigurationSection appSettingsSection = config.GetSection("AppSettings");
//appSettingsSection.Bind(appSettings);
//serviceCollection.Configure<Common.Models.AppSettings>(appSettingsSection);
//serviceCollection.AddSingleton(appSettings);

//Startup.ConfigureServices(serviceCollection);

//using var servicesProvider = serviceCollection.BuildServiceProvider();
