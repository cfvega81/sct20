using System;
using System.Collections.Generic;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;

namespace SCT.Common.Contracts;

public interface IProcesadorComprobante
{
    TipoDocumento TipoDocumento { get; }
    Cardinalidad? Cardinalidad { get; }
    TipoFacturacionViaje? TipoFacturacionViaje { get; }
    ModoFacturacion? ModoFacturacion { get; }
    string Version { get; }
	IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Generar(GenerarComprobanteModel model, ContableModel contable, GeneralesModel generales, string token);
}

public interface IProcesadorComprobanteCartaPorte
{
    string Version { get; }
    string VersionCartaPorte { get; }
    TipoGeneracionCartaPorte TipoGeneracion { get; }
    TipoCardinalidadCartaPorte Cardinalidad { get; }

    IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Generar(GenerarCartaPorteModel model, ContableModel contable, GeneralesModel generales, string token);
}

public interface IProcesadorNotaCredito
{
    TipoDocumento TipoDocumento { get; }
    string Version { get; }
    IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Generar(GenerarNotaCreditoModel model, ContableModel contable, GeneralesModel generales, string token);
}
