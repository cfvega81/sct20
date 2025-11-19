using System.Threading.Tasks;
using SCT.Common.Models;

namespace SCT.Common.Contracts;

public interface IDashLogic
{
	Task<GenericResponse<BillingModel>> GetBillingAsync();

	Task<GenericResponse<decimal>> GetQuotaBillingAsync(int anio, int mes);

	Task<GenericResponse<decimal>> GetTravelBillingAsync(int anio, int mes);
}
