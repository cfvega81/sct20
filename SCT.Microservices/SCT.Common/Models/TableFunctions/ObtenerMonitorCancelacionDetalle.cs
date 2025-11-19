using System;

namespace SCT.Common.Models.TableFunctions
{
    public class ObtenerMonitorCancelacionDetalle
    {
        public string Estatus { get; set; }
        public string Mensaje { get; set; }
        public string AcuseSat{ get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
    }
}
