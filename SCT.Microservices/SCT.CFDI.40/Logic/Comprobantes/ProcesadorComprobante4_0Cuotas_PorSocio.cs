using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;

namespace SCT.CFDI._40.Logic.Comprobantes
{
    public class ProcesadorComprobante4_0Cuotas_PorSocio : ProcesadorComprobanteCuotaBase
    {
        public ProcesadorComprobante4_0Cuotas_PorSocio(ISCTData data)
        {
            TipoDocumento = TipoDocumento.Cuotas;
            Cardinalidad = Common.Models.Cardinalidad.Uno;
            this.data = data;
        }

        public override IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Generar(GenerarComprobanteModel model, ContableModel contable, GeneralesModel generales, string token)
        {
            var ids = model.IdsParaTimbrar.ToList();
            var qC = from cpd in data.ObtenerCuotasPagadasDetalle()
                     join c in data.Query<Cuota>() on cpd.CuotaId equals c.CuotaId
                     join s in data.Query<Socio>() on c.SocioId equals s.SocioId
                     where ids.Contains(c.CuotaId)
                     select new
                     {
                         s,
                         c,
                         cpd = new CuotaPagadaDetalleSinComprobanteModel
                         {
                             Concepto = cpd.Concepto,
                             CuotaId = cpd.CuotaId,
                             Descuento = cpd.Descuento,
                             Fecha = cpd.Fecha,
                             FechaId = cpd.FechaId,
                             IdPago = cpd.IdPago,
                             Importe = cpd.Importe,
                             Numero = cpd.Numero,
                             Pagado = cpd.Pagado,
                             PermisoId = cpd.PermisoId,
                             PorPagar = cpd.PorPagar,
                             SocioId = cpd.SocioId
                         }
                     };
            return ProcesarCuota(async () => (await qC.ToListAsync()).GroupBy(k => k.s, v => new ItemCuotaComprobante { Cuota = v.c, CuotaPagada = v.cpd }), model, contable, generales, token);
        }
    }
}
