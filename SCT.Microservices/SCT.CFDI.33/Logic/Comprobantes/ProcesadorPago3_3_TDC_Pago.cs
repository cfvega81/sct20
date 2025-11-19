using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.CFDI._33.Logic.Comprobantes;

public class ProcesadorPago3_3_TDC_Pago : IProcesadorPago
{
    public Task Pagar(ComprobanteAbstract comprobante, List<PagoModel> pagos, DateTime fecha, DimensionFecha fechaInfo, string token)
    {
        comprobante.Pagos = new System.Collections.Generic.List<ComprobantePago>();
        foreach (var pago in pagos)
        {
            if (comprobante.Timbrado != null && comprobante.Timbrado.UUID != null)
            {
                comprobante.Pagos.Add(new ComprobantePago
                {
                    Descuento = 0,
                    Estatus = ComprobantePagoEstatus.Pagado,
                    FechaRegistroId = fechaInfo.DimensionFechaId,
                    HoraRegistro = DateTime.Now.TimeOfDay,
                    FechaPagoId = pago.FechaPago.DimensionFechaId,
                    Importe = pago.Importe,
                    Referencia = pago.Referencia,
                    Retenciones = pago.Retenciones,
                    Traslados = pago.Traslados,
                    Parcialidad = pago.Parcialidad,
                    SaldoAnterior = pago.SaldoAnterior,
                    SaldoNuevo = pago.SaldoNuevo,
                    Total = pago.ImportePagado,
                    Token = token,
                    UUID_Pago = comprobante.Timbrado.UUID,
                    UUID_Comprobante = pago.UUID
                });
            }
        }
        return Task.CompletedTask;
    }
}
