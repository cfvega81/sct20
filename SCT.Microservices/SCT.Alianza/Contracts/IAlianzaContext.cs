using SCT.Alianza.Models;
using System.Linq;

namespace SCT.Alianza.Contracts
{
    public interface IAlianzaContext
    {
        IQueryable<ObtenerPagoCuotasModel> ObtenerPagoCuotas();
        IQueryable<ReporteCuotaNoPagada> FnReporteCuotasNoPagadas();

    }
}
