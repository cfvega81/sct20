using Microsoft.Extensions.Logging;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SCT.Sesiones.Runners
{
    internal class CreateSession
    {
        private readonly ILogger logger;
        private readonly IAuthServices authServices;

        public CreateSession(ILogger<CreateSession> logger, IAuthServices authServices)
        {
            this.logger = logger;
            this.authServices = authServices;
        }

        public async Task Execute(params string[] parameters)
        {
            try
            {
                logger.LogInformation("Se inicia actividad");

                switch (parameters[0])
                {
                    case Constants.EMAIL_MIGRATIONS:
                        await this.authServices.LoginMigration();
                        logger.LogInformation($"Se ha generado sesion para {parameters[0]}");
                        break;
                    case Constants.EMAIL_SERVICES:
                        await this.authServices.LoginService(parameters[1]);
                        logger.LogInformation($"Se ha generado sesion para {parameters[0]}");
                        break;
                    default:
                        logger.LogInformation($"No se ha generado sesion, no existe o no fue especificado.");
                        break;
                }

                logger.LogInformation("Se termina actividad");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Se ha producido un error en la actividad");
                throw;
            }
        }
    }
}
