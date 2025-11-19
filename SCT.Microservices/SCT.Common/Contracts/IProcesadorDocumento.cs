using System.Threading.Tasks;
using SCT.Common.Models;

namespace SCT.Common.Contracts;

public interface IProcesadorDocumento
{
	Task<PrintItemResponse[]> Generate(object[] documentId, string basePath);
}
