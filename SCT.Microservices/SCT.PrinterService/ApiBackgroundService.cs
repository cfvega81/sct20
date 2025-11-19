using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.Server.Kestrel;
using Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http;
using Microsoft.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;

namespace SCT.PrinterService
{
    public class ApiBackgroundService : BackgroundService
    {
        private readonly ILogger<ApiBackgroundService> logger;
        private readonly IConfiguration configuration;

        public ApiBackgroundService(ILogger<ApiBackgroundService> _logger, IConfiguration _configuration) => (logger, configuration) = (_logger, _configuration);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                CheckAndInstallCertificate();

                logger.LogInformation("Iniciando el servicio de impresión");

                PrinterSettings settings = new PrinterSettings();
                configuration.GetSection(Constants.PRINTER_SETTINGS_SECTION).Bind(settings);
               
                var builder = WebApplication.CreateBuilder();
                builder.WebHost.ConfigureKestrel((context, serverOptions) =>
                {
                    var kestrelSection = context.Configuration.GetSection(Constants.KESTREL_SECTION);
                    var certs = kestrelSection.GetSection(Constants.CERTS_DEF);
                    string thmbprn = Environment.GetEnvironmentVariable(Constants.SCTPS_THMB) ?? string.Empty;

                    serverOptions.ConfigureHttpsDefaults(listenOptions =>
                    {
                        listenOptions.ClientCertificateMode = Microsoft.AspNetCore.Server.Kestrel.Https.ClientCertificateMode.DelayCertificate;
                        X509Store store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
                        store.Open(OpenFlags.ReadOnly);
                        var cert = store.Certificates.Where(e => e.Thumbprint.ToLower() == thmbprn.ToLower()).FirstOrDefault();
                        listenOptions.ServerCertificate = cert;
                        listenOptions.CheckCertificateRevocation = false;
                    });
                });
                builder.Services.AddCors(options =>
                {
                    options.AddDefaultPolicy(
                        policy =>
                        {
                            policy.WithOrigins(settings.Origin)
                                .WithHeaders(Constants.SCT_VERSION_HEADER, HeaderNames.Authorization, HeaderNames.ContentType)
                                .WithMethods(HttpMethods.Get, HttpMethods.Post, HttpMethods.Options)
                                ;

                        });
                });
                builder.Services.AddSingleton(settings);
                builder.Services.AddSingleton<PrinterWorker>();
                builder.Services.AddControllers(options =>
                {
                    options.ModelBinderProviders.Insert(0, new JsonModelBinderProvider());
                })
                .AddJsonOptions(x =>
                {
                    x.JsonSerializerOptions.PropertyNamingPolicy = new Common.SnakeNamingPolicy();
                });

                var app = builder.Build();
                if (!app.Environment.IsDevelopment())
                {
                    app.UseHsts();
                }
                app.UseHttpsRedirection();
                app.UseRouting();
                app.UseCors();
                app.MapGet("/", () => "Servicio en ejecución");
                app.UseEndpoints(endpoints =>
                {
                    endpoints.MapControllers();
                });
                logger.LogInformation("Servicio de impresión iniciado");
                await app.RunAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el servicio de impresión: {Message}", ex.Message);
                Environment.Exit(1);
            }
        }

        private void CheckAndInstallCertificate()
        {

        }
    }
}
