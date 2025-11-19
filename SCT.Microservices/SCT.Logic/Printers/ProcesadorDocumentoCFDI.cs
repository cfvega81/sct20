using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;

namespace SCT.Logic.Printers;

public class ProcesadorDocumentoCFDI : IProcesadorDocumento
{
	private readonly IComprobanteLogic comprobanteLogic;

	public ProcesadorDocumentoCFDI(IComprobanteLogic comprobanteLogic)
	{
		this.comprobanteLogic = comprobanteLogic;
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
				DocumentType = PrintDocumentType.CFDI,
                Name = $"cfdi_{comprobante.Folio}-{comprobante.Serie}.xml",
				Buffer = comprobante.Cfdi
			});
		}
		return lista.ToArray();
	}
}
