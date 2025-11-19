using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Web;
using System;

namespace SCT.CorregirPlacas
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            var logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();
            try
            {
                logger.Info("init main");
                IHost host = CreateHostBuilder(args).Build();
                var task = host.Services.GetService<CorrectorBackgroundService>().RunAsync();
                task.Wait();
            }
            catch (System.Exception ex)
            {
                logger.Error(ex, "Stopped by exception");
                throw;
            }
            finally
            {
                NLog.LogManager.Shutdown();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    var env = hostingContext.HostingEnvironment;
                    config
                        .AddUserSecrets("d1533c50-64da-4fb3-9fd6-348a87fd80eb", reloadOnChange: true)
                        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                })
                .ConfigureLogging((hostContext, logging) =>
                {
                    logging.ClearProviders();
                    logging.SetMinimumLevel(LogLevel.Trace);
                })
                .UseNLog()
                .ConfigureServices((hostContext, services) =>
                {
                    Common.Models.AppSettings appSettings = new Common.Models.AppSettings();

                    IConfigurationSection appSettingsSection = hostContext.Configuration.GetSection("AppSettings");
                    appSettingsSection.Bind(appSettings);
                    services.Configure<Common.Models.AppSettings>(appSettingsSection);
                    services.AddSingleton(typeof(Common.Models.AppSettings), appSettings);

                    Data.Startup.ConfigureServices(services);
                    services.AddTransient<CorrectorBackgroundService>();
                })
            ;
    }
}

