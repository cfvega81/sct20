using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Logic.Printers;

namespace SCT.Logic;

public class PrinterLogic : IPrinterLogic
{
    private readonly IComprobanteLogic comprobanteLogic;
    private readonly ISCTData data;
    private readonly ISocioLogic socioLogic;
    private readonly AppSettings appSettings;
    private readonly ICuotaLogic cuotaLogic;
    private readonly IViajeLogic viajeLogic;
    private readonly ILiquidacionesLogic liquidacionesLogic;
    private readonly IReporteLogic reporteLogic;

    public PrinterLogic(IComprobanteLogic comprobanteLogic, ISCTData data, ICuotaLogic cuotaLogic, ISocioLogic socioLogic, IViajeLogic viajeLogic, ILiquidacionesLogic liquidacionesLogic, IReporteLogic reporteLogic, AppSettings appSettings)
    {
        this.comprobanteLogic = comprobanteLogic;
        this.data = data;
        this.appSettings = appSettings;
        this.socioLogic = socioLogic;
        this.cuotaLogic = cuotaLogic;
        this.viajeLogic = viajeLogic;
        this.liquidacionesLogic = liquidacionesLogic;
        this.reporteLogic = reporteLogic;
    }

    public async Task<PrintResponse> GenerateAsync(PrintRequest request, string token, string basePath)
    {
        PrintResponse response = new PrintResponse
        {
            Action = request.Action
        };
        foreach (var item in request.Items)
        {
            IProcesadorDocumento procesador = obtenerProcesador(item.DocumentType);
            response.Items = await procesador.Generate(item.DocumentId, basePath);
        }
        if (request.Action == PrintAction.Compress)
        {
            response.Items = Compress(response.Items, basePath);
        }
        return response;
    }

    public PrintItemResponse[] Compress(PrintItemResponse[] items, string basePath)
    {
        string archive = "archivo_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".zip";
        string tempDir = appSettings.TempFolder.Replace("~", basePath);
        string fullpath = Path.Combine(tempDir, archive);
        if (File.Exists(fullpath))
        {
            File.Delete(fullpath);
        }
        string parcialDir = Path.Combine(tempDir, Guid.NewGuid().ToString());
        Directory.CreateDirectory(parcialDir);
        foreach (PrintItemResponse item in items)
        {
            string parcialpath = Path.Combine(parcialDir, item.Name);
            File.WriteAllBytes(parcialpath, item.Buffer);
        }
        ZipFile.CreateFromDirectory(parcialDir, fullpath);
        return new PrintItemResponse[1]
        {
            new PrintItemResponse
            {
                ContentType = Constants.MimeTypes.ZIP,
                Name = archive,
                Buffer = File.ReadAllBytes(fullpath)
            }
        };
    }

    public IProcesadorDocumento obtenerProcesador(PrintDocumentType documentType) =>
        documentType switch
        {
            PrintDocumentType.CFDI => new ProcesadorDocumentoCFDI(comprobanteLogic),
            PrintDocumentType.CFDI_PDF => new ProcesadorDocumentoCFDI_PDF(comprobanteLogic, data, appSettings),
            PrintDocumentType.CFDI_PRINT => new ProcesadorDocumentoCFDI_PRINT(comprobanteLogic, data, appSettings),
            PrintDocumentType.CartaCoordinado => new ProcesadorDocumentoCartaCoordinado(socioLogic),
            PrintDocumentType.Cuota => new ProcesadorDocumentoCuota(cuotaLogic),
            PrintDocumentType.Contrarecibo => new ProcesadorDocumentoContrarecibo(viajeLogic),
            PrintDocumentType.CFDI_Pago => new ProcesadorDocumentoCFDI_Pago(comprobanteLogic, data, appSettings),
            PrintDocumentType.CFDI_Pago_Print => new ProcesadorDocumentoCFDI_Pago(comprobanteLogic, data, appSettings),
            PrintDocumentType.Liquidacion => new ProcesadorDocumentoLiquidacion(comprobanteLogic, liquidacionesLogic, data, appSettings),
            PrintDocumentType.Liquidacion_Print => new ProcesadorDocumentoLiquidacion(comprobanteLogic, liquidacionesLogic, data, appSettings, false),
            PrintDocumentType.RelacionCuotasNoPagadas => new ProcesadorDocumentoRelacionCuotasNoPagadas(reporteLogic),
            PrintDocumentType.IngresosPorManejoCuenta => new ProcesadorDocumentoIngresoPorManejoDeCuenta(reporteLogic),
            _ => null,
        };
}
