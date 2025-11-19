using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using Spire.Pdf;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Buffers;
using System.IO.Pipelines;
using System.Text.Json;
using SCT.Common;
using Spire.Pdf.Print;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace SCT.PrinterService
{
    public class PrinterWorker
    {
        private readonly ILogger<PrinterWorker> logger;
        private readonly PrinterSettings settings;
        public PrinterWorker(ILogger<PrinterWorker> _logger, PrinterSettings _settings) => (logger, settings) = (_logger, _settings);

        public async Task<GenericResponse> Print(PrintRequest request, string token, string version, CancellationToken cancellationToken)
        {
            try
            {
                var setting = await GetSettings(token, version, cancellationToken);
                if (!setting.Status)
                    return setting;

                var printSetting = setting as GenericResponse<Setting>;
                if (printSetting == null)
                    return new GenericResponse
                    {
                        Status = false,
                        Message = "No se pudo obtener la entidad Setting"
                    };

                var psetting = printSetting.Data.Data.RootElement.GetProperty("rootElement").Deserialize<PrintSettingsModel>() ?? new PrintSettingsModel();

                var documents = await GetDocuments(request, token, version, cancellationToken);
                if (!documents.Status)
                    return documents;

                var printResponse = documents as GenericResponse<PrintResponse>;
                if (printResponse == null)
                    return new GenericResponse
                    {
                        Status = false,
                        Message = "No se pudo obtener la entidad PrintResponse"
                    };

                foreach (var item in printResponse.Data.Items)
                {
                    if (item.Buffer.Length > 0)
                    {
                        try
                        {
                            var receipts = new[] {
                                PrintDocumentType.Cuota,
                                PrintDocumentType.Contrarecibo,
                                PrintDocumentType.OrdenTrabajo,
                            };

                            PdfDocument doc = new PdfDocument();
                            doc.LoadFromBytes(item.Buffer);
                            doc.PrintSettings.PrinterName = psetting.PrinterName;
                            doc.PrintSettings.SetPaperMargins(0, 0, 0, 0);
                            doc.PrintSettings.PaperSize = PdfPaperSizes.Letter;
                            if (receipts.Contains(item.DocumentType))
                            {
                                doc.PrintSettings.Landscape = false;
                                doc.PrintSettings.SelectMultiPageLayout(2, 1, true, PdfMultiPageOrder.Vertical);
                            }
                            doc.Print();
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "Error al imprimir el documento {Name}", item.Name);
                            throw;
                        }
                    }
                }

                return new GenericResponse
                {
                    Status = true,
                    Message = "Se han enviado a impresión los documentos solicitados"
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al preparar imprsion");
                throw;
            }
        }

        public async Task<GenericResponse<string[]>> Settings2(CancellationToken cancellationToken)
        {
            var response = await Settings(cancellationToken);
            return response.Data.Printers.ToResponse();
        }

        public async Task<GenericResponse<SCT.Common.Models.PrinterSettingsResponse>> Settings(CancellationToken cancellationToken)
        {
            var installed = System.Drawing.Printing.PrinterSettings.InstalledPrinters;
            var result = new PrinterSettingsResponse();
            result.Hostname = GetHostName();
            result.Printers = new string[installed.Count];
            installed.CopyTo(result.Printers, 0);
            return result.ToResponse();
        }

        private async Task<GenericResponse> GetSettings(string token, string version, CancellationToken cancellationToken)
        {
            using var client = CreateHttpClient(token, version);

            var content = JsonContent.Create(GetHostName());

            var response = await processResponse<Setting>(await client.PostAsync($"{settings.Url}/settings", content, cancellationToken));
            return response;
        }

        private async Task<GenericResponse> GetDocuments(PrintRequest request, string token, string version, CancellationToken cancellationToken)
        {
            using var client = CreateHttpClient(token, version);
            var response = await processResponse<PrintResponse>(await client.PostAsJsonAsync($"{settings.Url}/generate", request, cancellationToken));
            return response;
        }

        public string GetHostName() {
            return Environment.MachineName;
        }

        private async Task<GenericResponse> processResponse<T>(HttpResponseMessage response)
        {
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                return new GenericResponse { Status = false, Message = response.ReasonPhrase };
            }
            if (response == null)
            {
                return new GenericResponse { Status = false, Message = "No se pudo deserializar la respuesta del servidor" };
            }
            var result = await response.Content.ReadFromJsonAsync<GenericResponse<T>>();
            if (result == null)
            {
                return new GenericResponse { Status = false, Message = "No se pudo deserializar la respuesta del servidor" };
            }
            return result;
        }

        private HttpClient CreateHttpClient(string token, string version)
        {
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            httpClientHandler.ClientCertificateOptions = ClientCertificateOption.Manual;
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            { 
                if(sslPolicyErrors != System.Net.Security.SslPolicyErrors.None)
                {
                    string chainErrors = chain.ChainElements.SelectMany(e => e.ChainElementStatus.Select(e => e)).Select(e => $"{e.Status} - {e.StatusInformation}").Aggregate((tot, cur) => $"{tot}\r{cur}");
                    logger.LogInformation($"Chain policy error = {chainErrors}");
                }
                return sslPolicyErrors == System.Net.Security.SslPolicyErrors.None;
            };

            HttpClient client = new HttpClient(httpClientHandler);
            client.DefaultRequestHeaders.Add("Authorization", token);
            client.DefaultRequestHeaders.Add("SCT-Version", version);
            return client;
        }
    }
}
