using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;
using SCT.Common.Models.TableFunctions;

namespace SCT.Common.Contracts;

public interface IComprobanteLogic
{
    Task<GenericResponse> GenerarAsync(GenerarComprobanteModel model, string token, string basePath);
    Task<GenericResponse> GenerarCartaPorteAsync(GenerarCartaPorteModel model, string token, string basePath);
    Task<GenericResponse> GenerarNotaCreditoAsync(GenerarNotaCreditoModel model, string token, string basePath);
    Task<GenericResponse> CancelarAsync(CancelarComprobanteModel model, string token, (int, string) auth, string basePath);
    Task<GenericResponse> CancelarPagoAsync(CancelarComprobanteModel model, string token, (int, string) auth, string basePath);
    Task<GenericResponse> VerificarCancelacionAsync();
	Task<PaginatedResponse<ComprobanteNewModel>> GetPaginatedAsync(PaginatedRequest request);
	Task<PaginatedResponse<ComprobanteModel>> ExportAsync(PaginatedRequest request);
	Task<PaginatedResponse<ComprobanteModel>> GetPaginatedCanceladasAsync(PaginatedRequest request);
	Task<PaginatedResponse<object>> GetPaginatedNCAsync(PaginatedRequest request);
    Task<GenericResponse> GetDetailAsync(Guid uuid);
	IAsyncEnumerable<(string, Comprobante)> ObtenerCFDIs(string[] ids);
	Task<byte[]> GenerateCFDIPrintDocument(Comprobante comprobante, string basePath);
	Task<byte[]> GenerateCFDIPagoPrintDocument(Comprobante comprobante, string basePath);
    Task<bool> EnviarComprobantes(Guid[] uuids, string token, string basePath);
	Task<BuscarComprobanteResponse[]> BuscarAsync(BuscarComprobanteRequest request, string token);
    Task<PagarComprobanteResponse> PagarAsync(PagarComprobanteModel model, string token, string basePath);
    Task<ObtenerPagosComprobanteResponse> ObtenerPagosComprobanteAsync(Guid uuid, string token);
    Task<BuscarNCResponse[]> BuscarNCAsync(BuscarNCRequest request, string token);
    Task<PaginatedResponse<ObtenerMonitorCancelacion>> ObtenerMonitorCancelacion(PaginatedRequest request);
    Task<IList<ObtenerMonitorCancelacionDetalle>> ObtenerMonitorCancelacionDetalle(Guid uuid);
    Task<GenericResponse> RetryCancel(Guid uuid);
    Task<RelacionarViajeResponse> RelacionarViaje(RelacionarViajeRequest model, string token);
}
