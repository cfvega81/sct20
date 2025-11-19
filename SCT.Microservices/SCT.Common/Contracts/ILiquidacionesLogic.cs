using SCT.Common.Models.Pagination;
using SCT.Common.Models;
using System.Threading.Tasks;
using SCT.Common.Entities;

namespace SCT.Common.Contracts
{
    public interface ILiquidacionesLogic
    {
        Task<PaginatedResponse<LiquidacionPaginated>> GetPaginatedAsync(PaginatedRequest request);
        Task<GenericResponse> GenerarAsync(GenerarLiquidacionesRequest model, string token, string basePath);
        Task<GenericResponse> BusquedaAsync(BusquedaLiquidacionesRequest model, string token);
        Task<GenericResponse> CancelarAsync(CancelarLiquidacionRequest model, string token, string tokenAuth, string basePath);
        Task<Liquidacion> GetAsync(int id);
        Task<byte[]> GenerateLiquidacionesDocument(int id, string basePath);
        Task<byte[]> GenerateLiquidacionesComprobanteDocument(int id, string basePath);
        Task<GenericResponse> GenerateCheckAsync(GenerarChequePolizaLiquidacionRequest model, string token, string webRootPath);
        Task<GenericResponse> GenerateTransferAsync(GenerarTransferenciaPolizaLiquidacionRequest model, string token, string webRootPath);
        Task<GenericResponse> DeliverPayAsync(EntregarPagoLiquidacionRequest model, string token, string webRootPath);
        Task<RegistrarViajesNCResponse> RegistrarViajesNCAsync(RegistrarViajesNCRequest request, string token);
    }
}
