using Coravel;
using Coravel.Scheduling.Schedule.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Web;
using SCT.Common.Models;
using System;

namespace SCT.Tareas
{
    public class Program
    {
        static CronScheduler cron = new CronScheduler();
        static NLog.Logger logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();

        public static void Main(string[] args)
        {
            try
            {
                logger.Info("init main");
                IHost host = CreateHostBuilder(args).Build();
                host.Services.UseScheduler(scheduler =>
                {
                    scheduler.OnWorker("TareasSesion");
                    scheduler.Schedule<Jobs.ExpirarSesionesJob>().Cron(cron.ExpirarSesionesJob).PreventOverlapping("ExpirarSesionesJob");

                    //scheduler.OnWorker("TareasCuota");
                    //scheduler.Schedule<Jobs.GenerarCuotasCastigoJob>().Cron(cron.GenerarCuotasCastigo).PreventOverlapping("GenerarCuotasCastigoJob");
                    //scheduler.Schedule<Jobs.GenerarCuotasOrdinariasJob>().Cron(cron.GeneraCuotasOrdinarias).PreventOverlapping("GeneraCuotasOrdinariasJob");

                    scheduler.OnWorker("TareasComprobantes");
                    scheduler
                        .Schedule<Jobs.VerificarComprobantesEnProcesoCancelacion>()
                        .Cron(cron.VerificarComprobantesEnProcesoCancelacion)
                        .PreventOverlapping("VerificarComprobantesEnProcesoCancelacion");

                }).LogScheduledTaskProgress(host.Services.GetService<ILogger<IScheduler>>());
                host.Run();
            }
            catch (Exception ex)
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
                        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
#if DEBUG
                        .AddJsonFile("appsettings.development.json", optional: true, reloadOnChange: true)
#else
                        .AddJsonFile("appsettings.production.json", optional: true, reloadOnChange: true)
#endif
                        ;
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

                    IConfigurationSection cronSchedulerSection = hostContext.Configuration.GetSection("CronScheduler");
                    cronSchedulerSection.Bind(cron);
                    services.Configure<CronScheduler>(cronSchedulerSection);

                    services.AddSingleton(typeof(Common.Models.AppSettings), appSettings);
                    services.AddSingleton(typeof(CronScheduler), cron);

                    services.AddScheduler();

                    var secure = new AppSecureSettings();
                    secure.Secret = Environment.GetEnvironmentVariable("Secret");
                    secure.Key = Environment.GetEnvironmentVariable("Key");
                    services.AddSingleton(secure);

                    logger.Log(NLog.LogLevel.Debug, $"K:{secure.Key},S:{secure.Secret}");

                    Logic.Startup.ConfigureServices(services);

                    services.AddTransient<Jobs.GenerarCuotasOrdinariasJob>();
                    services.AddTransient<Jobs.GenerarCuotasCastigoJob>();
                    services.AddTransient<Jobs.ExpirarSesionesJob>();
                    services.AddTransient<Jobs.VerificarComprobantesEnProcesoCancelacion>();
                })
            ;
    }
}
