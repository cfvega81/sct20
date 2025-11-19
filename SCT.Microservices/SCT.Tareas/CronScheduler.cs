using System;
using System.Collections.Generic;
using System.Text;

namespace SCT.Tareas
{
    public class CronScheduler
    {
        public string GeneraCuotasOrdinarias { get; set; }
        public string GenerarCuotasCastigo { get; set; }
        public string ExpirarSesionesJob { get; set; }
        public string VerificarComprobantesEnProcesoCancelacion { get; set; }
    }
}
