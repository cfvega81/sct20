using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SCT.Common;
using SCT.Common.Operaciones;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SCT.CFDI.Models.v4_0;
using SCT.CFDI.Models.Complementos;

namespace SCT.CFDI._40.Logic.Comprobantes;

public class ProcesadorComprobante4_0Viajes_PorContrarecibos_FacturaIndividual : ProcesadorComprobanteBase
{
    SCT.Common.Collections.ProductosServicios productos;

    public ProcesadorComprobante4_0Viajes_PorContrarecibos_FacturaIndividual(ISCTData data)
    {
        TipoDocumento = TipoDocumento.Viajes;
        TipoFacturacionViaje = Common.Models.TipoFacturacionViaje.Contrarecibos;
        ModoFacturacion = Common.Models.ModoFacturacion.FacturaIndividual;
        productos = new Common.Collections.ProductosServicios(data);
        this.data = data;
    }

    public override async IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Generar(GenerarComprobanteModel model, ContableModel contable, GeneralesModel generales, string token)
    {
        var ids = model.IdsParaTimbrar.ToList();
        DateTime fecha = DateTime.Now;
        DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
        IQueryable<ContrareciboViajeDetalle> qCvd = from crvd in data.Query<ContrareciboViajeDetalle>()
                                                    where ids.Contains(crvd.ContrareciboViajeDetalleId)
                                                    select new ContrareciboViajeDetalle
                                                    {
                                                        Cliente = crvd.Cliente,
                                                        Camion = crvd.Camion,
                                                        Socio = crvd.Socio,
                                                        ContrareciboViajeDetalleId = crvd.ContrareciboViajeDetalleId,
                                                        ContrareciboViajeId = crvd.ContrareciboViajeId,
                                                        Descripcion = crvd.Descripcion,
                                                        Estatus = crvd.Estatus,
                                                        FechaRegistro = crvd.FechaRegistro,
                                                        Referencia = crvd.Referencia,
                                                        Permiso = crvd.Permiso,
                                                        Cantidad = crvd.Cantidad,
                                                        PrecioUnidad = crvd.PrecioUnidad,
                                                        SubTotal = crvd.SubTotal,
                                                        ImpuestosRetenidos = crvd.ImpuestosRetenidos,
                                                        ImpuestosTrasladados = crvd.ImpuestosTrasladados,
                                                        Total = crvd.Total
                                                    };
        List<int> cvIds = await qCvd.Select((ContrareciboViajeDetalle e) => e.ContrareciboViajeId).Distinct().ToListAsync();

        var qCv = from cv in data.Query<ContrareciboViaje>()
                  where cvIds.Contains(cv.ContrareciboViajeId)
                  select new
                  {
                      cv.Cliente,
                      cv.ContrareciboViajeId,
                      cv.Descripcion,
                      cv.Estatus,
                      cv.FechaRegistro,
                      cv.Folio,
                      cv.HoraRegistro,
                      cv.Impuestos,
                      cv.PrecioUnidad,
                      cv.Serie,
                      cv.Socio,
                      CalcularRetencion = cv.ImpuestosRetenidos > 0
                  };

        bool generarNotas = string.IsNullOrWhiteSpace(model.DatosComprobante.Notas);
        ConfiguracionComprobanteModel configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>((await data.ObtenerConfiguracionAsync("viaje_4_0")).Data.RootElement.GetRawText());
        Cliente cliente = await qCv.Select(e => e.Cliente).FirstAsync();

        var gruposImpuestos = from e in await qCv.ToListAsync() group e by e.CalcularRetencion;
        foreach (var grupoImpuesto in gruposImpuestos)
        {
            var idsGrupoImpuesto = grupoImpuesto.Select(e => e.ContrareciboViajeId).ToList();
            List<ContrareciboViajeDetalle> dtsAll = await qCvd.Where(e => idsGrupoImpuesto.Contains(e.ContrareciboViajeId)).ToListAsync();

            var cabeceros = grupoImpuesto.ToList();
            foreach (var cab in cabeceros)
            {
                List<ContrareciboViajeDetalle> dts = dtsAll.Where(e => e.ContrareciboViajeId == cab.ContrareciboViajeId).ToList();
                foreach (var detalle in dts)
                {
                    FolioDetalle folio = await data.ObtenerSiguienteFolioAsync(contable.serieViaje, token, "Serie para las facturas de cuotas");
                    SCT.CFDI.Models.v4_0.Comprobante comprobante = new Models.v4_0.Comprobante
                    {
                        Serie = folio.Serie,
                        Folio = folio.Folio.ToString(),
                        Fecha = fecha.ToString(Constants.CFDI.Formato.Fecha),
                        FormaPago = model.DatosComprobante.FormaPago,
                        CondicionesDePago = model.DatosComprobante.CondicionesDePago,
                        Moneda = model.DatosComprobante.Moneda,
                        TipoCambio = 1.ToString(),
                        TipoDeComprobante = Constants.CFDI.VER_4_0.TDC.INGRESO,
                        Exportacion = Constants.CFDI.VER_4_0.EXPORTACION_NO_APLICA,
                        MetodoPago = model.DatosComprobante.MetodoPago,
                        LugarExpedicion = generales.CodigoPostal,
                        Emisor = new Emisor
                        {
                            RegimenFiscal = generales.RegimenFiscal,
                            Nombre = generales.RazonSocial,
                            Rfc = generales.Rfc
                        },
                        Receptor = new Receptor
                        {
                            Rfc = cliente.Rfc,
                            Nombre = cliente.RazonSocial,
                            DomicilioFiscalReceptor = cliente.Cp,
                            RegimenFiscalReceptor = cliente.RegimenFiscal,
                            UsoCFDI = model.DatosComprobante.UsoCFDI
                        },
                        Conceptos = new Conceptos()
                    };
                    decimal trasladoBase = 0m;
                    List<Concepto> conceptos = new List<Concepto>();

                    var operation = new CalcularSaldoViajeOperation(new Common.Models.Operations.CalcularContrareciboViajeModel
                    {
                        SubTotal = detalle.SubTotal,
                        CalcularRetencion = grupoImpuesto.Key
                    }, data);

                    comprobante.Saldo = await operation.Execute();
                    comprobante.ComprobanteImpuestos = new List<ComprobanteImpuesto>();
                    comprobante.ComprobanteImpuestos.AddRange(comprobante.Saldo.Retenciones.Select(e =>
                    {
                        return new ComprobanteImpuesto
                        {
                            Impuesto = e.Impuesto,
                            TasaOCuota = e.TasaOCuota,
                            TipoImpuesto = e.TipoImpuesto
                        };
                    }));
                    comprobante.ComprobanteImpuestos.AddRange(comprobante.Saldo.Traslados.Select(e =>
                    {
                        return new ComprobanteImpuesto
                        {
                            Impuesto = e.Impuesto,
                            TasaOCuota = e.TasaOCuota,
                            TipoImpuesto = e.TipoImpuesto
                        };
                    }));

                    if (generarNotas)
                        model.DatosComprobante.Notas = $"Referencia: {detalle.Referencia}\r";
                    else if (model.AgregarInformacionBoleta)
                    {
                        model.DatosComprobante.Notas += $"Referencia: {detalle.Referencia}\r";
                    }

                    comprobante.Viajes.Add(new ComprobanteViaje
                    {
                        ContrareciboViajeId = detalle.ContrareciboViajeId,
                        ContrareciboViajeDetalleId = detalle.ContrareciboViajeDetalleId,
                        FechaRegistroId = fechaInfo.DimensionFechaId,
                        HoraRegistro = fecha.TimeOfDay,
                        ClienteId = detalle.Cliente.ClienteId,
                        PermisoId = detalle.Permiso.PermisoId,
                        SocioId = detalle.Socio.SocioId,
                        CamionId = detalle.Camion.CamionId,
                        Placas = detalle.Camion.Placas,
                        Rfc = detalle.Socio.Rfc,
                        Token = token
                    });

                    var producto = productos[configuracion.ClaveProdServ, comprobante.Version];

                    Concepto concepto = new Concepto
                    {
                        ClaveProdServ = configuracion.ClaveProdServ,
                        Cantidad = detalle.Cantidad.ToCantidad(),
                        ClaveUnidad = configuracion.ClaveUnidad,
                        Unidad = configuracion.Unidad,
                        Descripcion = $"{producto.Name} - {cab.Descripcion} - {detalle.Descripcion}",
                        ValorUnitario = cab.PrecioUnidad.ToImporte(),
                        Importe = detalle.SubTotal.ToImporte(),
                        Descuento = 0m.ToImporte(),
                        ObjetoImp = Constants.CFDI.VER_4_0.OBJETO_IMP_SI
                    };
                    trasladoBase += detalle.SubTotal;
                    IEnumerable<ConceptoTraslado> qImpT =
                        (from cfgt in configuracion.Traslados
                         join sdot in comprobante.Saldo.Traslados on new { Impuesto = cfgt.ClaveImpuesto, cfgt.TasaOCuota } equals new { sdot.Impuesto, sdot.TasaOCuota }
                         select cfgt).Select(t =>
                         {
                             decimal tasaOCuota2 = t.TasaOCuota;
                             decimal me2 = ((t.Tipo == TipoImpuesto.Cuota) ? tasaOCuota2 : (concepto.Importe.ToDecimal() * tasaOCuota2));
                             return new ConceptoTraslado
                             {
                                 Base = concepto.Importe,
                                 Impuesto = t.ClaveImpuesto,
                                 TipoFactor = t.Tipo.ToString(),
                                 TasaOCuota = tasaOCuota2.ToCantidad(),
                                 Importe = me2.ToImporte()
                             };
                         });
                    IEnumerable<ConceptoRetencion> qImpR =
                        (from cfgr in configuracion.Retenciones
                         join sdor in comprobante.Saldo.Retenciones on new { Impuesto = cfgr.ClaveImpuesto, cfgr.TasaOCuota } equals new { sdor.Impuesto, sdor.TasaOCuota }
                         select cfgr).Select(r =>
                         {
                             decimal tasaOCuota = r.TasaOCuota;
                             decimal me = ((r.Tipo == TipoImpuesto.Cuota) ? tasaOCuota : (concepto.Importe.ToDecimal() * tasaOCuota));
                             return new ConceptoRetencion
                             {
                                 Base = concepto.Importe,
                                 Impuesto = r.ClaveImpuesto,
                                 TipoFactor = r.Tipo.ToString(),
                                 TasaOCuota = tasaOCuota.ToCantidad(),
                                 Importe = me.ToImporte()
                             };
                         });
                    if (qImpR.Any() || qImpT.Any())
                    {
                        concepto.Impuestos = new ConceptoImpuestos();
                    }
                    if (qImpT.Any())
                    {
                        concepto.Impuestos.Traslados = new ConceptoTraslados
                        {
                            Traslado = qImpT.ToArray()
                        };
                    }
                    if (qImpR.Any())
                    {
                        concepto.Impuestos.Retenciones = new ConceptoRetenciones
                        {
                            Retencion = qImpR.ToArray()
                        };
                    }
                    conceptos.Add(concepto);

                    comprobante.Conceptos.Concepto = conceptos.ToArray();
                    var retenciones = comprobante.Conceptos.Concepto
                        .Where(e => e.Impuestos != null && e.Impuestos.Retenciones != null)
                        .SelectMany(c => c.Impuestos.Retenciones.Retencion)
                        .GroupBy(k => k.Impuesto, v => v);

                    var traslados = comprobante.Conceptos.Concepto
                        .Where(e => e.Impuestos != null && e.Impuestos.Traslados != null)
                        .SelectMany(c => c.Impuestos.Traslados.Traslado)
                        .GroupBy(k => new { k.Impuesto, k.TipoFactor, k.TasaOCuota }, v => v);

                    if (traslados.Any() || retenciones.Any())
                    {
                        comprobante.Impuestos = new Impuestos();
                        comprobante.Impuestos.TotalImpuestosRetenidos = null;
                        comprobante.Impuestos.TotalImpuestosTrasladados = null;
                        if (retenciones.Any())
                        {
                            comprobante.Impuestos.Retenciones = new Retenciones
                            {
                                Retencion = retenciones.Select((IGrouping<string, ConceptoRetencion> r) => new Retencion
                                {
                                    Impuesto = r.Key,
                                    Importe = r.Sum((ConceptoRetencion e) => e.Importe.ToDecimal()).ToImporteMXN()
                                }).ToArray()
                            };
                            comprobante.Impuestos.TotalImpuestosRetenidos = (comprobante.Impuestos.Retenciones?.Retencion.Sum((Retencion e) => e.Importe.ToDecimal()) ?? 0m).ToImporteMXN();
                        }
                        if (traslados.Any())
                        {
                            comprobante.Impuestos.Traslados = new Traslados
                            {
                                Traslado = traslados.Select(t => new Traslado
                                {
                                    Base = trasladoBase.ToImporteMXN(),
                                    Importe = t.Sum((ConceptoTraslado e) => e.Importe.ToDecimal()).ToImporteMXN(),
                                    Impuesto = t.Key.Impuesto,
                                    TipoFactor = t.Key.TipoFactor,
                                    TasaOCuota = t.Key.TasaOCuota
                                }).ToArray()
                            };
                            comprobante.Impuestos.TotalImpuestosTrasladados = (comprobante.Impuestos.Traslados?.Traslado.Sum((Traslado e) => e.Importe.ToDecimal()) ?? 0m).ToImporteMXN();
                        }
                    }
                    comprobante.SubTotal = comprobante.Conceptos.Concepto.Sum((Concepto c) => c.Importe.ToDecimal()).ToImporteMXN();
                    comprobante.Descuento = comprobante.Conceptos.Concepto.Sum((Concepto c) => c.Descuento.ToDecimal()).ToImporteMXN();
                    comprobante.Total = (comprobante.Conceptos.Concepto.Sum((Concepto c) => c.Importe.ToDecimal() - c.Descuento.ToDecimal()) + comprobante.Impuestos.TotalImpuestosTrasladados.ToDecimal() - comprobante.Impuestos.TotalImpuestosRetenidos.ToDecimal()).ToImporteMXN();
                    comprobante.Sello = string.Empty;
                    comprobante.Certificado = string.Empty;
                    comprobante.NoCertificado = string.Empty;

                    comprobante.Complemento = new Complemento_Normal();
                    comprobante.Complemento.Instancia<Complemento_Normal>().PFIntegranteCoordinado = new[] {
                    new PFIntegranteCoordinado
                    {
                        ClaveVehicular = detalle.Camion.ClaveVehicular,
                        Placa = detalle.Camion.Placas,
                        RFCPF = detalle.Socio.Rfc
                    }
                };
                    yield return (comprobante, fecha, fechaInfo, folio);
                }
            }
        }
    }
}
