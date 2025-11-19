using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface IViajeLogic
{
	Task<PaginatedResponse<ViajePaginated>> GetPaginatedAsync(PaginatedRequest request);
	Task<PaginatedResponse<ViajeODTPaginated>> GetPaginatedODTAsync(PaginatedRequest request);
    Task<ContrareciboViaje> RegistrarContraRecibo(ContrareciboViaje entity, string token);
    Task<ContrareciboViaje> EditarContraRecibo(ContrareciboViaje entity, string token);
    Task CancelarContraRecibo(CancelarContraReciboViajeRequest model, string token);
	Task<OperacionResponse<T>> HacerOperacionAsync<T>(OperacionEnum op, T modelo) where T : class;
	Task<BuscarContrareciboModel[]> FindAsync(BuscarContrareciboRequest request);
	Task<BuscarContrarecibo2Model[]> Find2Async(BuscarContrareciboV2Request request);
    Task<OrdenTrabajo> RegistrarOdt(OrdenTrabajo entity, string token);
    Task<(byte[], ContrareciboViaje)> GenerateContrareciboPrintDocument(int id, string basePath);
    Task<List<OrdenTrabajoModel>> ObtenerOdtClienteAsync(int id);
	Task<OrdenTrabajo> ObtenerOdtAsync(int id);
	Task<ConsultarViajeResponse<dynamic>> ConsultarAsync(ConsultarViajesRequest request);
    Task<PaginatedResponse<ContrareciboPaginated>> GetContrareciboPaginatedAsync(PaginatedRequest request);
    Task<PaginatedResponse<ContrareciboDetallePaginated>> GetContrareciboDetallePaginatedAsync(int id, PaginatedRequest request);
    Task<ContrareciboViaje> ObtenerContrareciboAsync(int id, ObtenerOptions optios);
    Task<GenericResponse> ConciliacionAsync(ConciliacionViajeRequest request);
    Task<ObtenerViajesPorNCResponse[]> ObtenerViajesporNCAsync(int notaCreditoId);
    Task LimpiarViajesporNCAsync(int notaCreditoId);
    
}
