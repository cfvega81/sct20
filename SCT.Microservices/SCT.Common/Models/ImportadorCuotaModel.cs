using System;

namespace SCT.Common.Models;

public class ImportadorCuotaModel
{
    public bool ImportarCamion { get; set; }
    public int? CamionId { get; set; } 
    public bool ImportarSocio { get; set; }
    public int? SocioId { get; set; }
    public int? PermisoId { get; set; }
    public SocioAlianza SocioAlianza { get; set; }
    public CuotaAlianza[] Cuotas { get; set; }
}

public class SocioAlianza
{
    public string ApellidoMaterno { get; set; } 
    public string ApellidoPaterno { get; set; } 
    public string Nombre { get; set; } 
    public int SocioId { get; set; } 
    public short Estatus { get; set; } 
    public string RFC { get; set; } 
    public string Telefono { get; set; } 
}

public class CuotaAlianza
{
    public string Concepto { get; set; }
    public decimal Cantidad { get; set; }
    public int CuotaDetalleId { get; set; }
    public decimal Descuento { get; set; }
    public DateTime FechaCobro { get; set; }
    public string Referencia { get; set; }
    public short Tipo { get; set; }
}
