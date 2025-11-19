using System;

namespace SCT.Common.Models;

public class CuotasPagadasPorCancelarModel
{
    public Guid IdPago { get; set; }
    public string Motivo { get; set; }
    public CuotaPagadaPorCancelarItemModel[] Cuotas { get; set; }
}

public class CuotaPagadaPorCancelarItemModel
{
    public int CuotaId { get; set; }
}
