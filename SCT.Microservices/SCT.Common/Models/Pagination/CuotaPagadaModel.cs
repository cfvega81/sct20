using System;

namespace SCT.Common.Models.Pagination;

public class CuotaPagadaModel
{
    public int SocioId { get; set; }
    public string RazonSocial { get; set; }
    public string Rfc { get; set; }
    public int NoCuotas { get; set; }
    public decimal Importe { get; set; }
    public Guid IdPago { get; set; }
    public int Folio { get; set; }
    public string Serie { get; set; }
}
