using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class DevolucionIva
{
    public int DevolucionIvaid { get; set; }

    public int PolizaId { get; set; }

    public string Identificador { get; set; } = null!;

    public string IdProveedor { get; set; } = null!;

    public string ImpTotal { get; set; } = null!;

    public string PorIva { get; set; } = null!;

    public string ImpBase { get; set; } = null!;

    public string ImpIva { get; set; } = null!;

    public string CausaIva { get; set; } = null!;

    public string ExentoIva { get; set; } = null!;

    public string Serie { get; set; } = null!;

    public string Folio { get; set; } = null!;

    public string Referencia { get; set; } = null!;

    public string OtrosImptos { get; set; } = null!;

    public string ImpSinRet { get; set; } = null!;

    public string Ivaretenido { get; set; } = null!;

    public string Isrretenido { get; set; } = null!;

    public string GranTotal { get; set; } = null!;

    public string EjercicioAsignado { get; set; } = null!;

    public string PeriodoAsignado { get; set; } = null!;

    public string IdCuenta { get; set; } = null!;

    public string IvapagNoAcred { get; set; } = null!;

}
}