using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Common.Contracts;

public interface IPagadorComprobante
{
    string Version { get; }

	Task Pagar(ComprobanteAbstract comprobante, List<PagoModel> impuestos, DateTime fecha, DimensionFecha fechaInfo, string token);
}
