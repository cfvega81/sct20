using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;

namespace SCT.Logic.Printers;

public class ProcesadorDocumentoCFDI_PRINT : IProcesadorDocumento
{
	private readonly IComprobanteLogic comprobanteLogic;
	private readonly ISCTData data;
	private readonly AppSettings appSettings;

	public ProcesadorDocumentoCFDI_PRINT(IComprobanteLogic comprobanteLogic, ISCTData data, AppSettings appSettings)
	{
		this.comprobanteLogic = comprobanteLogic;
		this.data = data;
		this.appSettings = appSettings;
	}

	public async Task<PrintItemResponse[]> Generate(object[] documentId, string basePath)
	{
		List<PrintItemResponse> lista = new List<PrintItemResponse>();
		string[] ids = documentId.Select((object e) => e.ToString()).ToArray();
		await foreach ((string, Comprobante) item in comprobanteLogic.ObtenerCFDIs(ids))
		{
			string uuid = item.Item1;
			Comprobante comprobante = item.Item2;
			byte[] cfdi = await comprobanteLogic.GenerateCFDIPrintDocument(comprobante, basePath);
			lista.Add(new PrintItemResponse
			{
				DocumentId = uuid,
				ContentType = Constants.MimeTypes.PDF,
				DocumentType = PrintDocumentType.CFDI_PDF,
                Name = $"factura_{comprobante.Folio}-{comprobante.Serie}.pdf",
                Buffer = cfdi
			});
		}
		return lista.ToArray();
	}
}
