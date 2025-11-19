using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.CFDI._40.Logic.Comprobantes;

public class ProcesadorPago4_0_TDC_Nomina_PagoUnaExhibicion : IProcesadorPago
{
    public Task Pagar(ComprobanteAbstract comprobante, List<PagoModel> pagos, DateTime fecha, DimensionFecha fechaInfo, string token)
    {
        Models.v4_0.Comprobante comp40 = (Models.v4_0.Comprobante)comprobante;

        //foreach (var pago in pagos)
        //{
        //    if (comp40.Resultado != null && comp40.Resultado.UUID != null)
        //    {
        //        comp40.Pagos.Add(new ComprobantePago
        //        {
        //            Descuento = comp40.Saldo.Descuento,
        //            Estatus = ComprobantePagoEstatus.Pagado,
        //            FechaRegistroId = fechaInfo.DimensionFechaId,
        //            HoraRegistro = fecha.TimeOfDay,
        //            FechaPagoId = pago.FechaPago.DimensionFechaId,
        //            Importe = comp40.Saldo.SubTotal,
        //            Referencia = pago.Referencia,
        //            Retenciones = comp40.Saldo.ImpuestosRetenidos,
        //            Traslados = comp40.Saldo.ImpuestosTrasladados,
        //            Parcialidad = 1,
        //            SaldoAnterior = comp40.Saldo.SubTotal,
        //            SaldoNuevo = 0,
        //            Total = comp40.Saldo.Total,
        //            Token = token,
        //            UUID_Pago = comp40.Resultado.UUID,
        //            UUID_Comprobante = comp40.Resultado.UUID
        //        });
        //    }
        //}
        return Task.CompletedTask;
    }
}
