using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.DynamicLinq;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Logic.Printers;

public class ProcesadorDocumentoLiquidacion : IProcesadorDocumento
{
    private readonly IComprobanteLogic comprobanteLogic;
    private readonly ILiquidacionesLogic liquidacionesLogic;
    private readonly ISCTData data;
    private readonly AppSettings appSettings;
    private readonly bool generateAll;

    public ProcesadorDocumentoLiquidacion(IComprobanteLogic comprobanteLogic, ILiquidacionesLogic liquidacionesLogic, ISCTData data, AppSettings appSettings, bool generateAll = true)
    {
        this.liquidacionesLogic = liquidacionesLogic;
        this.data = data;
        this.appSettings = appSettings;
        this.comprobanteLogic = comprobanteLogic;
        this.generateAll = generateAll;
    }

    public async Task<PrintItemResponse[]> Generate(object[] documentId, string basePath)
    {
        IProcesadorDocumento procesadorCFDI = generateAll ? new ProcesadorDocumentoCFDI_PDF(comprobanteLogic, data, appSettings) : new ProcesadorDocumentoCFDI_PRINT(comprobanteLogic, data, appSettings);

        List<PrintItemResponse> lista = new List<PrintItemResponse>();
        var ids = documentId.Select(e => int.Parse(e.ToString())).ToList();
        foreach (var id in ids)
        {
            var liquidacion = await liquidacionesLogic.GetAsync(id);
            var lcs = await data.Query<ComprobanteLiquidacion>().Where(e => e.LiquidacionId == id).ToListAsync();
            foreach (var lc in lcs)
            {
                var comprobantes = await procesadorCFDI.Generate(new[] { lc.UUID.ToString() }, basePath);
                lista.AddRange(comprobantes);
            }

            byte[] document = await liquidacionesLogic.GenerateLiquidacionesDocument(id, basePath);
            lista.Add(new PrintItemResponse
            {
                DocumentId = id,
                ContentType = Constants.MimeTypes.PDF,
                DocumentType = PrintDocumentType.CFDI_PDF,
                Name = $"Liquidacion_{liquidacion.Folio}-{liquidacion.Serie}.pdf",
                Buffer = document
            });

            var comprobante = await (from cl in data.Query<ComprobanteLiquidacion>()
                                     join c in data.Query<Comprobante>() on cl.UUID_Liquidacion equals c.UUID
                                     where cl.LiquidacionId == id
                                     select new { cl.UUID_Liquidacion, c.Folio, c.Serie, c.Cfdi }).FirstOrDefaultAsync();

            if (comprobante != null)
            {
                if (comprobante.UUID_Liquidacion.HasValue)
                {
                    document = await liquidacionesLogic.GenerateLiquidacionesComprobanteDocument(id, basePath);
                    lista.Add(new PrintItemResponse
                    {
                        DocumentId = id,
                        ContentType = Constants.MimeTypes.PDF,
                        DocumentType = PrintDocumentType.CFDI_PDF,
                        Name = $"Liquidacion_cfdi_{liquidacion.Folio}-{liquidacion.Serie}.pdf",
                        Buffer = document
                    });

                    lista.Add(new PrintItemResponse
                    {
                        DocumentId = comprobante.UUID_Liquidacion.Value,
                        ContentType = Constants.MimeTypes.XML,
                        DocumentType = PrintDocumentType.CFDI_PDF,
                        Name = $"liquidacion_cfdi_{comprobante.Folio}-{comprobante.Serie}.xml",
                        Buffer = comprobante.Cfdi
                    });
                }
            }
        }
        return lista.ToArray();
    }
}
