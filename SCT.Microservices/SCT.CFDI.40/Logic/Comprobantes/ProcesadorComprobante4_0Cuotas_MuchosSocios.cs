using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using ent = SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;

namespace SCT.CFDI._40.Logic.Comprobantes
{
    public class ProcesadorComprobante4_0Cuotas_MuchosSocios : ProcesadorComprobanteCuotaBase
    {
        public ProcesadorComprobante4_0Cuotas_MuchosSocios(ISCTData data)
        {
            TipoDocumento = TipoDocumento.Cuotas;
            Cardinalidad = Common.Models.Cardinalidad.Muchos;
            this.data = data;
        }

        public override IAsyncEnumerable<(ComprobanteAbstract, DateTime, ent.DimensionFecha, ent.FolioDetalle)> Generar(GenerarComprobanteModel model, ContableModel contable, GeneralesModel generales, string token)
        {
            var ids = model.IdsParaTimbrar.ToList();
            var qC = from cpd in data.ObtenerCuotasPagadasDetalleSinComprobante()
                     join c in data.Query<ent.Cuota>() on cpd.CuotaId equals c.CuotaId
                     join s in data.Query<ent.Socio>() on c.SocioId equals s.SocioId
                     where ids.Contains(c.SocioId)
                     select new { s, c, cpd };
            qC.Select(e => e.cpd).ToDictionary(e => e.CuotaId, e => e);
            return ProcesarCuota(async () => (await qC.ToListAsync()).GroupBy(k => k.s, v => new ItemCuotaComprobante { Cuota = v.c, CuotaPagada = v.cpd }), model, contable, generales, token);
        }
    }
}
