using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SCT.Common;
using SCT.Common.Operaciones;
using SCT.Common.Contracts;
using ent = SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SCT.CFDI.Models.v3_3;
using SCT.CFDI.Models.Complementos;

namespace SCT.CFDI._33.Logic.Comprobantes;

public class ProcesadorComprobante3_3Viajes_PorContrarecibos_FacturaIndividual : ProcesadorComprobanteBase
{
    public ProcesadorComprobante3_3Viajes_PorContrarecibos_FacturaIndividual(ISCTData data)
    {
        TipoDocumento = TipoDocumento.Viajes;
        TipoFacturacionViaje = Common.Models.TipoFacturacionViaje.Contrarecibos;
        ModoFacturacion = Common.Models.ModoFacturacion.FacturaIndividual;
        this.data = data;
    }

    public override async IAsyncEnumerable<(ComprobanteAbstract, DateTime, ent.DimensionFecha, ent.FolioDetalle)> Generar(GenerarComprobanteModel model, ContableModel contable, GeneralesModel generales, string token)
    {
        DateTime fecha = DateTime.Now;
        ent.DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
        IQueryable<ent.ContrareciboViajeDetalle> qCvd = from crvd in data.Query<ent.ContrareciboViajeDetalle>()
                                                    where model.IdsParaTimbrar.Contains(crvd.ContrareciboViajeDetalleId)
                                                    select new ent.ContrareciboViajeDetalle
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
        List<int> cvIds = await qCvd.Select((ent.ContrareciboViajeDetalle e) => e.ContrareciboViajeId).Distinct().ToListAsync();
        var qCv = from cv in data.Query<ent.ContrareciboViaje>()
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
                      cv.Socio
                  };

        var cabeceros = await qCv.ToListAsync();
        List<ent.ContrareciboViajeDetalle> dtsAll = await qCvd.ToListAsync();

        ConfiguracionComprobanteModel configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>((await data.ObtenerConfiguracionAsync("viaje_3_3")).Data.RootElement.GetRawText());
        ent.Cliente cliente = await qCv.Select(e => e.Cliente).FirstAsync();

        bool generarNotas = string.IsNullOrWhiteSpace(model.DatosComprobante.Notas);

