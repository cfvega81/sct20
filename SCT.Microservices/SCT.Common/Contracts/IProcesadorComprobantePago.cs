using System;
using System.Collections.Generic;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;

namespace SCT.Common.Contracts;

public interface IProcesadorComprobantePago
{
    string Version { get; }
    IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, List<PagoModel>, FolioDetalle)> Pagar(Comprobante[] comprobantes, RegistrarDistribucionModel[] distribuciones, ContableModel contable, GeneralesModel generales, string token);
}
