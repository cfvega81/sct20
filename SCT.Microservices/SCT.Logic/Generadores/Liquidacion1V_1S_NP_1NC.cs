using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Logic.Generadores
{
    internal class Liquidacion1V_1S_NP_1NC : GeneradorLiquidacionAbstract
    {
        public Liquidacion1V_1S_NP_1NC(ISCTData data) : base(data) { }
        protected override async Task<LiquidacionComprobanteDetalle> Execute(LiquidacionComprobanteDetalle liqcomdet, ViajesPorLiquidarModel viajeXliq, Dictionary<int, List<LiquidacionDeduccion>> dicLiqDed, decimal traslados, decimal retenciones)
        {
            var mallas = calcularMallaLiquidaciones(viajeXliq.uuid_factura);
            var malla = mallas.Where(e => e.viaje_id == viajeXliq.viaje_id && e.pago_id == viajeXliq.pago_id).FirstOrDefault();

            // Se descontará el total de la nota de credito si esta es menor igual al pago del viaje
            liqcomdet.Total = malla.t_pago_calc;
            liqcomdet.SubTotal = liqcomdet.Total / (1 + traslados - retenciones);
            liqcomdet.ImpuestosRetenidos = liqcomdet.SubTotal * retenciones;
            liqcomdet.ImpuestosTrasladados = liqcomdet.SubTotal * traslados;

            //Se genera la deduccion por el descuento de merma si es que tiene
            if (malla.nc > 0)
            {
                #region Obtener relacion de notas de credito 
                var qRelacionNC = from cnc in data.Query<ComprobanteNotaCredito>().Where(e => e.Estatus == Estatus.Activa)
                                  join nc in data.Query<NotaCredito>().Where(e => e.Estatus == Estatus.Activa) on cnc.NotaCreditoId equals nc.NotaCreditoId
                                  join rvnc in data.Query<RelacionViajesNotasCredito>() on new { a = nc.NotaCreditoId, b = cnc.UUID_Comprobante } equals new { a = rvnc.NotaCreditoId, b = rvnc.Uuid }
                                  where nc.Detalle.Any(e => e.Estatus == Estatus.Activa)
                                  select new { rvnc, cnc.UUID_Comprobante };
                #endregion

                var relacionNC = qRelacionNC
                    .Where(e => e.UUID_Comprobante == viajeXliq.uuid_factura && e.rvnc.ContrareciboViajeDetalleId == viajeXliq.viaje_id)
                    .Select(e => e.rvnc)
                    .FirstOrDefault();

                // Se actualiza el valor de lo aplicado y pendiente por aplicar
                relacionNC.Aplicado += malla.nc;
                relacionNC.PorAplicar -= malla.nc;

                var notaCredito = data.Query<NotaCredito>().Where(e => e.NotaCreditoId == relacionNC.NotaCreditoId).FirstOrDefault();
                dicLiqDed[viajeXliq.socio_id].Add(new LiquidacionDeduccion
                {
                    Descripcion = $"Desc. x Merma ({notaCredito.Folio}-{notaCredito.Serie})",
                    ComprobantePagoId = viajeXliq.pago_id,
                    Importe = malla.nc,
                    LiquidacionesNotaCredito = new List<LiquidacionNotaCredito>()
                            {
                                new LiquidacionNotaCredito {
                                    ContrareciboViajeDetalleId = viajeXliq.viaje_id,
                                    RelacionViajeNotaCreditoId = relacionNC.RelacionViajeNotaCreditoId,
                                    Estatus = true,
                                    Importe = malla.nc
                                }
                            }
                });
            }

            return liqcomdet;
        }
    }
}
