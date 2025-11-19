using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.CFDI._40.Logic.Comprobantes;

public class ProcesadorPago4_0_TDC_Ingreso_PendientePorDefinir : IProcesadorPago
{
    public Task Pagar(ComprobanteAbstract comprobante, List<PagoModel> pagos, DateTime fecha, DimensionFecha fechaInfo, string token)
    {
        return Task.CompletedTask;
    }
}
