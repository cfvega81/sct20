using SCT.Common.Models;
using System.Threading.Tasks;

namespace SCT.Common.Contracts;

public interface IImportadorLogic
{
    Task<int[]> ObtenerCuotasMigradas(int socioId);
    Task<ImportadorCuotaModel> ImportarCuotasAsync(ImportadorCuotaModel model, string token);
}
