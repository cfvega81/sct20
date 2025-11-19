using System;

namespace SCT.Common.Entities
{
    public class MonitorCancelacionDetalle
    {
        /// <summary>
        /// Id para el monitor de cancelacion
        /// </summary>
        public int MonitorCancelacionDetalleId { get; set; }
        /// <summary>
        /// Uuid del comprobante a cancelar
        /// </summary>
        public Guid Uuid { get; set; }
        /// <summary>
        /// Estatus de respuesta UUID del SAT
        /// </summary>
        public string Estatus { get; set; }
        /// <summary>
        /// Acuse de respuesta del SAT
        /// </summary>
        public string AcuseSat { get; set; }
        /// <summary>
        /// Mensaje de respuesta del SAT
        /// </summary>
        public string Mensaje { get; set; }

        /// <summary>
        /// Id de Fecha de Registro
        /// </summary>
        public int FechaRegistroId { get; set; }
        /// <summary>
        /// Hora de registro
        /// </summary>
        public TimeSpan HoraRegistro { get; set; }
        /// <summary>
        /// Entidad relacion de Fecha de Registro
        /// </summary>
        public DimensionFecha FechaRegistro { get; set; }
    }
}
