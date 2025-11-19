using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;

namespace SCT.MigrarCuotas
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                IHost host = CreateHostBuilder(args).Build();
                var task = host.Services.GetService<MigrarCuotasService>().Execute();
                task.Wait();
            }
            catch (System.Exception ex)
            {
                throw;
            }
            finally
            {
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
                .ConfigureServices((hostContext, services) =>
                {
                    Common.Models.AppSettings appSettings = new Common.Models.AppSettings();

                    IConfigurationSection appSettingsSection = hostContext.Configuration.GetSection("AppSettings");
                    appSettingsSection.Bind(appSettings);
                    services.Configure<Common.Models.AppSettings>(appSettingsSection);
                    services.AddSingleton(typeof(Common.Models.AppSettings), appSettings);

                    services.AddTransient<MigrarCuotasService>();
                    services.AddTransient<DA.DABase>();
                    services.AddTransient<DA.AgregarCajasDA>();
                    services.AddTransient<DA.ObtenerCajasDA>();
                    services.AddTransient<DA.ObtenerFechaDA>();
                    services.AddTransient<BO.FaseUnoBO>();
                })
            ;
    }
}
