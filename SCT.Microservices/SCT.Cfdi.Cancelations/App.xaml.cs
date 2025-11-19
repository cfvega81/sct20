using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SCT.Cfdi.Cancelations.Commands;
using SCT.Cfdi.Cancelations.Models;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Data;
using SCT.Logic;
using System;
using System.Windows;

namespace SCT.Cfdi.Cancelations
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IHost? AppHost {  get; private set; }

        public App()
        {
            AppHost = Host.CreateDefaultBuilder()
                .ConfigureServices((hostContext, services) =>
                {
                    services.Configure<Common.Models.AppSettings>(hostContext.Configuration.GetSection("AppSettings"));
                    Common.Models.AppSettings config = new Common.Models.AppSettings();
                    hostContext.Configuration.GetSection("AppSettings").Bind(config);
                    services.AddSingleton(config);

                    var secure = new AppSecureSettings();
                    secure.Secret = Environment.GetEnvironmentVariable("Secret");
                    secure.Key = Environment.GetEnvironmentVariable("Key");
                    services.AddSingleton(secure);

		            services.AddTransient<ISCTData, SCTData>();
                    services.AddTransient<ISettingLogic, SettingLogic>();

                    services.AddTransient<MainWindowModel>();
                    services.AddTransient<RecoverXMLCommand>();
                    services.AddTransient<SelectPathCommand>();
                    services.AddTransient<VerifyCfdiStatusCommand>();
                    services.AddTransient<CancelarCFDIsCommand>();
                    services.AddTransient<CancelarNominasCommand>();
                    services.AddTransient<ObtenerNominasCommand>();

                    services.AddSingleton<MainWindow>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await AppHost!.StartAsync();

            var startupForm = AppHost.Services.GetRequiredService<MainWindow>();
            startupForm.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await AppHost!.StopAsync();
            base.OnExit(e);
        }
    }
}
