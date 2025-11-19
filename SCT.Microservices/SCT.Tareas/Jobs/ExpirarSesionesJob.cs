using Coravel.Invocable;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using System;
using System.Threading.Tasks;

namespace SCT.Tareas.Jobs
{
    public class ExpirarSesionesJob : IInvocable
    {
        readonly ILogger<ExpirarSesionesJob> logger;
        readonly IAuthServices authServices;

        public ExpirarSesionesJob(ILogger<ExpirarSesionesJob> logger, IAuthServices authServices)
        {
            this.logger = logger;
            this.authServices = authServices;
            logger.LogInformation("Creada");
        }

        public async Task Invoke()
        {
            logger.LogInformation("Iniciada");
            try
            {
                await authServices.ExpireSessionsAsync();
                logger.LogInformation("Terminada con éxito");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Terminada con errores");
            }
        }
    }
}
