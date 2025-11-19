using System.Collections.Generic;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Common.Contracts;

public interface IGeneradorCuota
{
	IAsyncEnumerable<Cuota> Generacion(GenerarCuotaModel model, ISCTData data);
}
