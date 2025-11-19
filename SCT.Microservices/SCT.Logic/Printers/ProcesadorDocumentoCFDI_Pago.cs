using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;

namespace SCT.Logic.Printers;

public class ProcesadorDocumentoCFDI_Pago : IProcesadorDocumento
{
    private readonly IComprobanteLogic comprobanteLogic;

    private readonly ISCTData data;

    private readonly AppSettings appSettings;

    public ProcesadorDocumentoCFDI_Pago(IComprobanteLogic comprobanteLogic, ISCTData data, AppSettings appSettings)
    {
        this.comprobanteLogic = comprobanteLogic;
        this.data = data;
        this.appSettings = appSettings;
    }

    public async Task<PrintItemResponse[]> Generate(object[] documentId, string basePath)
    {
        List<PrintItemResponse> lista = new List<PrintItemResponse>();
        string[] ids = documentId.Select((object e) => e.ToString()).ToArray();
        await foreach (var (uuid, comprobante) in comprobanteLogic.ObtenerCFDIs(ids))
        {
            lista.Add(new PrintItemResponse
            {
                DocumentId = uuid,
                ContentType = Constants.MimeTypes.XML,
                DocumentType = PrintDocumentType.CFDI_PDF,
                Name = $"cfdi_{comprobante.Folio}-{comprobante.Serie}.xml",
                Buffer = comprobante.Cfdi
            });
            byte[] cfdi = await comprobanteLogic.GenerateCFDIPagoPrintDocument(comprobante, basePath);
            lista.Add(new PrintItemResponse
            {
                DocumentId = uuid,
                ContentType = Constants.MimeTypes.PDF,
                DocumentType = PrintDocumentType.CFDI_PDF,
                Name = $"pago_{comprobante.Folio}-{comprobante.Serie}.pdf",
                Buffer = cfdi
            });
        }
        return lista.ToArray();
    }
}

public class ProcesadorDocumentoCFDI_PagoPrint : IProcesadorDocumento
{
    private readonly IComprobanteLogic comprobanteLogic;

    private readonly ISCTData data;

    private readonly AppSettings appSettings;

    public ProcesadorDocumentoCFDI_PagoPrint(IComprobanteLogic comprobanteLogic, ISCTData data, AppSettings appSettings)
    {
        this.comprobanteLogic = comprobanteLogic;
        this.data = data;
        this.appSettings = appSettings;
    }

    public async Task<PrintItemResponse[]> Generate(object[] documentId, string basePath)
    {
        List<PrintItemResponse> lista = new List<PrintItemResponse>();
        string[] ids = documentId.Select((object e) => e.ToString()).ToArray();
        await foreach (var (uuid, comprobante) in comprobanteLogic.ObtenerCFDIs(ids))
        {
            byte[] cfdi = await comprobanteLogic.GenerateCFDIPagoPrintDocument(comprobante, basePath);
            lista.Add(new PrintItemResponse
            {
                DocumentId = uuid,
                ContentType = Constants.MimeTypes.PDF,
                DocumentType = PrintDocumentType.CFDI_PDF,
                Name = $"pago_{comprobante.Folio}-{comprobante.Serie}.pdf",
                Buffer = cfdi
            });
        }
        return lista.ToArray();
    }
}
