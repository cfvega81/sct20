using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;

namespace SCT.Logic.Printers;

public class ProcesadorDocumentoCuota : IProcesadorDocumento
{
    private readonly ICuotaLogic cuotaLogic;
    public ProcesadorDocumentoCuota(ICuotaLogic cuotaLogic)
    {
        this.cuotaLogic = cuotaLogic;
    }

    public async Task<PrintItemResponse[]> Generate(object[] documentId, string basePath)
    {
        var lista = new List<PrintItemResponse>();
        var ids = documentId.Select(e => e.ToString()).ToList();
        foreach (var id in ids)
        {
            byte[] cfdi = await cuotaLogic.GenerateCuotaPrintDocument(id, basePath);
            lista.Add(new PrintItemResponse
            {
                DocumentId = id,
                ContentType = Constants.MimeTypes.PDF,
                DocumentType = PrintDocumentType.Cuota,
                Name = $"cuota_{id}.pdf",
                Buffer = cfdi
            });
        }
        return lista.ToArray();
    }
}
