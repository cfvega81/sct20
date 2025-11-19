using System.Threading.Tasks;
using SCT.Common.Models;

namespace SCT.Common.Contracts;

public interface IPrinterLogic
{
	Task<PrintResponse> GenerateAsync(PrintRequest request, string token, string basePath);
}
