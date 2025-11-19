using SCT.Common.Models;
using System;
using System.Text.Json;

namespace SCT.Common.Entities;

public class SocioTarea
{
    public int SocioTareaId { get; set; }
    public int SocioId { get; set; }
    public TipoTareaSocio TipoTarea { get; set; }
    public JsonDocument Datos { get; set; }
    public byte[] Documentos { get; set; }
    public int FechaRegistroId { get; set; }
    public TimeSpan HoraRegistro { get; set; }
    public string Token { get; set; }
    public int? FechaActualizacionId { get; set; }
    public TimeSpan? HoraActualizacion { get; set; }
    public string TokenActualizacion { get; set; }

    public virtual DimensionFecha FechaRegistro { get; set; }
    public virtual Session Sesion { get; set; }
    public virtual DimensionFecha FechaActualizacion { get; set; }
    public virtual Session SesionActualizacion { get; set; }
}
