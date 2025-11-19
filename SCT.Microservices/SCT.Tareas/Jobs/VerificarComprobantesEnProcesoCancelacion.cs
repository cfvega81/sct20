using Coravel.Invocable;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using System;
using System.Threading.Tasks;

namespace SCT.Tareas.Jobs
{
    public class VerificarComprobantesEnProcesoCancelacion : IInvocable
    {
        private readonly ILogger<VerificarComprobantesEnProcesoCancelacion> logger;
        private readonly IComprobanteLogic logic;

        public VerificarComprobantesEnProcesoCancelacion(ILogger<VerificarComprobantesEnProcesoCancelacion> logger, IComprobanteLogic logic)
        {
            this.logger = logger;
            this.logic = logic;
            logger.LogInformation("Creada");
        }

        public async Task Invoke()
        {
            logger.LogInformation("Iniciada");
            try
            {
                await logic.VerificarCancelacionAsync();
                logger.LogInformation("Terminada con éxito");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Terminada con errores");
            }
        }
    }
}