        foreach (var cab in cabeceros)
        {
            List<ent.ContrareciboViajeDetalle> dts = dtsAll.Where((ent.ContrareciboViajeDetalle e) => e.ContrareciboViajeId == cab.ContrareciboViajeId).ToList();
            foreach (var detalle in dts)
            {
                ent.FolioDetalle folio = await data.ObtenerSiguienteFolioAsync(contable.serieViaje, token, "Serie para las facturas de cuotas");
                Comprobante comprobante = new Comprobante
                {
                    Serie = folio.Serie,
                    Folio = folio.Folio.ToString(),
                    Fecha = fecha.ToString(Constants.CFDI.Formato.Fecha),
                    FormaPago = model.DatosComprobante.FormaPago,
                    CondicionesDePago = model.DatosComprobante.CondicionesDePago,
                    Moneda = model.DatosComprobante.Moneda,
                    TipoCambio = 1.ToString(),
                    TipoDeComprobante = Constants.CFDI.VER_3_3.TDC.INGRESO,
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
                        UsoCFDI = model.DatosComprobante.UsoCFDI,
                        Nombre = cliente.RazonSocial,
                        Rfc = cliente.Rfc
                    },
                    Conceptos = new Conceptos()
                };
                List<Concepto> conceptos = new List<Concepto>();

                var operation = new CalcularSaldoViajeOperation(new Common.Models.Operations.CalcularContrareciboViajeModel
                {
                    SubTotal = detalle.SubTotal
                }, data);
                comprobante.Saldo = await operation.Execute();
                comprobante.ComprobanteImpuestos = new List<ent.ComprobanteImpuesto>();
                comprobante.ComprobanteImpuestos.AddRange(comprobante.Saldo.Retenciones.Select(e =>
                {
                    return new ent.ComprobanteImpuesto
                    {
                        Impuesto = e.Impuesto,
                        TasaOCuota = e.TasaOCuota,
                        TipoImpuesto = e.TipoImpuesto
                    };
                }));
                comprobante.ComprobanteImpuestos.AddRange(comprobante.Saldo.Traslados.Select(e =>
                {
                    return new ent.ComprobanteImpuesto
                    {
                        Impuesto = e.Impuesto,
                        TasaOCuota = e.TasaOCuota,
                        TipoImpuesto = e.TipoImpuesto
                    };
                }));

                if (generarNotas)
                    model.DatosComprobante.Notas = $"Referencia: {detalle.Referencia}\r";

                comprobante.Viajes.Add(new ent.ComprobanteViaje
                {
                    ContrareciboViajeId = detalle.ContrareciboViajeId,
                    ContrareciboViajeDetalleId = detalle.ContrareciboViajeDetalleId,
                    FechaRegistroId = fechaInfo.DimensionFechaId,
                    HoraRegistro = fecha.TimeOfDay,
                    ClienteId = detalle.Cliente.ClienteId,
                    PermisoId = detalle.Permiso.PermisoId,
                    SocioId = detalle.Socio.SocioId,
                    CamionId = detalle.Camion.CamionId,
                    Token = token
                });

                Concepto concepto = new Concepto
                {
                    ClaveProdServ = configuracion.ClaveProdServ,
                    Cantidad = detalle.Cantidad.ToCantidad(),
                    ClaveUnidad = configuracion.ClaveUnidad,
                    Unidad = configuracion.Unidad,
                    Descripcion = cab.Descripcion + " - " + detalle.Descripcion,
                    ValorUnitario = cab.PrecioUnidad.ToImporte(),
                    Importe = detalle.SubTotal.ToImporte(),
                    Descuento = 0m.ToImporte()
                };

                IEnumerable<ConceptoTraslado> qImpT = configuracion.Traslados.Select(delegate (ConfiguracionComprobanteImpuesto t)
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
                IEnumerable<ConceptoRetencion> qImpR = configuracion.Retenciones.Select(delegate (ConfiguracionComprobanteImpuesto r)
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
                IEnumerable<IGrouping<string, ConceptoRetencion>> retenciones = comprobante.Conceptos.Concepto.Where((Concepto e) => e.Impuestos != null && e.Impuestos.Retenciones != null).SelectMany((Concepto c) => c.Impuestos.Retenciones.Retencion).GroupBy((ConceptoRetencion k) => k.Impuesto, (ConceptoRetencion v) => v);
                var traslados = comprobante.Conceptos.Concepto.Where((Concepto e) => e.Impuestos != null && e.Impuestos.Traslados != null).SelectMany((Concepto c) => c.Impuestos.Traslados.Traslado).GroupBy((ConceptoTraslado k) => new { k.Impuesto, k.TipoFactor, k.TasaOCuota }, (ConceptoTraslado v) => v);
                if (traslados.Any() || retenciones.Any())
                {
                    comprobante.Impuestos = new Impuestos();
                }
                if (retenciones.Any())
                {
                    comprobante.Impuestos.Retenciones = new Retenciones
                    {
                        Retencion = retenciones.Select((IGrouping<string, ConceptoRetencion> r) => new Retencion
                        {
                            Impuesto = r.Key,
                            Importe = r.Sum((ConceptoRetencion e) => e.Importe.ToDecimal()).ToImporte()
                        }).ToArray()
                    };
                }
                if (traslados.Any())
                {
                    comprobante.Impuestos.Traslados = new Traslados
                    {
                        Traslado = traslados.Select(t => new Traslado
                        {
                            Importe = t.Sum((ConceptoTraslado e) => e.Importe.ToDecimal()).ToImporte(),
                            Impuesto = t.Key.Impuesto,
                            TipoFactor = t.Key.TipoFactor,
                            TasaOCuota = t.Key.TasaOCuota
                        }).ToArray()
                    };
                }
                if (traslados.Any() || retenciones.Any())
                {
                    comprobante.Impuestos.TotalImpuestosRetenidos = (comprobante.Impuestos.Retenciones?.Retencion.Sum((Retencion e) => e.Importe.ToDecimal()) ?? 0m).ToImporte();
                    comprobante.Impuestos.TotalImpuestosTrasladados = (comprobante.Impuestos.Traslados?.Traslado.Sum((Traslado e) => e.Importe.ToDecimal()) ?? 0m).ToImporte();
                }
                comprobante.SubTotal = comprobante.Conceptos.Concepto.Sum((Concepto c) => c.Importe.ToDecimal()).ToImporte();
                comprobante.Descuento = comprobante.Conceptos.Concepto.Sum((Concepto c) => c.Descuento.ToDecimal()).ToImporte();
                comprobante.Total = (comprobante.Conceptos.Concepto.Sum((Concepto c) => c.Importe.ToDecimal() - c.Descuento.ToDecimal()) + comprobante.Impuestos.TotalImpuestosTrasladados.ToDecimal() - comprobante.Impuestos.TotalImpuestosRetenidos.ToDecimal()).ToImporte();
                comprobante.Sello = string.Empty;
                comprobante.Certificado = string.Empty;
                comprobante.NoCertificado = string.Empty;

                comprobante.Complemento = new Complemento();
                comprobante.Complemento.PFIntegranteCoordinado = new[] {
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
