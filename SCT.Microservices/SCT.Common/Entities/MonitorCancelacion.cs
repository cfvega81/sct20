using System;

namespace SCT.Common.Entities
{
    /// <summary>
    /// Entidad para Monitor de Cancelacion
    /// </summary>
    public class MonitorCancelacion
    {
        /// <summary>
        /// Uuid del comprobante a cancelar
        /// </summary>
        public Guid Uuid { get; set; }
        /// <summary>
        /// Folio comercial del comprobante
        /// </summary>
        public string Folio { get; set; }
        /// <summary>
        /// Razon social del cliente
        /// </summary>
        public string RazonSocial { get; set; }
        /// <summary>
        /// R.F.C. del cliente
        /// </summary>
        public string Rfc { get; set; }
        /// <summary>
        /// Ultimo estatus de la consulta de la cancelacion
        /// </summary>
        public string Estatus { get; set; }
        /// <summary>
        /// Ultimo mensaje de la consulta de la cancelacion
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
