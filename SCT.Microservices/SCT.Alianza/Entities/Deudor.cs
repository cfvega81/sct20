using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{
public partial class Deudor
{
    public int DeudorId { get; set; }

    public int ReporteDeudorId { get; set; }

    public int SocioId { get; set; }

    public int? CamionId { get; set; }

    public string Numero { get; set; } = null!;

    public string RazonSocial { get; set; } = null!;

    public decimal Ordinaria { get; set; }

    public decimal Recargos { get; set; }

    public decimal ExtraOrdinaria { get; set; }

    public decimal NuevoIngreso { get; set; }

    public decimal FaltaAsamblea { get; set; }

    public decimal Ctm { get; set; }

    public decimal Chofer { get; set; }

    public decimal Socio { get; set; }

    public decimal Total { get; set; }

}
}