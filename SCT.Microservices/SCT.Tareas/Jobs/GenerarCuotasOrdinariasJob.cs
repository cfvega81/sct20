using Coravel.Invocable;
using Coravel.Scheduling.Schedule.Interfaces;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SCT.Tareas.Jobs
{
    public class GenerarCuotasOrdinariasJob : IInvocable
    {
        private readonly ILogger<GenerarCuotasOrdinariasJob> logger;
        readonly ICuotaLogic logic;
        readonly IAuthServices authServices;

        public GenerarCuotasOrdinariasJob(ILogger<GenerarCuotasOrdinariasJob> logger, ICuotaLogic logic, IAuthServices authServices)
        {
            this.logger = logger;
            this.logic = logic;
            this.authServices = authServices;
            logger.LogInformation("Creada");
        }

        public async Task Invoke()
        {
            logger.LogInformation("Iniciada");
            try
            {

                var token = await authServices.LoginService("GenerarCuotasOrdinarias");
                await logic.GenerarCuotasOrdinaria(token.Token);
                logger.LogInformation("Terminada con éxito");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Terminada con errores");
            }
        }
    }
}
