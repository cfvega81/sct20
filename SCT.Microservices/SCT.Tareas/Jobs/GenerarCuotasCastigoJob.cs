using Coravel.Invocable;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SCT.Tareas.Jobs
{
    public class GenerarCuotasCastigoJob : IInvocable
    {
        private readonly ILogger<GenerarCuotasCastigoJob> logger;
        readonly ICuotaLogic logic;
        readonly IAuthServices authServices;

        public GenerarCuotasCastigoJob(ILogger<GenerarCuotasCastigoJob> logger, ICuotaLogic logic, IAuthServices authServices)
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
                var token = await authServices.LoginService("GenerarCuotasCastigo");
                await logic.GenerarCuotasCastigo(token.Token);
                logger.LogInformation("Terminada con éxito");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Terminada con errores");
            }
        }
    }
}
