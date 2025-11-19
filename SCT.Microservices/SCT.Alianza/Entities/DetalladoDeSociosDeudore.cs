using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class DetalladoDeSociosDeudore
{
    public string RazonSocial { get; set; } = null!;

    public string Numero { get; set; } = null!;

    public decimal Total { get; set; }

    public string Tipo { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public DateTime? Fecha { get; set; }

    public DateTime? FechaPago { get; set; }

    public string Concepto { get; set; } = null!;

    public int NumeroSocio { get; set; }

    public string EstatusSocio { get; set; } = null!;

    public int SocioId { get; set; }

    public int? CamionId { get; set; }
}
}