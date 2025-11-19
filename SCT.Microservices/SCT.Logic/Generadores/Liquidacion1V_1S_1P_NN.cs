using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Logic.Generadores
{
    internal class Liquidacion1V_1S_1P_NN : GeneradorLiquidacionAbstract
    {
        public Liquidacion1V_1S_1P_NN(ISCTData data) : base(data) { }

        protected override async Task<LiquidacionComprobanteDetalle> Execute(LiquidacionComprobanteDetalle liqcomdet, ViajesPorLiquidarModel viajeXliq, Dictionary<int, List<LiquidacionDeduccion>> dicLiqDed, decimal traslados, decimal retenciones)
        {
            var malla = calcularMallaLiquidaciones(viajeXliq.uuid_factura).First();

            var notas = obtenerNotasCreditoRelacionadas(viajeXliq.uuid_factura);

            var totalNC = notas.Sum(e => e.Importe);

            malla.nc = totalNC;
            malla.t_pagos_nc = malla.t_pago + totalNC;
            malla.t_pago_calc = malla.t_pagos_nc * malla.p_viaje;
            malla.t_pago_real = malla.t_pago_calc - totalNC;

            // Se descontará el total de la nota de credito si esta es menor igual al pago del viaje
            liqcomdet.Total = malla.t_pago_calc;
            liqcomdet.SubTotal = liqcomdet.Total / (1 + traslados - retenciones);
            liqcomdet.ImpuestosRetenidos = liqcomdet.SubTotal * retenciones;
            liqcomdet.ImpuestosTrasladados = liqcomdet.SubTotal * traslados;

            var notasId = notas.Select(e => e.NotaCreditoId).ToList();
            var notasCredito = await data.Query<NotaCredito>()
                .Where(e => notasId.Contains(e.NotaCreditoId))
                .ToListAsync();

            var resultEnumerable = notas.Select(nc =>
            {
                if (nc.PorAplicar == 0) return nc;
                var discount = malla.nc > nc.PorAplicar ? nc.PorAplicar : malla.nc;
                nc.Aplicado += discount;
                nc.PorAplicar -= discount;
                malla.nc -= discount;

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
            });

            resultEnumerable.ToList();

            return liqcomdet;
        }
    }
}
