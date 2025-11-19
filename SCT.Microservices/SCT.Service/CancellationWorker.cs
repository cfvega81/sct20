using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using System.Threading;
using System.Threading.Tasks;

namespace SCT.Service
{
    public class CancellationWorker : CronWorker<CancellationWorker>
    {
        private readonly IServiceScopeFactory scopeFactory;

        public CancellationWorker(
            IConfiguration configuration,
            ILogger<CancellationWorker> logger,
            IServiceScopeFactory scopeFactory
        ) : base(configuration, logger)
        {
            this.scopeFactory = scopeFactory;
        }

        protected override async Task DoTask(CancellationToken stoppingToken)
        {
            using var scope = scopeFactory.CreateScope();
            IComprobanteLogic logic = scope.ServiceProvider.GetService<IComprobanteLogic>();
            await logic.VerificarCancelacionAsync();
        }
    }
}
