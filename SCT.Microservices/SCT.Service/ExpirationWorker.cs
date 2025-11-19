using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Logic;
using System.Threading;
using System.Threading.Tasks;

namespace SCT.Service
{
    public class ExpirationWorker : CronWorker<ExpirationWorker>
    {
        private readonly IServiceScopeFactory scopeFactory;

        public ExpirationWorker(
            IConfiguration configuration,
            ILogger<ExpirationWorker> logger,
            IServiceScopeFactory scopeFactory
        ) : base(configuration, logger)
        {
            this.scopeFactory = scopeFactory;
        }

        protected override async Task DoTask(CancellationToken stoppingToken)
        {
            using var scope = scopeFactory.CreateScope();
            IAuthServices authServices = scope.ServiceProvider.GetService<IAuthServices>();
            await authServices.ExpireSessionsAsync();
        }
    }
}
