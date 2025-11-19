using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using NLog.Extensions.Logging;
using SCT.Cancelacion.Commands;
using SCT.Cancelacion.Contracts;
using SCT.Cancelacion.Models;
using SCT.CFDI;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Data;
using SCT.Logic;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace SCT.Cancelacion
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IHost _webHost;
        public static IServiceProvider ServiceProvider { get; private set; }
        public static IConfiguration Configuration { get; private set; }

        private IServiceCollection ConfigureServices()
        {
            IServiceCollection services = new ServiceCollection();

            services.AddSingleton(Configuration);
            services.AddLogging(lb => {
                lb.AddNLog();
            });
            services.AddSingleton<MainWindow, MainWindow>();
            services.AddTransient<IMainModel, MainModel>();
            services.AddTransient<IStartCommand, StartCommand>();
            services.AddTransient<IStopCommand, StopCommand>();

            AddTransients(services);
            AddSecure(services);

            return services;
        }

        private void AddTransients(IServiceCollection services)
        {
            services.AddTransient<ISCTData, SCTData>();
            services.AddTransient<IComprobanteLogic, ComprobanteLogic>();
            services.AddTransient<ISettingLogic, SettingLogic>();
            services.AddTransient<ProcesadorComprobantes, ProcesadorComprobantes>();
        }

        private void AddSecure(IServiceCollection services)
        {
            services.Configure<Common.Models.AppSettings>(Configuration.GetSection("AppSettings"));
            Common.Models.AppSettings config = new Common.Models.AppSettings();
            Configuration.GetSection("AppSettings").Bind(config);
            services.AddSingleton(config);

            var secure = new AppSecureSettings();
            secure.Secret = Environment.GetEnvironmentVariable("Secret");
            secure.Key = Environment.GetEnvironmentVariable("Key");
            services.AddSingleton(secure);
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
#if DEBUG
                .AddJsonFile("appsettings.development.json", optional: true, reloadOnChange: true)
#else
                .AddJsonFile("appsettings.production.json", optional: true, reloadOnChange: true)
#endif
            ;

            Configuration = builder.Build();
            NLog.LogManager.LoadConfiguration("nlog.config");

            ServiceProvider = ConfigureServices().BuildServiceProvider();

            _ = StartWebServerAsync();

            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
            NLog.LogManager.Shutdown();
            _webHost?.StopAsync().Wait();
        }

        private async Task StartWebServerAsync()
        {
            _webHost = Host.CreateDefaultBuilder()
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder
                        .UseKestrel()
                        .UseUrls("http://localhost:5000")
                        .Configure(app =>
                        {
                            app.UseStaticFiles(new StaticFileOptions
                            {
                                FileProvider = new PhysicalFileProvider(
                                    Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")),
                                RequestPath = ""
                            });

                            app.Run(async context =>
                            {
                                context.Response.ContentType = "text/html";
                                await context.Response.SendFileAsync(Path.Combine("wwwroot", "index.html"));
                            });
                        });
                })
                .Build();

            await _webHost.StartAsync();
        }
    }
}

