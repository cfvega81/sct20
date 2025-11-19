using FastReport.Export.PdfSimple;
using FastReport;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SCT.Alianza.Services;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using SCT.Data;

namespace SCT.Logic
{
    public class ReportesLogic : IReporteLogic
    {
        private readonly ILogger<ReportesLogic> logger;
        private readonly ISCTData data;
        private readonly IConfiguration configuration;
        private readonly AppSettings appSettings;

        public ReportesLogic(ILogger<ReportesLogic> logger, ISCTData data, IConfiguration configuration, AppSettings appSettings)
        {
            this.appSettings = appSettings;
            this.logger = logger;
            this.data = data;
            this.configuration = configuration;
        }

        public async Task<RelacionCuotasPendientesPorPagarResponse> GenerarRelacionCuotasNoPagadas(RelacionCuotasPendientesPorPagarRequest request, string token, string version)
        {
            try
            {
                DateTime? desde = request.Desde.HasValue ? request.Desde.Value.Date : null;
                DateTime? hasta = request.Hasta.HasValue ? request.Hasta.Value.Date : null;
                if (desde.HasValue) desde = new DateTime(desde.Value.Ticks, DateTimeKind.Local);
                if (hasta.HasValue) hasta = new DateTime(hasta.Value.Ticks, DateTimeKind.Local);
                
                var result = from i in data.FnReporteSociosDeudores(request.SocioId, desde, hasta)
                             select i;

                return new RelacionCuotasPendientesPorPagarResponse
                {
                    Result = await result.ToArrayAsync()
                };
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<byte[]> GenerarRelacionCuotasNoPagadasPrint(RelacionCuotasPendientesPorPagarRequest request, string token, string version)
        {
            var directoryReports = System.IO.Directory.CreateDirectory(appSettings.ReportsFolder.Base.Replace("~\\", ""));
            var directoryTemp = System.IO.Directory.CreateDirectory($"{appSettings.TempFolder.Replace("~\\", "")}\\reportes");

            string filePath = System.IO.Path.Combine(directoryReports.FullName, appSettings.ReportsFolder.ReportesSocioDeudores);
            string tempPath = directoryTemp.FullName;

            using Report report = Report.FromFile(filePath);
            report.Dictionary.Connections[0].ConnectionString = configuration.GetSCTConnectionString();
            using PDFSimpleExport pdf = new PDFSimpleExport();
            pdf.ImageDpi = Constants.Settings.PdfImageDpi;
            report.SetParameterValue("socio", request.SocioId.HasValue ? request.SocioId.Value : System.DBNull.Value);
            report.SetParameterValue("desde", request.Desde.HasValue ? request.Desde.Value.ToShortDateString() : System.DBNull.Value);
            report.SetParameterValue("hasta", request.Hasta.HasValue ? request.Hasta.Value.ToShortTimeString() : System.DBNull.Value);
            report.Prepare();
            report.Export(pdf, $"{tempPath}\\reporte_socio_deudores{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.pdf");
            var pdfFilePath = pdf.GeneratedFiles.First();
            var pdfBuffer = await File.ReadAllBytesAsync(pdfFilePath);
            File.Delete(pdfFilePath);
            return pdfBuffer;
        }

        private async Task<ICollection<ReporteCuotaNoPagada>> obtenerCuotasPendientesAlianza(string token, string version)
        {
            var token_parts = token.Split(' ');
            var httpClient = new System.Net.Http.HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(token_parts[0], token_parts[1]);
            httpClient.DefaultRequestHeaders.Add(Constants.Headers.Version, version);
            var services = new AlianzaServices(configuration[Constants.App_Settings.SCT_AlianzaServices], httpClient);
            return await services.ReporteCuotasNoPagadasAsync();

        }

        public async Task<byte[]> GenerarIngresosPorManejoDeCuenta(IngresoPorManejoDeCuentaRequest request, string token, string version)
        {
            try
            {
                var directoryReports = System.IO.Directory.CreateDirectory(appSettings.ReportsFolder.Base.Replace("~\\", ""));
                var directoryTemp = System.IO.Directory.CreateDirectory($"{appSettings.TempFolder.Replace("~\\", "")}\\reportes");

                string filePath = System.IO.Path.Combine(directoryReports.FullName, appSettings.ReportsFolder.ReportesIngresoPorManejoDeCuenta);
                string tempPath = directoryTemp.FullName;
                using Report report = Report.FromFile(filePath);
                report.Dictionary.Connections[0].ConnectionString = configuration.GetSCTConnectionString();
                using PDFSimpleExport pdf = new PDFSimpleExport();
                pdf.ImageDpi = Constants.Settings.PdfImageDpi;
                report.SetParameterValue("fecIni", request.FechaInicial.ToString("dd/MM/yyyy"));
                report.SetParameterValue("fecFin", request.FechaFinal.ToString("dd/MM/yyyy"));
                report.Prepare();
                report.Export(pdf, $"{tempPath}\\reporte_ingreso_por_manejo_de_cuenta_{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.pdf");
                var pdfFilePath = pdf.GeneratedFiles.First();
                var pdfBuffer = await File.ReadAllBytesAsync(pdfFilePath);
                File.Delete(pdfFilePath);
                return pdfBuffer;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al generar reporte de Ingreso por Manejo de Cuenta");
                throw;
            }
        }

    }
}
