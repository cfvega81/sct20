using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Logic.Printers;

public class ProcesadorDocumentoContrarecibo : IProcesadorDocumento
{
    private readonly IViajeLogic viajeLogic;
    public ProcesadorDocumentoContrarecibo(IViajeLogic viajeLogic)
    {
        this.viajeLogic = viajeLogic;
    }

    public async Task<PrintItemResponse[]> Generate(object[] documentId, string basePath)
    {
        var lista = new List<PrintItemResponse>();
        var ids = documentId.Select(e => ((System.Text.Json.JsonElement)e).GetInt32()).ToList();
        foreach (var id in ids)
        {
            (byte[] documento, ContrareciboViaje contrarecibo) = await viajeLogic.GenerateContrareciboPrintDocument(id, basePath);
            lista.Add(new PrintItemResponse
            {
                DocumentId = id,
                ContentType = Constants.MimeTypes.PDF,
                DocumentType = PrintDocumentType.Cuota,
                Name = $"contrarecibo_viaje_{contrarecibo.Folio}-{contrarecibo.Serie}.pdf",
                Buffer = documento
            });
        }
        return lista.ToArray();
    }
}
