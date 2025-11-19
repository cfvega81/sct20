using System;
using System.Threading.Tasks;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface ICuotaLogic
{
	Task GenerarCuotasOrdinaria(string token);
	Task GenerarCuotasCastigo(string token);
	Task<PaginatedResponse<CuotaNoPagadaModel>> GetPaginatedAsync(PaginatedRequest request);
	Task<PaginatedResponse<CuotaPagadaModel>> GetPaginatedPagadasAsync(PaginatedRequest request);
	Task<PaginatedResponse<CuotaCanceladaModel>> GetPaginatedCanceladasAsync(PaginatedRequest request);
	Task<GenericResponse> GenerateAsync(GenerarCuotaModel model, string token);
	Task<GenericResponse> ObtenerCuotasPorPagarSocio(int socioId);
	Task<GenericResponse> ObtenerCuotasPagadasSocio(Guid idPago);
	Task<GenericResponse> ObtenerCuotasPagadasSinComprobanteSocio(int socioId);
	Task<GenericResponse> ObtenerCuotasCanceladasSocio(int socioId);
	Task<GenericResponse> PagarCuotasAsync(PagarCuotaRequest request, string token, (int, string) auth, string basePath);
	Task<GenericResponse> CancelarCuotasAsync(CuotaPorCancelarModel[] cuotas, string token, (int, string) auth);
    Task<GenericResponse> CancelaReciboCuotasPagadasAsync(ReciboCuotasPagadasPorCancelarModel cuotaPago, string token, (int, string) auth);
    Task<GenericResponse> CancelaCuotasPagadasAsync(CuotasPagadasPorCancelarModel cuotaPago, string token, (int, string) auth);
    Task<byte[]> GenerateCuotaPrintDocument(string uuid, string basePath);
}
