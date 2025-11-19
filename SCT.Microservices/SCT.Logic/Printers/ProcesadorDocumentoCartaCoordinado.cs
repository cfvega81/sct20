using System;
using System.Linq;
using System.Threading.Tasks;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;

namespace SCT.Logic.Printers;

public class ProcesadorDocumentoCartaCoordinado : IProcesadorDocumento
{
    private readonly ISocioLogic socioLogic;

    public ProcesadorDocumentoCartaCoordinado(ISocioLogic socioLogic)
    {
        this.socioLogic = socioLogic;
    }

    public async Task<PrintItemResponse[]> Generate(object[] documentId, string basePath)
    {
        int socioId = documentId.Select(e => e.ToString()).Select(e => int.Parse(e)).FirstOrDefault();
        var result = await socioLogic.Letter(socioId, basePath);
        return new PrintItemResponse[]
        {
            new PrintItemResponse
            {
                DocumentId = socioId,
                ContentType = Constants.MimeTypes.PDF,
                DocumentType = PrintDocumentType.CartaCoordinado,
                Name = $"Carta_Coordinado_{socioId}.pdf",
                Buffer = result
            }
        };
    }
}
