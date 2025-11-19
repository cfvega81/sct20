using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace SCT.Logic.Printers
{
    public class ProcesadorDocumentoIngresoPorManejoDeCuenta : IProcesadorDocumento
    {
        private readonly IReporteLogic reportes;

        public ProcesadorDocumentoIngresoPorManejoDeCuenta(IReporteLogic reportes)
        {
            this.reportes = reportes;
        }

        public async Task<PrintItemResponse[]> Generate(object[] documentId, string basePath)
        {
            (JsonElement json, string token, string version) = ((JsonElement)documentId[0], documentId[1].ToString(), documentId[2].ToString());
            IngresoPorManejoDeCuentaRequest request = System.Text.Json.JsonSerializer.Deserialize<IngresoPorManejoDeCuentaRequest>(json.ToString());
            var result = await this.reportes.GenerarIngresosPorManejoDeCuenta(request, token, version);
            List<PrintItemResponse> lista = new List<PrintItemResponse>();
            var id = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            lista.Add(new PrintItemResponse
            {
                DocumentId = id,
                ContentType = Constants.MimeTypes.PDF,
                DocumentType = PrintDocumentType.RelacionCuotasNoPagadas,
                Name = $"rpt_ingreso_por_manejo_{id}.pdf",
                Buffer = result
            });
            return lista.ToArray();
        }
    }
}
