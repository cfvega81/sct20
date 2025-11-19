using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;

namespace SCT.CFDI;

public abstract class ProcesadorComprobanteBase : IProcesadorComprobante
{
    protected ISCTData data;
    public TipoDocumento TipoDocumento { get; protected set; }
    public Cardinalidad? Cardinalidad { get; protected set; }
    public TipoFacturacionViaje? TipoFacturacionViaje { get; protected set; }
    public ModoFacturacion? ModoFacturacion { get; protected set; }
    public string Version { get; protected set; }

	public abstract IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Generar(GenerarComprobanteModel model, ContableModel contable, GeneralesModel generales, string token);
}
