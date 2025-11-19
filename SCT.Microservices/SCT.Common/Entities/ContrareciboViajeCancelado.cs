using System;

namespace SCT.Common.Entities;

public class ContrareciboViajeCancelado
{
    public int ContrareciboViajeCanceladoId { get; set; }
    public int ContrareciboViajeId { get; set; }
    public int FechaCancelacionId { get; set; }
    public TimeSpan HoraCancelacion { get; set; }
    public string Motivo { get; set; }
    public string Token { get; set; }

    public ContrareciboViaje ContrareciboViaje { get; set; }
    public DimensionFecha FechaCancelacion { get; set; }
    public Session Sesion { get; set; }
}
