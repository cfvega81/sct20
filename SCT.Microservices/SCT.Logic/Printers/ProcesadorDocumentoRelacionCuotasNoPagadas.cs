using FastReport.Export.PdfSimple;
using FastReport;
using SCT.Common.Contracts;
using SCT.Common.Models;
using System;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using static SCT.Common.Constants;
using SCT.Common;

namespace SCT.Logic.Printers
{
    public class ProcesadorDocumentoRelacionCuotasNoPagadas : IProcesadorDocumento
    {
        private readonly IReporteLogic reportes;

        public ProcesadorDocumentoRelacionCuotasNoPagadas(IReporteLogic reportes)
        {
            this.reportes = reportes;    
        }

        public async Task<PrintItemResponse[]> Generate(object[] documentId, string basePath)
        {
            (JsonElement json, string token, string version) = ((JsonElement)documentId[0], documentId[1].ToString(), documentId[2].ToString());
            RelacionCuotasPendientesPorPagarRequest request = System.Text.Json.JsonSerializer.Deserialize<RelacionCuotasPendientesPorPagarRequest>(json.ToString());
            var result = await this.reportes.GenerarRelacionCuotasNoPagadasPrint(request, token, version);
		    List<PrintItemResponse> lista = new List<PrintItemResponse>();
            var id = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            lista.Add(new PrintItemResponse
            {
                DocumentId = id,
                ContentType = Constants.MimeTypes.PDF,
                DocumentType = PrintDocumentType.RelacionCuotasNoPagadas,
                Name = $"rpt_socios_deudores_{id}.pdf",
                Buffer = result
            });
            return lista.ToArray();
        }
    }
}
