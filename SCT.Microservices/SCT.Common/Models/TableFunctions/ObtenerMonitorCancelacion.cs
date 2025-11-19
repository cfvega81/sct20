using System;

namespace SCT.Common.Models.TableFunctions
{
    public class ObtenerMonitorCancelacion
    {
        public Guid Uuid{ get; set; }
        public string Folio { get; set; }
        public string RazonSocial { get; set; }
        public string Rfc { get; set; }
        public string Estatus { get; set; }
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public int Eventos { get; set; }
    }
}
