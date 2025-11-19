using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class CuotasPendientesPorPagar
{
    public string RazonSocial { get; set; } = null!;

    public string Numero { get; set; } = null!;

    public int? CuotasPendientes { get; set; }

    public decimal? Total { get; set; }

    public string Tipo { get; set; } = null!;

    public int? Anio { get; set; }

    public string? Meses { get; set; }

    public int SocioId { get; set; }

    public int? CamionId { get; set; }
}
}