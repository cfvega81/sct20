using Microsoft.EntityFrameworkCore;
using SCT.CFDI.Models.Complementos;
using SCT.CFDI.Models.v4_0;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SCT.Common.Operaciones;
using SCT.Common.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace SCT.CFDI._40.Logic.Comprobantes
{

    public class ProcesadorComprobante4_0CartaPorte3_1 : IProcesadorComprobanteCartaPorte
    {
        private readonly ISCTData data;
        SCT.Common.Collections.ProductosServicios productos;
        SCT.Common.Collections.Municipios municipios;

        public string Version => "4.0";
        public string VersionCartaPorte => "3.1";
        public TipoGeneracionCartaPorte TipoGeneracion => TipoGeneracionCartaPorte.SinViaje;
        public TipoCardinalidadCartaPorte Cardinalidad => TipoCardinalidadCartaPorte.Simple;

        public ProcesadorComprobante4_0CartaPorte3_1(ISCTData data)
        {
            productos = new Common.Collections.ProductosServicios(data);
            municipios = new Common.Collections.Municipios(data);
            this.data = data;
        }

        public async IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Generar(GenerarCartaPorteModel model, ContableModel contable, GeneralesModel generales, string token)
        {
            DateTime fecha = DateTime.Now;
            DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);

            ConfiguracionComprobanteModel configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>((await data.ObtenerConfiguracionAsync("viaje_4_0")).Data.RootElement.GetRawText());

            var subModel = model.Viajes[0];

            Cliente cliente = await data.Query<Cliente>().Where(e => e.ClienteId == model.ClienteId).FirstAsync();
            Socio socio = await data.Query<Socio>().Where(e => e.SocioId == subModel.SocioId).FirstAsync();
            Camion camion = await data.Query<Camion>().Where(e => e.CamionId == subModel.CamionId).FirstAsync();
            Permiso permiso = await data.Query<PermisoCamion>().Where(e => e.CamionId == subModel.CamionId).Select(e => e.Permiso).FirstAsync();

            var detalle = new
            {
                SubTotal = subModel.Mercancias.Cantidad * model.PrecioPorUnidad,
                TieneRetencion = model.CalcularRetencion,
                Cantidad = subModel.Mercancias.Cantidad,
                Descripcion = model.DatosCartaPorte.Mercancias.Select(e => e.Descripcion).Aggregate((t, c) => $"{t}, {c}")
            };

            FolioDetalle folio = await data.ObtenerSiguienteFolioAsync(contable.serieViaje, token, "Serie para las facturas de cuotas");
            SCT.CFDI.Models.v4_0.Comprobante4_CP3_1 comprobante = new Models.v4_0.Comprobante4_CP3_1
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
                CalcularRetencion = detalle.TieneRetencion
            }, data);

            comprobante.Saldo = await operation.Execute();
            comprobante.ComprobanteImpuestos = comprobante.Saldo.Retenciones.Select(e =>
            {
                return new ComprobanteImpuesto
                {
                    Impuesto = e.Impuesto,
                    TasaOCuota = e.TasaOCuota,
                    TipoImpuesto = e.TipoImpuesto
                };
            }).ToList();
            comprobante.ComprobanteImpuestos.AddRange(comprobante.Saldo.Traslados.Select(e =>
            {
                return new ComprobanteImpuesto
                {
                    Impuesto = e.Impuesto,
                    TasaOCuota = e.TasaOCuota,
                    TipoImpuesto = e.TipoImpuesto
                };
            }));

            var producto = productos[configuracion.ClaveProdServCartaPorte, comprobante.Version];

            Concepto concepto = new Concepto
            {
                ClaveProdServ = configuracion.ClaveProdServCartaPorte,
                Cantidad = detalle.Cantidad.ToCantidad(),
                ClaveUnidad = configuracion.ClaveUnidad,
                Unidad = configuracion.Unidad,
                Descripcion = $"{producto.Name} - {detalle.Descripcion}",
                ValorUnitario = model.PrecioPorUnidad.ToImporte(),
                Importe = detalle.SubTotal.ToImporte(),
                Descuento = 0m.ToImporte(),
                ObjetoImp = Constants.CFDI.VER_4_0.OBJETO_IMP_SI
            };
            trasladoBase += detalle.SubTotal;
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

            var complemento = new Complemento_CartaPorte3_1();

            complemento.PFIntegranteCoordinado = new[] {
                        new PFIntegranteCoordinado
                        {
                            ClaveVehicular = camion.ClaveVehicular,
                            Placa = camion.Placas,
                            RFCPF = socio.Rfc
                        }
                    };
            complemento.CartaPorte = llenarCartaPorte(model);

            comprobante.Complemento = complemento;

            yield return (comprobante, fecha, fechaInfo, folio);
        }

        Models.Complementos.v3_1.CartaPorte llenarCartaPorte(GenerarCartaPorteModel model)
        {
            var viaje = model.Viajes[0];
            if (model.DatosCartaPorte.Autotransporte == null)
            {
                model.DatosCartaPorte.Autotransporte = viaje.Autotransporte;
            }
            if (model.DatosCartaPorte.FigurasTransporte == null || model.DatosCartaPorte.FigurasTransporte.Length == 0)
            {
                model.DatosCartaPorte.FigurasTransporte = viaje.FigurasTransporte;
            }

            var idcpp = $"CCC{Guid.NewGuid().ToString().Substring(3)}";

            var cartaPorte = new Models.Complementos.v3_1.CartaPorte()
            {
                IdCCP = idcpp,
                TranspInternac = Constants.CARTA_PORTE.NO,
                TotalDistRec = model.DatosCartaPorte.Ubicaciones.Sum(e => e.Distancia).ToImporte(),
                Ubicaciones = new Models.Complementos.v3_1.CartaPorte_Ubicaciones
                {
                    Ubicacion = model.DatosCartaPorte.Ubicaciones.Select(ubicacion =>
                    {
                        return new Models.Complementos.v3_1.CartaPorte_Ubicaciones_Ubicacion
                        {
                            TipoUbicacion = ubicacion.Tipo,
                            IDUbicacion = ubicacion.Code,
                            RFCRemitenteDestinatario = ubicacion.Rfc,
                            FechaHoraSalidaLlegada = ubicacion.FechaHora.ToString(Constants.CFDI.Formato.Fecha),
                            DistanciaRecorrida = ubicacion.Tipo == Constants.CARTA_PORTE.DESTINO ? ubicacion.Distancia.ToImporte() : null,
                            Domicilio = new Models.Complementos.v3_1.CartaPorte_Ubicaciones_Ubicacion_Domicilio
                            {
                                Estado = ubicacion.EstadoCode,
                                Pais = ubicacion.PaisCode,
                                CodigoPostal = ubicacion.CodigoPostal,
                                Municipio = ubicacion.MunicipioCode,
                                Localidad = ubicacion.LocalidadCode
                            }
                        };
                    }).ToArray()
                },
                Mercancias = new Models.Complementos.v3_1.CartaPorte_Mercancias
                {
                    PesoBrutoTotal = model.DatosCartaPorte.Mercancias.Sum(e => e.PesoKG).ToPeso(),
                    NumTotalMercancias = model.DatosCartaPorte.Mercancias.Count().ToString(),
                    UnidadPeso = Constants.CARTA_PORTE.KG,
                    Mercancia = model.DatosCartaPorte.Mercancias.Select(mercancia =>
                    {
                        return new Models.Complementos.v3_1.CartaPorte_Mercancias_Mercancia
                        {
                            BienesTransp = mercancia.ProductoCode,
                            Descripcion = mercancia.Descripcion,
                            Cantidad = mercancia.Cantidad.ToCantidad(),
                            ClaveUnidad = mercancia.UnidadCode,
                            PesoEnKg = mercancia.PesoKG.ToPeso(),
                            CantidadTransporta = mercancia.Transportadas.Select(transportada =>
                            {
                                return new Models.Complementos.v3_1.CartaPorte_Mercancias_Mercancia_CantidadTransporta
                                {
                                    Cantidad = transportada.Cantidad.ToCantidad(),
                                    IDOrigen = transportada.Origen,
                                    IDDestino = transportada.Destino,
                                };
                            }).ToArray()
                        };
                    }).ToArray(),
                    Autotransporte = new Models.Complementos.v3_1.CartaPorte_Mercancias_Autotransporte
                    {
                        PermSCT = model.DatosCartaPorte.Autotransporte.TipoPermisoCode,
                        NumPermisoSCT = model.DatosCartaPorte.Autotransporte.NumeroPermiso,
                        IdentificacionVehicular = new Models.Complementos.v3_1.CartaPorte_Mercancias_Autotransporte_IdentificacionVehicular
                        {
                            ConfigVehicular = model.DatosCartaPorte.Autotransporte.ConfiguracionVehicularCode,
                            PesoBrutoVehicular = model.DatosCartaPorte.Autotransporte.PesoBruto.ToPeso(),
                            PlacaVM = model.DatosCartaPorte.Autotransporte.Placas,
                            AnioModeloVM = model.DatosCartaPorte.Autotransporte.Modelo,
                        },
                        Seguros = new Models.Complementos.v3_1.CartaPorte_Mercancias_Autotransporte_Seguros
                        {
                            AseguraRespCivil = model.DatosCartaPorte.Autotransporte.Aseguradora,
                            PolizaRespCivil = model.DatosCartaPorte.Autotransporte.NumeroPoliza,
                        }
                    }
                },
                FiguraTransporte = new Models.Complementos.v3_1.CartaPorte_FiguraTransporte
                {
                    TiposFigura = model.DatosCartaPorte.FigurasTransporte.Select(figura =>
                    {
                        return new Models.Complementos.v3_1.CartaPorte_FiguraTransporte_TiposFigura
                        {
                            TipoFigura = figura.TipoCode,
                            RFCFigura = figura.Rfc,
                            NumLicencia = figura.NumeroLicencia,
                            NombreFigura = figura.Nombre,
                        };
                    }).ToArray()
                }
            };

            return cartaPorte;
        }
    }
}
