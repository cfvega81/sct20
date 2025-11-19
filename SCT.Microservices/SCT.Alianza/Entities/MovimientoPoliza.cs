using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class MovimientoPoliza
{
    public int MovimientoPolizaId { get; set; }

    public int PolizaId { get; set; }

    public string Identificador { get; set; } = null!;

    public string IdCuenta { get; set; } = null!;

    public string Referencia { get; set; } = null!;

    public string TipoMovto { get; set; } = null!;

    public string Importe { get; set; } = null!;

    public string IdDiario { get; set; } = null!;

    public string ImporteMe { get; set; } = null!;

    public string Concepto { get; set; } = null!;

    public string IdSegNeg { get; set; } = null!;

}
}