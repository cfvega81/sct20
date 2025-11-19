using SCT.CFDI.Models.v4_0;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using ent = SCT.Common.Entities;

namespace SCT.CFDI._40.Logic.Comprobantes
{
    public class ProcesadorComprobante4_0NotaCredito : IProcesadorNotaCredito
    {
        ISCTData data;
        public TipoDocumento TipoDocumento { get; set; }
        public string Version { get { return Constants.CFDI.VER_4_0.VER;  } } 
        public ProcesadorComprobante4_0NotaCredito(ISCTData data)
        {
            TipoDocumento = TipoDocumento.NotaCredito;
            this.data = data;
        }

        public async IAsyncEnumerable<(ComprobanteAbstract, DateTime, ent.DimensionFecha, ent.FolioDetalle)> Generar(GenerarNotaCreditoModel modelito, ContableModel contable, GeneralesModel generales, string token)
        {
            DateTime fecha = DateTime.Now;
            ent.DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
            var cliente = data.Query<ent.Cliente>().Where(e => e.ClienteId == modelito.Informacion.ClienteId).First();
            NCModel nc = JsonSerializer.Deserialize<NCModel>((await data.ObtenerConfiguracionAsync("nc_4_0")).Data.RootElement.GetRawText());

            ent.FolioDetalle folio = await data.ObtenerSiguienteFolioAsync(contable.SerieNotaCredito, token, "Serie para los comprobantes de notas de credito");

            foreach (var model in new GenerarNotaCreditoModel[] { modelito })
            {
                Comprobante comprobante = new Comprobante()
                {
                    Serie = folio.Serie,
                    Folio = folio.Folio.ToString(),
                    Fecha = fecha.ToString(Constants.CFDI.Formato.Fecha),
                    FormaPago = model.DatosComprobante.FormaPago,
                    CondicionesDePago = model.DatosComprobante.CondicionesDePago,
                    Moneda = model.DatosComprobante.Moneda,
                    TipoCambio = 1.ToString(),
                    TipoDeComprobante = Constants.CFDI.VER_4_0.TDC.EGRESO,
                    Exportacion = Constants.CFDI.VER_4_0.EXPORTACION_NO_APLICA,
                    MetodoPago = Constants.CFDI.MDP_PagoUnaExhibicion(Version),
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
                        UsoCFDI = nc.UsoCFDI
                    },
                    Conceptos = new Conceptos()
                };

                comprobante.CfdiRelacionados = new CfdiRelacionados();

                var relacionado = new CfdiRelacionado()
                {
                    UUID = modelito.Informacion.UUID
                };

                comprobante.CfdiRelacionados.CfdiRelacionado = new CfdiRelacionado[] { relacionado };
                comprobante.CfdiRelacionados.TipoRelacion = nc.TipoRelacion;

                List<Concepto> conceptos = new List<Concepto>();
                foreach (var detalle in model.Informacion.Detalle)
                {
                    Concepto concepto = new Concepto
                    {
                        ClaveProdServ = nc.ClaveProdServ,
                        Cantidad = 1M.ToCantidad(),
                        ClaveUnidad = nc.ClaveUnidad,
                        Unidad = nc.Unidad,
                        Descripcion = $"{nc.ProdServ} - {detalle.Descripcion}",
                        ValorUnitario = detalle.Importe.ToImporte(),
                        Importe = detalle.Importe.ToImporte(),
                        Descuento = "0",
                        ObjetoImp = model.Informacion.CalcularImpuestos ? Constants.CFDI.VER_4_0.OBJETO_IMP_SI : Constants.CFDI.VER_4_0.OBJETO_IMP_NO
                    };

                    var tieneTras = detalle.ListaTraslados.Count > 0;
                    var tieneRete = detalle.ListaRetenciones.Count > 0;

                    if (tieneTras || tieneRete) { 
                        concepto.Impuestos = new ConceptoImpuestos();

                        if(tieneTras)
                        {
                            var listaTraslados = new List<ConceptoTraslado>();
                            concepto.Impuestos.Traslados = new ConceptoTraslados();
                            detalle.ListaTraslados.ForEach(traslado =>
                            {
                                listaTraslados.Add(new ConceptoTraslado
                                {
                                    Base = traslado.Base.ToImporte(),
                                    Importe = traslado.Importe.ToImporte(),
                                    Impuesto = traslado.Impuesto,
                                    TasaOCuota = traslado.TasaOCuota.ToCantidad(),
                                    TipoFactor = traslado.TipoImpuesto
                                });
                            });
                            concepto.Impuestos.Traslados.Traslado = listaTraslados.ToArray();
                        }

                        if (tieneRete)
                        {
                            var listaRetenciones = new List<ConceptoRetencion>();
                            concepto.Impuestos.Retenciones = new ConceptoRetenciones();
                            detalle.ListaRetenciones.ForEach(retencion =>
                            {
                                listaRetenciones.Add(new ConceptoRetencion
                                {
                                    Base = retencion.Base.ToImporte(),
                                    Importe = retencion.Importe.ToImporte(),
                                    Impuesto = retencion.Impuesto,
                                    TasaOCuota = retencion.TasaOCuota.ToCantidad(),
                                    TipoFactor = retencion.TipoImpuesto
                                });
                            });
                            concepto.Impuestos.Retenciones.Retencion = listaRetenciones.ToArray();
                        }
                    }

                    conceptos.Add(concepto);
                }
                comprobante.Conceptos.Concepto = conceptos.ToArray();

                var gTieneTras = model.Informacion.ListaTraslados.Any();
                var gTieneRete = model.Informacion.ListaRetenciones.Any();

                if (gTieneTras || gTieneRete)
                {
                    comprobante.ComprobanteImpuestos = new List<ent.ComprobanteImpuesto>();
                    comprobante.Impuestos = new Impuestos();
                    if (gTieneTras)
                    {
                        comprobante.Impuestos.Traslados = new Traslados();
                        comprobante.Impuestos.TotalImpuestosTrasladados = model.Informacion.Traslados.ToImporteMXN();
                        model.Informacion.ListaTraslados.ForEach(traslado =>
                        {
                            comprobante.Impuestos.Traslados.Traslado = new Traslado[]
                            {
                                new Traslado
                                {
                                    Base = traslado.Base.ToImporteMXN(),
                                    Importe = traslado.Importe.ToImporteMXN(),
                                    Impuesto = traslado.Impuesto,
                                    TasaOCuota = traslado.TasaOCuota.ToCantidad(),
                                    TipoFactor = traslado.TipoImpuesto
                                }
                            };

                            comprobante.ComprobanteImpuestos.Add(new ent.ComprobanteImpuesto
                            {
                                Impuesto = traslado.Impuesto,
                                TasaOCuota = traslado.TasaOCuota,
                                TipoImpuesto = traslado.TipoImpuesto,
                            });
                        });
                    }
                    if (gTieneRete)
                    {
                        comprobante.Impuestos.Retenciones = new Retenciones();
                        comprobante.Impuestos.TotalImpuestosRetenidos = model.Informacion.Retenciones.ToImporteMXN();
                        model.Informacion.ListaRetenciones.ForEach(retencion =>
                        {
                            comprobante.Impuestos.Retenciones.Retencion = new Retencion[]
                            {
                                new Retencion
                                {
                                    Importe = retencion.Importe.ToImporteMXN(),
                                    Impuesto = retencion.Impuesto
                                }
                            };

                            comprobante.ComprobanteImpuestos.Add(new ent.ComprobanteImpuesto
                            {
                                Impuesto = retencion.Impuesto,
                                TasaOCuota = retencion.TasaOCuota,
                                TipoImpuesto = retencion.TipoImpuesto,
                            });
                        });
                    }
                }

                comprobante.SubTotal = model.Informacion.SubTotal.ToImporteMXN();

                var st = comprobante.SubTotal.ToDecimal();
                var it = comprobante.Impuestos.TotalImpuestosTrasladados.ToDecimal();
                var ir = comprobante.Impuestos.TotalImpuestosRetenidos.ToDecimal();
                var tt = st + it - ir;

                comprobante.Descuento = 0M.ToImporteMXN();
                comprobante.Total = tt.ToImporteMXN();
                comprobante.Sello = string.Empty;
                comprobante.Certificado = string.Empty;
                comprobante.NoCertificado = string.Empty;

                comprobante.NotasCredito = new List<ent.ComprobanteNotaCredito>
                {
                    new ent.ComprobanteNotaCredito()
                    {
                        UUID_Comprobante = Guid.Parse(modelito.Informacion.UUID),
                        Estatus = Estatus.Activa,
                        FechaRegistroId = fechaInfo.DimensionFechaId,
                        HoraRegistro = DateTime.Now.TimeOfDay,
                        Importe = modelito.Informacion.Total,
                        Token = token,
                        FechaPagoId = fechaInfo.DimensionFechaId
                    }
                };

                yield return (comprobante, fecha, fechaInfo, folio);
            }
        }
    }
}
