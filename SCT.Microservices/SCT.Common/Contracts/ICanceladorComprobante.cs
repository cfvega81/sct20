using System;
using System.Collections.Generic;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Common.Contracts;

public interface ICanceladorComprobante
{
    string Version { get; }
    IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha)> Cancelar(CancelarComprobanteModel model, string token);
	IAsyncEnumerable<(Comprobante, ComprobanteAbstract, DateTime, DimensionFecha)> VerificarCancelacion();
}
