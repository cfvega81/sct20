using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Logic.Generadores
{
    internal class LiquidacionNV_NS_NP_NN : GeneradorLiquidacionAbstract
    {
        public LiquidacionNV_NS_NP_NN(ISCTData data) : base(data) { }

        protected override async Task<LiquidacionComprobanteDetalle> Execute(LiquidacionComprobanteDetalle liqcomdet, ViajesPorLiquidarModel viajeXliq, Dictionary<int, List<LiquidacionDeduccion>> dicLiqDed, decimal traslados, decimal retenciones)
        {
            var mallas = calcularMallaLiquidaciones(viajeXliq.uuid_factura).Where(e => e.viaje_id == viajeXliq.viaje_id).ToList();

            var notas = obtenerNotasCreditoRelacionadas(viajeXliq.uuid_factura).Where(e => e.ContrareciboViajeDetalleId == viajeXliq.viaje_id).ToList();

            var totalNC = notas.Sum(e => e.Importe);

            mallas.Where(e => e.pago == viajeXliq.uuid_pago)
                .Select(e =>
                {
                    if (e.nc == 0) return e;
                    e.nc = totalNC;
                    return e;
                }).ToList();

            var notasId = notas.Select(e => e.NotaCreditoId).ToList();
            var notasCredito = await data.Query<NotaCredito>()
                .Where(e => notasId.Contains(e.NotaCreditoId))
                .ToListAsync();

            notas.Where(e => e.ContrareciboViajeDetalleId == viajeXliq.viaje_id).Select(nc =>
            {
                var m_nc = mallas.Sum(e => e.nc);
                if (nc.PorAplicar == 0 || m_nc == 0) return nc;
                var discount = m_nc > nc.PorAplicar ? nc.PorAplicar : m_nc;
                nc.Aplicado += discount;
                nc.PorAplicar -= discount;
                mallas = mallas.Select(m =>
                {
                    m.nc -= discount > m.nc ? m.nc : discount;
                    return m;
                }).ToList();

                var notaCredito = notasCredito.Where(e => e.NotaCreditoId == nc.NotaCreditoId).FirstOrDefault();
                dicLiqDed[viajeXliq.socio_id].Add(new LiquidacionDeduccion
                {
                    Descripcion = $"Desc. x Merma ({notaCredito.Folio}-{notaCredito.Serie})",
                    ComprobantePagoId = viajeXliq.pago_id,
                    Importe = discount,
                    LiquidacionesNotaCredito = new List<LiquidacionNotaCredito>()
                        {
                            new LiquidacionNotaCredito {
                                ContrareciboViajeDetalleId = viajeXliq.viaje_id,
                                RelacionViajeNotaCreditoId = nc.RelacionViajeNotaCreditoId,
                                Estatus = true,
                                Importe = discount
                            }
                        }
                });

                return nc;
            }).ToList();

            // Se descontará el total de la nota de credito si esta es menor igual al pago del viaje
            liqcomdet.Total = mallas.Where(e => e.pago == viajeXliq.uuid_pago).Sum(m => m.t_pago_calc);
            liqcomdet.SubTotal = liqcomdet.Total / (1 + traslados - retenciones);
            liqcomdet.ImpuestosRetenidos = liqcomdet.SubTotal * retenciones;
            liqcomdet.ImpuestosTrasladados = liqcomdet.SubTotal * traslados;

            return liqcomdet;
        }
    }
}

