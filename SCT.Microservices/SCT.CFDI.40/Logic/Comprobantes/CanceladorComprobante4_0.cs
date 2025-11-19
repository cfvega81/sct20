using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.CFDI;
using SCT.Common.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using v40 = SCT.CFDI.Models.v4_0;

namespace SCT.CFDI._40.Logic.Comprobantes;

public class CanceladorComprobante4_0 : ICanceladorComprobante
{                  
    private readonly ISCTData data;
    private readonly ContableModel contable;
    private readonly ILogger logger;
    public CanceladorComprobante4_0(ISCTData data, ContableModel contable, ILogger logger)
    {
        this.data = data;
        this.contable = contable;
        this.logger = logger;
    }

    public string Version { get { return Constants.CFDI.VER_4_0.VER; } }

    public async IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha)> Cancelar(CancelarComprobanteModel model, string token)
    {
        DateTime fecha = DateTime.Now;
        DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
        List<Guid> uuids = model.Detalle.Select((e) => e.Uuid).ToList();
        foreach (Comprobante comprobanteInfo in await (from e in data.Query<Comprobante>()
                                                       where uuids.Contains(e.UUID)
                                                       select e).ToListAsync())
        {
            if (comprobanteInfo.Estatus != ComprobanteEstatus.EnProcesoCancelacion)
            {
                await puedeCancelar(comprobanteInfo);

                comprobanteInfo.RecoverCFDI();
                ComprobanteAbstract comprobante = comprobanteInfo.ComprobanteCfdi;
                comprobante.Timbrado = new ResultadoTimbrado
                {
                    UUID = comprobanteInfo.UUID
                };
                yield return (comprobante, fecha, fechaInfo);
            }
        }
    }

    private async Task puedeCancelar(Comprobante comprobante)
    {
        if (contable.SerieNotaCredito != comprobante.Serie)
            return;

        var q = from cnc in data.Query<ComprobanteNotaCredito>()
                join rvnc in data.Query<RelacionViajesNotasCredito>() on cnc.NotaCreditoId equals rvnc.NotaCreditoId
                join lnc in data.Query<LiquidacionNotaCredito>() on rvnc.RelacionViajeNotaCreditoId equals lnc.RelacionViajeNotaCreditoId
                join l in data.Query<Liquidacion>() on lnc.LiquidacionId equals l.LiquidacionId
                where 
                    l.Estatus == Estatus.Activa
                    && cnc.Estatus == Estatus.Activa
                    && lnc.Estatus
                    && cnc.UUID_NotaCredito == comprobante.UUID
                select l.Folio + "-" +  l.Serie;

        if (await q.AnyAsync())
        {
            var folio = await q.FirstOrDefaultAsync();
            throw new Exception($"No se puede cancelar la nota de crédito debido a que tiene una liquidacion generada: {folio}");
        }
    }

    public async IAsyncEnumerable<(Comprobante, ComprobanteAbstract, DateTime, DimensionFecha)> VerificarCancelacion()
    {
        logger.LogInformation("Obteniendo comprobantes pendientes de cancelar.");
        DateTime fecha = DateTime.Now;
        DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
        foreach (Comprobante comprobanteInfo in await (from e in data.Query<Comprobante>()
                                                       where e.Estatus == ComprobanteEstatus.EnProcesoCancelacion
                                                       select e).ToListAsync())
        {
            comprobanteInfo.RecoverCFDI();
            v40.Comprobante comprobante = comprobanteInfo.ComprobanteCfdi;
            comprobante.Timbrado = new ResultadoTimbrado
            {
                UUID = comprobanteInfo.UUID
            };
            yield return (comprobanteInfo, comprobante, fecha, fechaInfo);
        }
    }
}
