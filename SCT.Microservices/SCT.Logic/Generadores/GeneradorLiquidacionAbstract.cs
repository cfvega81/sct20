using Microsoft.EntityFrameworkCore;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Logic.Generadores
{
    internal abstract partial class GeneradorLiquidacionAbstract
    {
        public static Dictionary<Guid, Guid> dFacPag;

        protected readonly ISCTData data;

        public GeneradorLiquidacionAbstract(ISCTData data)
        {
            this.data = data;
        }

        public async Task Generar(
            ViajesPorLiquidarModel viajeXliq,
            Dictionary<Guid, Comprobante> dicComps,
            Dictionary<int, decimal> dicViajes,
            Dictionary<int, List<LiquidacionComprobanteDetalle>> dicLiqComp,
            Dictionary<int, List<LiquidacionDeduccion>> dicLiqDed
            )
        {
            if (!dicViajes.ContainsKey(viajeXliq.viaje_id))
            {
                dicViajes.Add(viajeXliq.viaje_id, 0);
            }

            if (!dicLiqComp.ContainsKey(viajeXliq.socio_id))
            {
                dicLiqComp.Add(viajeXliq.socio_id, new List<LiquidacionComprobanteDetalle>());
                dicLiqDed.Add(viajeXliq.socio_id, new List<LiquidacionDeduccion>());
            }

            // Obtener los impuestos aplicados en la factura
            if (!dicComps.ContainsKey(viajeXliq.uuid_factura))
            {
                var comp = data.Query<Comprobante>().Where(e => e.UUID == viajeXliq.uuid_factura).Include(e => e.Impuestos).FirstOrDefault();
                dicComps.Add(comp.UUID, comp);
            }

            // Obtener el viaje para determinar el porcentaje de participacion del viaje en la factura
            var viaje = data.Query<ContrareciboViajeDetalle>().Where(e => e.ContrareciboViajeDetalleId == viajeXliq.viaje_id).FirstOrDefault();
            var porcentaje_viaje = viaje.Total / dicComps[viajeXliq.uuid_factura].Total;
            dicViajes[viaje.ContrareciboViajeDetalleId] = viaje.Total;

            var liqcomdet = new LiquidacionComprobanteDetalle
            {
                ComprobantePagoId = viajeXliq.pago_id,
                ContrareciboViajeDetalleId = viajeXliq.viaje_id,
                SubTotal = viajeXliq.pago_sub_total * porcentaje_viaje,
                ImpuestosTrasladados = viajeXliq.pago_traslados * porcentaje_viaje,
                ImpuestosRetenidos = viajeXliq.pago_retenciones * porcentaje_viaje,
                Total = viajeXliq.pago_total * porcentaje_viaje,
            };

            decimal traslados = dicComps[viajeXliq.uuid_factura].Impuestos.Where(e => e.TipoImpuesto == Constants.TipoImpuesto.TRASLADO).Sum(e => e.TasaOCuota);
            decimal retenciones = dicComps[viajeXliq.uuid_factura].Impuestos.Where(e => e.TipoImpuesto == Constants.TipoImpuesto.RETENCION).Sum(e => e.TasaOCuota);

            liqcomdet = await Execute(liqcomdet, viajeXliq, dicLiqDed, traslados, retenciones);

            dicLiqComp[viajeXliq.socio_id].Add(liqcomdet);
        }

        protected List<LiquidacionCalculoMalla> calcularMallaLiquidaciones(Guid uuid)
        {
            var lista = data.ExecuteQuery<LiquidacionCalculoMalla>(sqlQuery)
                .Where(e => e.factura == uuid)
                .ToList();
            var ids = lista.Select(e => e.viaje_id);
            var qNotas = from rvnc in data.Query<RelacionViajesNotasCredito>()
                         where ids.Contains(rvnc.ContrareciboViajeDetalleId)
                         select new
                         {
                             rvnc.RelacionViajeNotaCreditoId,
                             rvnc.ContrareciboViajeDetalleId,
                             rvnc.Uuid,
                             rvnc.NotaCreditoId,
                             rvnc.Importe,
                             rvnc.Aplicado,
                             rvnc.PorAplicar
                         };

            foreach (var i in lista)
            {
                var nc = new LiquidacionCalculoNC();
                decimal totalNC = 0;
                if (!dFacPag.ContainsKey(i.factura))
                {
                    dFacPag.Add(i.factura, i.pago);
                }

                if (dFacPag[i.factura] == i.pago)
                {
                    var qnc = qNotas.Where(e => e.ContrareciboViajeDetalleId == i.viaje_id);
                    if (qnc.Any())
                    {
                        var cn = qnc.Select(e => e.Importe).First();

                        nc = new LiquidacionCalculoNC
                        {
                            Importe = cn,
                        };

                    }
                    totalNC = qNotas.Where(e => e.Uuid == i.factura).Sum(e => e.Importe);
                }
                i.nc = nc.Importe;
                i.t_pagos_nc = i.t_pago + totalNC;
                i.t_pago_calc = i.t_pagos_nc * i.p_viaje;
                i.t_pago_real = i.t_pago_calc - nc.Importe;
            }

            return lista;
        }

        protected List<RelacionViajesNotasCredito> obtenerNotasCreditoRelacionadas(Guid uuid)
        {
            var qRelacionNC = from cnc in data.Query<ComprobanteNotaCredito>().Where(e => e.Estatus == Estatus.Activa)
                              join nc in data.Query<NotaCredito>().Where(e => e.Estatus == Estatus.Activa) on cnc.NotaCreditoId equals nc.NotaCreditoId
                              join rvnc in data.Query<RelacionViajesNotasCredito>() on new { a = nc.NotaCreditoId, b = cnc.UUID_Comprobante } equals new { a = rvnc.NotaCreditoId, b = rvnc.Uuid }
                              where nc.Detalle.Any(e => e.Estatus == Estatus.Activa) && rvnc.Uuid == uuid
                              select rvnc;

            return qRelacionNC.ToList();
        }

        protected abstract Task<LiquidacionComprobanteDetalle> Execute(LiquidacionComprobanteDetalle liqcomdet, ViajesPorLiquidarModel viajeXliq, Dictionary<int, List<LiquidacionDeduccion>> dicLiqDed, decimal traslados, decimal retenciones);
    }

    internal abstract partial class GeneradorLiquidacionAbstract
    {
        string sqlQuery = @"with viajes_x_pagar as (
	select 
		cp.comprobante_pago_id pago_id, crvd.socio_id socio_id, crvd.contrarecibo_viaje_detalle_id viaje_id, c.folio f_factura, cx.folio f_pago,
		uuid_comprobante factura, uuid_pago pago, 
		c.total::numeric(18,2) t_factura, cp.total::numeric(18,2) t_pago, crvd.total::numeric(18,2) t_viaje
	from comprobantes_pago cp
		inner join comprobantes_viaje cv on cp.uuid_comprobante = cv.uuid
		inner join contrarecibos_viaje_detalle crvd on cv.contrarecibo_viaje_detalle_id = crvd.contrarecibo_viaje_detalle_id
		inner join contrarecibos_viaje crv on crvd.contrarecibo_viaje_id = crv.contrarecibo_viaje_id
		inner join comprobantes c on cp.uuid_comprobante = c.uuid
		inner join comprobantes cx on cp.uuid_pago = cx.uuid
	where 
		cp.estatus = 1
		and crvd.estatus = 1
		and crv.estatus = 1
		and c.estatus = 1
), liq_pagadas as (
	select lcd.comprobante_pago_id pago_id, lcd.contrarecibo_viaje_detalle_id viaje_id
	from liquidaciones l
		inner join liquidaciones_comprobantes lc on l.liquidacion_id = lc.liquidacion_id
		inner join liquidaciones_comprobantes_detalle lcd on lc.liquidacion_comprobante_id = lcd.liquidacion_comprobante_id
	where
		l.estatus = 1
)
select vxp.*, vxp.t_viaje / vxp.t_factura p_viaje, vxp.t_pago / vxp.t_factura p_pago
from viajes_x_pagar vxp
	left join liq_pagadas lp on vxp.pago_id = lp.pago_id
		and vxp.viaje_id = lp.viaje_id
where
		lp.viaje_id is null";
    }
}
