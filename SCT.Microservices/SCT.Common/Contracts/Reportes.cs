using SCT.Common.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Common.Contracts
{
    public interface IReporteLogic
    {
        Task<RelacionCuotasPendientesPorPagarResponse> GenerarRelacionCuotasNoPagadas(RelacionCuotasPendientesPorPagarRequest request, string token, string version);
        Task<byte[]> GenerarRelacionCuotasNoPagadasPrint(RelacionCuotasPendientesPorPagarRequest request, string token, string version);
        Task<byte[]> GenerarIngresosPorManejoDeCuenta(IngresoPorManejoDeCuentaRequest request, string token, string version);
    }

    public interface IReporteData
    {
        IQueryable<FnReporteCuotaNoPagadaModel> FnReporteCuotasNoPagadas();
        IQueryable<FnReporteSocioDeudor> FnReporteSociosDeudores(int? p_socio_id, DateTime? p_fecha_desde, DateTime? p_fecha_hasta);
    }
}
