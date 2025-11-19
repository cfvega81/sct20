using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;

namespace SCT.CFDI;

public abstract class ProcesadorComprobantePagoBase : IProcesadorComprobantePago
{
    protected ISCTData data;
    public string Version { get; protected set; }

    public abstract IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, List<PagoModel>, FolioDetalle)> Pagar(Comprobante[] comprobantes, RegistrarDistribucionModel[] distribuciones, ContableModel contable, GeneralesModel generales, string token);
}
