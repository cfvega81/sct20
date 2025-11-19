using Cronos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SCT.Service
{
    public abstract class CronWorker<T> : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<T> _logger;
        private readonly TimeZoneInfo _timeZone;
        private readonly string cronExpression;
        private readonly string workerName;

        public CronWorker(IConfiguration configuration, ILogger<T> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _timeZone = TimeZoneInfo.Local;
            workerName = typeof(T).Name;

            cronExpression = configuration[$"CronJobs:{typeof(T).Name}"];
            if (string.IsNullOrWhiteSpace(cronExpression))
            {
                throw new ArgumentException($"No se encontró configuración CRON para {typeof(T).Name}.");
            }
        }

        protected abstract Task DoTask(CancellationToken stoppingToken);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Inicio del servicio {name}", workerName);
            string currentExpression = $"{DateTime.Now.Second} {cronExpression}";
            while (!stoppingToken.IsCancellationRequested)
            {
                var next = CronExpression.Parse(currentExpression, CronFormat.IncludeSeconds).GetNextOccurrence(DateTimeOffset.Now, _timeZone);
                if (next.HasValue)
                {
                    var delay = next.Value - DateTimeOffset.Now;
                    if (delay.TotalMilliseconds > 0)
                    {
                        await Task.Delay(delay, stoppingToken);
                    }

                    var correlationId = Guid.NewGuid().ToString().Split('-').Last();
                    using (LogContext.PushProperty("CorrelationId", correlationId))
                    {
                        try
                        {
                            _logger.LogInformation("Inicia ejecución de {name}", workerName);
                            await DoTask(stoppingToken);
                            _logger.LogInformation("Termina ejecución de {name}", workerName);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error en ejecución de {name}", workerName);
                        }
                        finally
                        {
                            currentExpression = $"{DateTime.Now.Second} {cronExpression}";
                        }
                    }
                }
            }
            _logger.LogInformation("Fin del servicio {name}", workerName);
        }
    }
}
