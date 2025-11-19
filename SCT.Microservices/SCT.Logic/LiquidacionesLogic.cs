using FastReport;
using FastReport.Export.PdfSimple;
using Humanizer;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SCT.CFDI;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;
using SCT.Common.Models.Settings;
using SCT.Data;
using SCT.Logic.Generadores;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text.Json;
using System.Threading.Tasks;

namespace SCT.Logic
{
    public class LiquidacionesLogic : ILiquidacionesLogic
    {
        private readonly ISCTData data;
        private readonly ILogger<LiquidacionesLogic> logger;
        private readonly ISettingLogic settingLogic;
        private readonly ProcesadorComprobantes procesador;
        private readonly AppSettings appSettings;
        private readonly IConfiguration configuration;
        private readonly ComprobanteLogic comprobanteLogic;

        public LiquidacionesLogic(ILogger<LiquidacionesLogic> logger, ISCTData data, ISettingLogic settingLogic, ProcesadorComprobantes procesador, AppSettings appSettings, IConfiguration configuration, IComprobanteLogic comprobanteLogic)
        {
            this.data = data;
            this.logger = logger;
            this.settingLogic = settingLogic;
            this.procesador = procesador;
            this.procesador.Init(this.data);
            this.appSettings = appSettings;
            this.configuration = configuration;
            this.comprobanteLogic = comprobanteLogic as ComprobanteLogic;
        }

        public async Task<GenericResponse> GenerarAsync(GenerarLiquidacionesRequest model, string token, string basePath)
        {
            var listaCfdi = new List<ComprobanteAbstract>();
            var fecha = DateTime.Now;
            DimensionFecha fechaInfo = null;
            var erroresLiq = new List<string>();
            GeneradorLiquidacionAbstract.dFacPag = new Dictionary<Guid, Guid>();
            try
            {
                logger.LogInformation("Inicia generación de liquidaciones");

                #region parametros
                var qViajesXLiquidar = data.ObtenerViajesPorLiquidar();

                if (model.Cliente != null)
                {
                    qViajesXLiquidar = qViajesXLiquidar.Where(e => e.cliente_id == model.Cliente.ClienteId);
                }

                if (model.Socio != null)
                {
                    qViajesXLiquidar = qViajesXLiquidar.Where(e => e.socio_id == model.Socio.SocioId);
                }

                if (model.FechaPagoComprobante != null)
                {
                    qViajesXLiquidar = qViajesXLiquidar.Where(e => e.fecha_pago <= model.FechaPagoComprobante.Value);
                }

                if (!string.IsNullOrWhiteSpace(model.FolioComprobante))
                {
                    qViajesXLiquidar = qViajesXLiquidar.Where(e => e.folio_factura == model.FolioComprobante);
                }

                if (!string.IsNullOrWhiteSpace(model.FolioPago))
                {
                    qViajesXLiquidar = qViajesXLiquidar.Where(e => e.folio_pago == model.FolioPago);
                }

                if (!(await qViajesXLiquidar.AnyAsync()))
                {
                    return new GenericResponse
                    {
                        Status = false,
                        Message = "No se encontraron liquidaciones pendientes por generar con la información proporcionada."
                    };
                }

                #region Validar que no existan notas de credito que no hayan sido relacionadas completamente
                var uuids_facturas = await qViajesXLiquidar.Select(e => e.uuid_factura).Distinct().ToListAsync();
                var qCNC = from cnc in data.Query<ComprobanteNotaCredito>()
                           where uuids_facturas.Contains(cnc.UUID_Comprobante) && cnc.Estatus == Estatus.Activa
                           select cnc;

                if (await qCNC.AnyAsync())
                {
                    var qRel = await (from cnc in qCNC
                                      join _rvnc in data.Query<RelacionViajesNotasCredito>() on cnc.NotaCreditoId equals _rvnc.NotaCreditoId into _rvncjoin
                                      from rvnc in _rvncjoin.DefaultIfEmpty()
                                      select new
                                      {
                                          folioNC = cnc.NotaCredito.Folio + "-" + cnc.NotaCredito.Serie,
                                          importeNC = cnc.Importe,
                                          importeRel = rvnc != null ? rvnc.Importe : 0
                                      }).ToListAsync();

                    var gRel = qRel.GroupBy(e => new { e.folioNC, importeNC = Math.Round(e.importeNC, 2) }, e => e.importeRel);
                    if (gRel.Where(e => e.Sum(e => e) != e.Key.importeNC).Any())
                    {
                        var foliosNC = gRel.Where(e => e.Sum(e => e) != e.Key.importeNC).Select(e => e.Key.folioNC).Distinct().ToList();
                        var strFoliosNC = foliosNC.Aggregate("", (tot, act) => $"{tot}, {act}");
                        throw new Exception($"Existen notas de creditos que no han sido relaconadas por completo: {strFoliosNC}.");
                    }
                }
                #endregion

                #endregion

                data.Begin();

                #region Variables
                //Almacena los diferentes comprobantes que serán liquidados
                var dicComps = new Dictionary<Guid, Comprobante>();
                var contable = await settingLogic.ObtenerContable();

                //Almacena los folios a ser usados
                var folios = new List<FolioDetalle>();
                fechaInfo = await data.ObtenerFechaAsync(fecha.Date);

                //Almacena las liquidaciones de lo socios (1 x socio)
                var liquidaciones = new List<Liquidacion>();
                var dicLiqComp = new Dictionary<int, List<LiquidacionComprobanteDetalle>>();
                var dicLiqDed = new Dictionary<int, List<LiquidacionDeduccion>>();

                //llevar el total del viaje
                var dicViajes = new Dictionary<int, decimal>();
                var listaRelaciones = new List<LiquidacionNotaCredito>();
                #endregion

                var viajesXLiq = await qViajesXLiquidar.Distinct().ToListAsync();

                #region Generar el detalle de pago por cada viaje considerando descuento de merma
                foreach (var viajeXliq in viajesXLiq.OrderBy(e => e.uuid_pago))
                {
                    var comp_config = await data.FEComprobantesConfig(viajeXliq.uuid_factura).FirstAsync();
                    GeneradorLiquidacionAbstract generador;
                    try
                    {
                        generador = GetGenerator(comp_config);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, $"No se puede generar liquidación para el folio {viajeXliq.folio_factura}, no esta la configuracion para {ex.Message}.");
                        erroresLiq.Add($"No se puede generar liquidación para el folio {viajeXliq.folio_factura}, no esta la configuracion para {ex.Message}.");
                        continue;
                    }
                    await generador.Generar(viajeXliq, dicComps, dicViajes, dicLiqComp, dicLiqDed);
                }
                #endregion

                #region Se genera una entrada de la liquidacion-comprobante del socio por cada factura
                foreach (var soc in dicLiqComp)
                {
                    //Se obtienen los pagos para este socio
                    var pagosIds = soc.Value.Select(e => e.ComprobantePagoId).Distinct();
                    var comprobantes = data.Query<ComprobantePago>().Where(e => pagosIds.Contains(e.ComprobantePagoId)).Select(e => new { e.UUID_Comprobante, e.ComprobantePagoId })
                        .ToList();
                    var liqComprobantes = new List<LiquidacionComprobante>();

                    #region Por cada factura se agregaran deducciones pendientes y se generará el LiquidacionComprobante
                    foreach (var comprobante in comprobantes.GroupBy(e => e.UUID_Comprobante))
                    {
                        var factura = await data.Query<Comprobante>().Where(e => e.UUID == comprobante.Key).Select(e => new { e.Folio, e.Serie }).FirstOrDefaultAsync();
                        var impuestos = await data.Query<ComprobanteImpuesto>().Where(e => e.UUID == comprobante.Key).ToListAsync();
                        var detalle = soc.Value.Where(e => comprobante.Any(f => f.ComprobantePagoId == e.ComprobantePagoId)).ToList();
                        var deducciones = dicLiqDed[soc.Key].Where(e => comprobante.Any(f => f.ComprobantePagoId == e.ComprobantePagoId))
                            .GroupBy(e => new { e.Descripcion, e.ComprobantePagoId })
                            .Select(e => new LiquidacionDeduccion
                            {
                                Descripcion = e.Key.Descripcion,
                                ComprobantePagoId = e.Key.ComprobantePagoId,
                                Importe = e.Sum(e => e.Importe),
                                LiquidacionesNotaCredito = e.SelectMany(e => e.LiquidacionesNotaCredito).ToList()
                            })
                            .ToList();
                        var total = detalle.Select(e => e.Total).Sum();
                        var liquidacionComprobante = new LiquidacionComprobante()
                        {
                            Uuid = comprobante.Key,
                            Deducciones = deducciones,
                            Detalle = detalle,
                            NoViajes = detalle.Select(e => e.ContrareciboViajeDetalleId).Distinct().Count(),
                            SubTotal = detalle.Select(e => e.SubTotal).Sum(),
                            ImpuestosRetenidos = detalle.Select(e => e.ImpuestosRetenidos).Sum(),
                            ImpuestosTrasladados = detalle.Select(e => e.ImpuestosTrasladados).Sum(),
                            Total = total,
                            Folio = factura.Folio,
                            Serie = factura.Serie,
                            PorcentajePagado = detalle.Select(e => e.Total).Sum() / detalle.Sum(e => dicViajes[e.ContrareciboViajeDetalleId]),
                            Impuestos = impuestos.Select(e => new LiquidacionImpuesto
                            {
                                Impuesto = e.Impuesto,
                                TasaOCuota = e.TasaOCuota,
                                TipoImpuesto = e.TipoImpuesto
                            }).ToList()
                        };

                        if (contable.CobrarAdministrativa)
                        {
                            liquidacionComprobante.Deducciones.Add(new LiquidacionDeduccion
                            {
                                Descripcion = Constants.CUOTA.ADMINISTRATIVA_DESCRIPCION,
                                Importe = contable.Administrativa,
                            });
                        }
                        if (contable.CobrarManejoCuenta && (liquidacionComprobante.Total - (liquidacionComprobante.SubTotal * (contable.ManejoCuenta / 100))) > 10M)
                        {
                            liquidacionComprobante.Deducciones.Add(new LiquidacionDeduccion
                            {
                                Descripcion = Constants.CUOTA.MANEJO_CUENTA_DESCRIPCION,
                                Importe = liquidacionComprobante.SubTotal * (contable.ManejoCuenta / 100),
                            });
                        }

                        liqComprobantes.Add(liquidacionComprobante);
                    }
                    #endregion

                    var datoSocio = await data.Query<Socio>().Where(e => e.SocioId == soc.Key).FirstOrDefaultAsync();
                    var folioLiquidacion = await data.ObtenerSiguienteFolioAsync(Constants.FOLIO_LIQUIDACIONES, token, "Folio para liquidaciones de viajes", $"SocioId: {soc.Key}");

                    var liquidacion = new Liquidacion
                    {
                        Comprobantes = liqComprobantes,
                        Datos = new LiquidacionDatos
                        {
                            RazonSocial = datoSocio.RazonSocial,
                            Calle = datoSocio.Calle,
                            NoExterior = datoSocio.NoExterior,
                            NoInterior = datoSocio.NoInterior,
                            Cp = datoSocio.Cp,
                            Colonia = datoSocio.Colonia,
                            Localidad = datoSocio.Localidad,
                            Ciudad = datoSocio.Ciudad,
                            Estado = datoSocio.Estado,
                            Pais = datoSocio.Pais,
                            Rfc = datoSocio.Rfc
                        },
                        Estatus = Estatus.Activa,
                        Folio = folioLiquidacion.Folio,
                        Serie = folioLiquidacion.Serie,
                        FechaGeneracionId = fechaInfo.DimensionFechaId,
                        FechaRegistroId = fechaInfo.DimensionFechaId,
                        HoraRegistro = DateTime.Now.TimeOfDay,
                        SocioId = soc.Key,
                        Token = token,
                        Total = liqComprobantes.Sum(e => e.Total) - liqComprobantes.SelectMany(e => e.Deducciones).Sum(e => e.Importe)
                    };

                    liquidaciones.Add(liquidacion);
                    folios.Add(folioLiquidacion);
                }
                #endregion

                #region Se agregan los diferentes apartados de la liquidacion para que esta pueda ser generada como documento
                foreach (var liq in liquidaciones)
                {
                    liq.Datos.Liquidacion = liq;
                    foreach (var comp in liq.Comprobantes)
                    {
                        comp.Liquidacion = liq;
                        foreach (var ded in comp.Deducciones)
                        {
                            ded.Liquidacion = liq;
                            ded.LiquidacionComprobante = comp;
                            ded.LiquidacionesNotaCredito = ded.LiquidacionesNotaCredito ?? new List<LiquidacionNotaCredito>();
                            foreach (var not in ded.LiquidacionesNotaCredito)
                            {
                                not.Liquidacion = liq;
                                not.LiquidacionComprobante = comp;
                                not.LiquidacionDeduccion = ded;
                            }
                        }
                        foreach (var det in comp.Detalle)
                        {
                            det.LiquidacionComprobante = comp;
                            det.Liquidacion = liq;
                        }
                        foreach (var imp in comp.Impuestos)
                        {
                            imp.Liquidacion = liq;
                            imp.LiquidacionComprobante = comp;
                        }
                    }
                }
                #endregion

                await data.RegistrarLiquidacionesAsync(liquidaciones);

                foreach (var folio in folios) folio.Estatus = FolioEstatus.Generado;

                await data.ActualizarFoliosAsync(folios);

                await procesador.Init();

                foreach (var liquidacion in liquidaciones)
                {
                    if (contable.CobrarAdministrativa)
                    {
                        await foreach (var uuid_admon in GenerarComprobanteAdministrativo(liquidacion, contable, token, basePath, folios))
                        {
                            listaCfdi.Add(uuid_admon);
                        }
                    }

                    if (contable.CobrarManejoCuenta)
                    {
                        await foreach (var uuid_manejo in GenerarComprobanteManejoCuota(liquidacion, contable, token, basePath, folios))
                        {
                            listaCfdi.Add(uuid_manejo);
                        }
                    }
                    //TODO: ALIANZA: Pendiente por definir facturación de comprobante de liquidaciones
                    //await foreach (var uuid_nom in GenerarComprobanteLiquidacion(liquidacion, contable, token, basePath, folios))
                    //{
                    //    listaCfdi.Add(uuid_nom);
                    //}
                }

                data.Commit();

                logger.LogInformation("Termina generación de liquidaciones");

                return new GenericResponse<GenerarLiquidacionesResponse>()
                {
                    Data = new GenerarLiquidacionesResponse
                    {
                        Cantidad = liquidaciones.Count,
                        Errores = erroresLiq
                    },
                    Status = true,
                    Message = "Liquidaciones generadas con éxito"
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al generar las liquidaciones");

                if (listaCfdi.Any())
                {
                    await procesador.Init();
                    foreach (var cfdi in listaCfdi)
                    {
                        var mm = new CancelarComprobanteModel
                        {
                            Motivo = $"Se cancela por error en el guardado de las entidades {ex.Message}",
                            MotivoCancelacion = "03",
                            Detalle = new[]
                            {
                                ComprobanteLogic.CrearCancelarComprobanteDetalleModel(cfdi)
                            }
                        };

                        await foreach ((ComprobanteAbstract comprobante, DateTime fechaComprobante, DimensionFecha fechaCancelacion) in procesador.Cancelar(mm, token, token, basePath))
                        {
                        }
                    }
                }
                
                data.Rollback();

                return new GenericResponse()
                {
                    Status = false,
                    Message = ex.Message
                };
            }
        }

        #region Otros metodos
        private async IAsyncEnumerable<ComprobanteAbstract> GenerarComprobanteAdministrativo(Liquidacion liquidacion, ContableModel contable, string token, string basePath, List<FolioDetalle> folios)
        {
            var mm = new GenerarComprobanteModel
            {
                Tipo = TipoDocumento.CuotaAdministrativa,
                Cardinalidad = Cardinalidad.Uno,
                DatosComprobante = new DatosComprobante
                {
                    CondicionesDePago = "NA",
                    Cuenta = string.Empty,
                    FormaPago = Constants.CFDI.FDP_Efectivo(contable.VersionComprobante),
                    MetodoPago = Constants.CFDI.MDP_PagoUnaExhibicion(contable.VersionComprobante),
                    Moneda = Constants.MONEDA_NACIONAL,
                    UsoCFDI = "G03",
                    Notas = $"Cuota administrativa para liquidacion {liquidacion.Folio}-{liquidacion.Serie}"
                },
                Liquidacion = liquidacion
            };

            await foreach ((ComprobanteAbstract comprobante, DateTime fechaComprobante, DimensionFecha fechaInfo, FolioDetalle folio) in procesador.Procesar(mm, token, basePath))
            {
                if (!comprobante.Timbrado.SeTimbro)
                {
                    throw new Exception($"{comprobante.Timbrado.Status} - {comprobante.Timbrado.Mensaje}");
                }

                Comprobante cfdi = new Comprobante
                {
                    CadenaOriginal = comprobante.Timbrado.CadenaOriginal,
                    CertificadoSAT = comprobante.Timbrado.CertificadoSAT,
                    CartaPorte = JsonDocument.Parse("null"),
                    Cfdi = comprobante.Timbrado.Cfdi,
                    FechaTimbrado = comprobante.Timbrado.FechaTimbrado,
                    Mensaje = comprobante.Timbrado.Mensaje,
                    QrCode = comprobante.Timbrado.QrCode,
                    SelloSAT = comprobante.Timbrado.SelloSAT,
                    Status = comprobante.Timbrado.Status,
                    UUID = comprobante.Timbrado.UUID,
                    VersionTFD = comprobante.Timbrado.VersionTFD,
                    Version = comprobante.Version,
                    Folio = comprobante.Folio,
                    Serie = comprobante.Serie,
                    TipoComprobante = comprobante.TipoDeComprobante,
                    MetodoPago = comprobante.MetodoPago,
                    Estatus = ComprobanteEstatus.Generada,
                    FechaRegistroId = fechaInfo.DimensionFechaId,
                    HoraRegistro = fechaComprobante.TimeOfDay,
                    Token = token,
                    FormaPago = comprobante.FormaPago,
                    SubTotal = comprobante.Saldo.SubTotal,
                    Total = comprobante.Saldo.Total,
                    ImpuestosRetenidos = comprobante.Saldo.ImpuestosRetenidos,
                    ImpuestosTrasladados = comprobante.Saldo.ImpuestosTrasladados,
                    Descuento = comprobante.Saldo.Descuento,
                    Notas = mm.DatosComprobante.Notas
                };
                ComprobanteLiquidacion[] liqs = comprobante.Liquidaciones.Select(e =>
                {
                    e.UUID = cfdi.UUID;
                    return e;
                }).ToArray();
                cfdi.Impuestos = comprobante.ComprobanteImpuestos.Select(e =>
                {
                    e.UUID = cfdi.UUID;
                    e.Comprobante = cfdi;
                    return e;
                }).ToList();

                folios.Add(folio);

                await data.RegisterAsync(cfdi);
                await data.RegisterAllAsync(liqs);
                await data.RegisterAllAsync(comprobante.Pagos);
                await data.RegisterAllAsync(comprobante.ComprobanteImpuestos);

                yield return comprobante;
            }
        }

        private async IAsyncEnumerable<ComprobanteAbstract> GenerarComprobanteManejoCuota(Liquidacion liquidacion, ContableModel contable, string token, string basePath, List<FolioDetalle> folios)
        {
            var mm = new GenerarComprobanteModel
            {
                Tipo = TipoDocumento.ManejoCuenta,
                Cardinalidad = Cardinalidad.Uno,
                DatosComprobante = new DatosComprobante
                {
                    CondicionesDePago = "NA",
                    Cuenta = string.Empty,
                    FormaPago = Constants.CFDI.FDP_Efectivo(contable.VersionComprobante),
                    MetodoPago = Constants.CFDI.MDP_PagoUnaExhibicion(contable.VersionComprobante),
                    Moneda = Constants.MONEDA_NACIONAL,
                    UsoCFDI = "G03",
                    Notas = $"Manejo de cuota para liquidacion {liquidacion.Folio}-{liquidacion.Serie}"
                },
                Liquidacion = liquidacion
            };

            await foreach ((ComprobanteAbstract comprobante, DateTime fechaComprobante, DimensionFecha fechaInfo, FolioDetalle folio) in procesador.Procesar(mm, token, basePath))
            {
                if (!comprobante.Timbrado.SeTimbro)
                {
                    throw new Exception($"{comprobante.Timbrado.Status} - {comprobante.Timbrado.Mensaje}");
                }

                Comprobante cfdi = new Comprobante
                {
                    CadenaOriginal = comprobante.Timbrado.CadenaOriginal,
                    CertificadoSAT = comprobante.Timbrado.CertificadoSAT,
                    CartaPorte = JsonDocument.Parse("null"),
                    Cfdi = comprobante.Timbrado.Cfdi,
                    FechaTimbrado = comprobante.Timbrado.FechaTimbrado,
                    Mensaje = comprobante.Timbrado.Mensaje,
                    QrCode = comprobante.Timbrado.QrCode,
                    SelloSAT = comprobante.Timbrado.SelloSAT,
                    Status = comprobante.Timbrado.Status,
                    UUID = comprobante.Timbrado.UUID,
                    VersionTFD = comprobante.Timbrado.VersionTFD,
                    Version = comprobante.Version,
                    Folio = comprobante.Folio,
                    Serie = comprobante.Serie,
                    TipoComprobante = comprobante.TipoDeComprobante,
                    MetodoPago = comprobante.MetodoPago,
                    Estatus = ComprobanteEstatus.Generada,
                    FechaRegistroId = fechaInfo.DimensionFechaId,
                    HoraRegistro = fechaComprobante.TimeOfDay,
                    Token = token,
                    FormaPago = comprobante.FormaPago,
                    SubTotal = comprobante.Saldo.SubTotal,
                    Total = comprobante.Saldo.Total,
                    ImpuestosRetenidos = comprobante.Saldo.ImpuestosRetenidos,
                    ImpuestosTrasladados = comprobante.Saldo.ImpuestosTrasladados,
                    Descuento = comprobante.Saldo.Descuento,
                    Notas = mm.DatosComprobante.Notas
                };
                ComprobanteLiquidacion[] liqs = comprobante.Liquidaciones.Select(e =>
                {
                    e.UUID = cfdi.UUID;
                    return e;
                }).ToArray();
                cfdi.Impuestos = comprobante.ComprobanteImpuestos.Select(e =>
                {
                    e.UUID = cfdi.UUID;
                    e.Comprobante = cfdi;
                    return e;
                }).ToList();

                folios.Add(folio);

                await data.RegisterAsync(cfdi);
                await data.RegisterAllAsync(liqs);
                await data.RegisterAllAsync(comprobante.Pagos);
                await data.RegisterAllAsync(comprobante.ComprobanteImpuestos);

                yield return comprobante;
            }
        }


        private async IAsyncEnumerable<Guid> GenerarComprobanteLiquidacion(Liquidacion liquidacion, ContableModel contable, string token, string basePath, List<FolioDetalle> folios)
        {
            var mm = new GenerarComprobanteModel
            {
                Tipo = TipoDocumento.Liquidacion,
                Cardinalidad = Cardinalidad.Uno,
                DatosComprobante = new DatosComprobante
                {
                    Cuenta = string.Empty,
                    FormaPago = Constants.CFDI.FDP_Transferencia(contable.VersionComprobante),
                    MetodoPago = Constants.CFDI.MDP_PagoUnaExhibicion(contable.VersionComprobante),
                    Moneda = Constants.MONEDA_NACIONAL,
                    UsoCFDI = "CN01",
                    Notas = $"Liquidacion {liquidacion.Folio}-{liquidacion.Serie}"
                },
                Liquidacion = liquidacion
            };

            await foreach ((ComprobanteAbstract comprobante, DateTime fechaComprobante, DimensionFecha fechaInfo, FolioDetalle folio) in procesador.Procesar(mm, token, basePath))
            {
                if (!comprobante.Timbrado.SeTimbro)
                {
                    throw new Exception($"{comprobante.Timbrado.Status} - {comprobante.Timbrado.Mensaje}");
                }

                Comprobante cfdi = new Comprobante
                {
                    CadenaOriginal = comprobante.Timbrado.CadenaOriginal,
                    CertificadoSAT = comprobante.Timbrado.CertificadoSAT,
                    CartaPorte = JsonDocument.Parse("null"),
                    Cfdi = comprobante.Timbrado.Cfdi,
                    FechaTimbrado = comprobante.Timbrado.FechaTimbrado,
                    Mensaje = comprobante.Timbrado.Mensaje,
                    QrCode = comprobante.Timbrado.QrCode,
                    SelloSAT = comprobante.Timbrado.SelloSAT,
                    Status = comprobante.Timbrado.Status,
                    UUID = comprobante.Timbrado.UUID,
                    VersionTFD = comprobante.Timbrado.VersionTFD,
                    Version = comprobante.Version,
                    Folio = comprobante.Folio,
                    Serie = comprobante.Serie,
                    TipoComprobante = comprobante.TipoDeComprobante,
                    MetodoPago = comprobante.MetodoPago,
                    Estatus = ComprobanteEstatus.Generada,
                    FechaRegistroId = fechaInfo.DimensionFechaId,
                    HoraRegistro = fechaComprobante.TimeOfDay,
                    Token = token,
                    FormaPago = "",
                    SubTotal = comprobante.SubTotal.ToDecimal(),
                    Total = comprobante.Total.ToDecimal(),
                    ImpuestosRetenidos = 0,
                    ImpuestosTrasladados = 0,
                    Descuento = comprobante.Descuento.ToDecimal(),
                    Notas = mm.DatosComprobante.Notas
                };

                var liq = data.Query<ComprobanteLiquidacion>().Where(e => e.LiquidacionId == liquidacion.LiquidacionId).First();
                liq.UUID_Liquidacion = cfdi.UUID;
                liq.CFDI_Liquidacion = cfdi;

                folios.Add(folio);

                await data.RegisterAsync(cfdi);
                await data.UpdateAsync(liq);

                yield return cfdi.UUID;
            }

        }

        public async Task<GenericResponse> BusquedaAsync(BusquedaLiquidacionesRequest model, string token)
        {
            var q = from l in data.BuscarLiquidaciones()
                    select l;

            if (!string.IsNullOrWhiteSpace(model.FolioComprobante))
            {
                q = q.Where(l => l.ComprobanteFolio.Contains(model.FolioComprobante));
            }

            if (!string.IsNullOrWhiteSpace(model.FolioPago))
            {
                q = q.Where(l => l.PagoFolio.Contains(model.FolioPago));
            }

            if (model.FechaPagoComprobante.HasValue)
            {
                q = q.Where(l => l.FechaPago <= model.FechaPagoComprobante.Value);
            }

            if (model.Cliente != null)
            {
                q = q.Where(l => l.ClienteId == model.Cliente.ClienteId);
            }

            if (model.Socio != null)
            {
                q = q.Where(l => l.SocioId == model.Socio.SocioId);
            }

            return new GenericResponse<BuscarLiquidacionModel[]>
            {
                Data = await q.ToArrayAsync(),
                Status = true,
                Message = "Busqueda finalizada"
            };
        }

        public async Task<GenericResponse> CancelarAsync(CancelarLiquidacionRequest model, string token, string tokenAuth, string basePath)
        {
            try
            {
                logger.LogInformation("Inicia la cancelacion de liquidaciones");

                var liquidacion = await data.Query<Liquidacion>().Where(e => e.LiquidacionId == model.LiquidacionId).FirstAsync();

                if (liquidacion.Estatus == Estatus.Inactiva)
                {
                    if (!data.Query<LiquidacionCancelada>().Where(e => e.LiquidacionId == model.LiquidacionId).Any())
                    {
                        goto crearEntidad;
                    }
                    throw new Exception($"La liquidacion {liquidacion.Folio}-{liquidacion.Serie} ya está cancelada.");
                }

                liquidacion.Estatus = Estatus.Inactiva;

            crearEntidad:
                var fecha = DateTime.Now;
                var fechaInfo = await data.ObtenerFechaAsync(fecha.Date);

                data.Begin();

                var liquidacionCancelada = new LiquidacionCancelada
                {
                    LiquidacionId = model.LiquidacionId,
                    FechaCancelacionId = fechaInfo.DimensionFechaId,
                    HoraCancelacion = fecha.TimeOfDay,
                    Motivo = model.Motivo.Motivo,
                    Token = token,
                    Liquidacion = liquidacion
                };

                liquidacion.Poliza = await data.Query<LiquidacionPoliza>().Where(e => e.LiquidacionId == model.LiquidacionId).FirstOrDefaultAsync();

                if (liquidacion.Poliza != null)
                {
                    liquidacion.Poliza.Estatus = LiquidacionChequeEstatus.Cancelado;
                }


                //Descuento de merma por nota de credito
                var nots = data.Query<LiquidacionNotaCredito>().Where(e => e.LiquidacionId == liquidacion.LiquidacionId).ToList();
                foreach (var not in nots)
                {
                    not.Estatus = false;
                }
                var notsids = nots.Select(e => e.RelacionViajeNotaCreditoId).ToList();
                var rels = data.Query<RelacionViajesNotasCredito>().Where(e => notsids.Contains(e.RelacionViajeNotaCreditoId)).ToList();
                foreach (var rel in rels)
                {
                    var not = nots.Where(e => e.RelacionViajeNotaCreditoId == rel.RelacionViajeNotaCreditoId).FirstOrDefault();
                    if (not != null)
                    {
                        rel.Aplicado -= not.Importe;
                        rel.PorAplicar += not.Importe;
                    }
                }

                await data.CancelarLiquidacionAsync(liquidacionCancelada);

                var comprobanteLiq = await data.Query<ComprobanteLiquidacion>().Where(e => e.LiquidacionId == liquidacion.LiquidacionId).FirstOrDefaultAsync();

                if (comprobanteLiq != null)
                {
                    comprobanteLiq.Comprobante.RecoverCFDI();
                    ComprobanteAbstract cfdi = comprobanteLiq.Comprobante.ComprobanteCfdi;
                    var mm = new CancelarComprobanteModel
                    {
                        Motivo = model.Motivo.Motivo,
                        MotivoCancelacion = "02",
                        Detalle = new [] { 
                            ComprobanteLogic.CrearCancelarComprobanteDetalleModel(cfdi)
                        }
                    };
                    await procesador.Init();
                    await foreach ((ComprobanteAbstract comprobante, DateTime fechaComprobante, DimensionFecha fechaCancelacion) in procesador.Cancelar(mm, token, tokenAuth, basePath))
                    {
                        var accion = await comprobanteLogic.AccionSegunEstatus1vez(comprobante.Version, $"{comprobante.Cancelacion.Status}");
                        var message = await accion(mm, token, tokenAuth, comprobante, fechaInfo, fecha);
                        logger.LogInformation(message);
                    }
                }

                data.Commit();
                logger.LogInformation("Termina la cancelacion de liquidaciones");
                return new GenericResponse
                {
                    Status = true,
                    Message = ""
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al cancelar las liquidaciones");
                data.Rollback();
                return new GenericResponse
                {
                    Status = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<Liquidacion> GetAsync(int id)
        {
            return await data.ObtenerLiquidacionPorId(id);
        }

        public async Task<PaginatedResponse<LiquidacionPaginated>> GetPaginatedAsync(PaginatedRequest request)
        {
            return await data.ObtenerPaginadoLiquidacionesAsync(request);
        }

        public async Task<byte[]> GenerateLiquidacionesDocument(int id, string basePath)
        {
            var directoryReports = System.IO.Directory.CreateDirectory(appSettings.ReportsFolder.Base.Replace("~\\", ""));
            var directoryTemp = System.IO.Directory.CreateDirectory($"{appSettings.TempFolder.Replace("~\\", "")}\\liquidaciones");

            string filePath = System.IO.Path.Combine(directoryReports.FullName, appSettings.ReportsFolder.Liquidacion);
            string tempPath = directoryTemp.FullName;

            using Report report = Report.FromFile(filePath);
            report.Dictionary.Connections[0].ConnectionString = configuration.GetSCTConnectionString();
            using PDFSimpleExport pdf = new PDFSimpleExport();
            pdf.ImageDpi = Constants.Settings.PdfImageDpi;
            report.SetParameterValue("id", id);
            report.Prepare();
            report.Export(pdf, $"{tempPath}\\liq_{id}.pdf");
            var pdfFilePath = pdf.GeneratedFiles.First();
            var cfdi = await File.ReadAllBytesAsync(pdfFilePath);
            File.Delete(pdfFilePath);
            return cfdi;
        }

        public async Task<byte[]> GenerateLiquidacionesComprobanteDocument(int id, string basePath)
        {
            var directoryReports = System.IO.Directory.CreateDirectory(appSettings.ReportsFolder.Base.Replace("~\\", ""));
            var directoryTemp = System.IO.Directory.CreateDirectory($"{appSettings.TempFolder.Replace("~\\", "")}\\liquidaciones");

            string filePath = System.IO.Path.Combine(directoryReports.FullName, appSettings.ReportsFolder.LiquidacionComprobante);
            string tempPath = directoryTemp.FullName;

            using Report report = Report.FromFile(filePath);
            report.Dictionary.Connections[0].ConnectionString = configuration.GetSCTConnectionString();
            using PDFSimpleExport pdf = new PDFSimpleExport();
            pdf.ImageDpi = Constants.Settings.PdfImageDpi;
            report.SetParameterValue("id", id);
            report.Prepare();
            report.Export(pdf, $"{tempPath}\\liq_{id}.pdf");
            var pdfFilePath = pdf.GeneratedFiles.First();
            var cfdi = await File.ReadAllBytesAsync(pdfFilePath);
            File.Delete(pdfFilePath);
            return cfdi;
        }

        public async Task<GenericResponse> GenerateCheckAsync(GenerarChequePolizaLiquidacionRequest model, string token, string webRootPath)
        {
            try
            {
                logger.LogInformation("Iniciado - Logic...");
                Banco ban = await data.ObtenerBancoAsync(model.BancoId.Value);
                Liquidacion liq = await data.ObtenerLiquidacionPorId(model.LiquidacionId.Value);
                Socio soc = await data.Query<Socio>().Where(e => e.SocioId == liq.SocioId).FirstOrDefaultAsync();

                DateTime registro = DateTime.Now;
                DimensionFecha dfLiq = await data.Query<DimensionFecha>().Where(e => e.DimensionFechaId == liq.FechaGeneracionId).FirstAsync();
                DimensionFecha dfGen = await data.ObtenerFechaAsync(model.FechaGeneracion.Value);

                if (dfGen.Fecha < dfLiq.Fecha)
                {
                    throw new Exception("La fecha de generación no puede ser anterior a la fecha de liquidación.");
                }

                data.Begin();

                string[] cantidad = liq.Total.ToImporte().Split('.');
                int parteEntera = int.Parse(cantidad[0]);
                int parteDecimal = int.Parse(cantidad[1]);

                var folio = await data.ObtenerSiguienteFolioAsync(Constants.FOLIO_CHEQUES, token, "Folio para cheques", $"LiquidacionId: {model.LiquidacionId}");
                LiquidacionPoliza lc = new LiquidacionPoliza();
                lc.Folio = folio.Folio;
                lc.Serie = folio.Serie;
                lc.Banco = ban.Nombre;
                lc.BancoId = model.BancoId.Value;
                lc.RazonSocial = soc.RazonSocial;
                lc.Referencia = $"{model.Cuenta} - CH:{model.NoCheque}";
                lc.FechaGeneracionId = dfGen.DimensionFechaId;
                lc.Total = liq.Total;
                lc.TotalLetra = $"Son {parteEntera.ToWords(new System.Globalization.CultureInfo("es-mx"))} {parteDecimal}/100 M.N.";
                lc.TipoPoliza = LiquidacionPolizaTipo.Cheque;
                lc.Estatus = LiquidacionChequeEstatus.Generado;
                lc.EstaImpreso = RespuestaSiNo.No;
                lc.TokenCreate = token;
                lc.CreatedOn = registro;

                await data.SaveAsync(lc, 0);

                folio.Estatus = FolioEstatus.Generado;

                await data.ActualizarFoliosAsync(new List<FolioDetalle> { folio });

                data.Commit();

                logger.LogInformation("Finalizado - Logic...");
                return new GenericResponse()
                {
                    Status = true,
                    Message = "Generación de cheque y poliza de pago con éxito"
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error en la generación de cheque y poliza de pago con éxito {model.LiquidacionId}");
                data.Rollback();
                return new GenericResponse()
                {
                    Status = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<GenericResponse> GenerateTransferAsync(GenerarTransferenciaPolizaLiquidacionRequest model, string token, string webRootPath)
        {
            try
            {
                logger.LogInformation("Iniciado - Logic...");
                Banco ban = await data.ObtenerBancoAsync(model.BancoId.Value);
                Liquidacion liq = await data.ObtenerLiquidacionPorId(model.LiquidacionId.Value);
                Socio soc = await data.Query<Socio>().Where(e => e.SocioId == liq.SocioId).FirstOrDefaultAsync();

                DateTime registro = DateTime.Now;
                DimensionFecha dfLiq = await data.Query<DimensionFecha>().Where(e => e.DimensionFechaId == liq.FechaGeneracionId).FirstAsync();
                DimensionFecha dfGen = await data.ObtenerFechaAsync(model.FechaGeneracion.Value);

                if (dfGen.Fecha < dfLiq.Fecha)
                {
                    throw new Exception("La fecha de generación no puede ser anterior a la fecha de liquidación.");
                }

                data.Begin();

                string[] cantidad = liq.Total.ToImporte().Split('.');
                int parteEntera = int.Parse(cantidad[0]);
                int parteDecimal = int.Parse(cantidad[1]);

                var folio = await data.ObtenerSiguienteFolioAsync(Constants.FOLIO_TRANSFERENCIA, token, "Folio para transferencias", $"LiquidacionId: {model.LiquidacionId}");
                LiquidacionPoliza lc = new LiquidacionPoliza();
                lc.Folio = folio.Folio;
                lc.Serie = folio.Serie;
                lc.Banco = ban.Nombre;
                lc.BancoId = model.BancoId.Value;
                lc.RazonSocial = soc.RazonSocial;
                lc.Referencia = $"{model.Cuenta} - TR:{model.Referencia}";
                lc.FechaGeneracionId = dfGen.DimensionFechaId;
                lc.Total = liq.Total;
                lc.TotalLetra = $"Son {parteEntera.ToWords(new System.Globalization.CultureInfo("es-mx"))} {parteDecimal}/100 M.N.";
                lc.TipoPoliza = LiquidacionPolizaTipo.Transferencia;
                lc.Estatus = LiquidacionChequeEstatus.Generado;
                lc.EstaImpreso = RespuestaSiNo.No;
                lc.TokenCreate = token;
                lc.CreatedOn = registro;

                await data.SaveAsync(lc, 0);

                folio.Estatus = FolioEstatus.Generado;

                await data.ActualizarFoliosAsync(new List<FolioDetalle> { folio });

                data.Commit();

                logger.LogInformation("Finalizado - Logic...");
                return new GenericResponse()
                {
                    Status = true,
                    Message = "Generación de cheque y poliza de pago con éxito"
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error en la generación de cheque y poliza de pago con éxito {model.LiquidacionId}");
                data.Rollback();
                return new GenericResponse()
                {
                    Status = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<GenericResponse> DeliverPayAsync(EntregarPagoLiquidacionRequest model, string token, string webRootPath)
        {
            try
            {
                logger.LogInformation("Iniciado - Logic...");

                Liquidacion liq = await data.ObtenerLiquidacionPorId(model.LiquidacionId.Value);

                DateTime registro = DateTime.Now;
                DimensionFecha dfGen = await data.Query<DimensionFecha>().Where(e => e.DimensionFechaId == liq.Poliza.FechaGeneracionId).FirstAsync();
                DimensionFecha dfEnt = await data.ObtenerFechaAsync(model.FechaEntrega.Value);

                if (dfEnt.Fecha < dfGen.Fecha)
                {
                    throw new Exception("La fecha de entrega no puede ser anterior a la fecha de generación.");
                }

                TimeSpan horaEntrega = DateTime.Now.TimeOfDay;

                data.Begin();

                List<LiquidacionPagada> lps = new List<LiquidacionPagada>();
                foreach (var lCom in liq.Comprobantes)
                {
                    LiquidacionPagada lp = new LiquidacionPagada();
                    lp.Estatus = Estatus.Activa;
                    lp.FechaPagoId = dfEnt.DimensionFechaId;
                    lp.HoraPago = horaEntrega;
                    lp.LiquidacionComprobanteId = lCom.LiquidacionComprobanteId;
                    lp.LiquidacionId = liq.LiquidacionId;
                    lp.LiquidacionPolizaId = liq.Poliza.LiquidacionPolizaId;
                    lp.TokenCreate = token;
                    lp.CreatedOn = registro;
                    lps.Add(lp);
                }

                liq.Poliza.FechaEntregaId = dfEnt.DimensionFechaId;
                liq.Poliza.HoraEntrega = horaEntrega;
                liq.Poliza.Estatus = LiquidacionChequeEstatus.Entregado;
                liq.Poliza.LastTokenUpdate = token;
                liq.Poliza.LastUpdateOn = registro;

                await data.SaveAsync(liq.Poliza, liq.Poliza.LiquidacionPolizaId);

                await data.RegisterAllAsync(lps);

                data.Commit();

                logger.LogInformation("Finalizado - Logic...");

                return new GenericResponse()
                {
                    Status = true,
                    Message = "Poliza de pago entregada con éxito"
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error en la entrega de poliza de pago {model.LiquidacionId}");
                data.Rollback();
                return new GenericResponse()
                {
                    Status = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<RegistrarViajesNCResponse> RegistrarViajesNCAsync(RegistrarViajesNCRequest request, string token)
        {
            logger.LogInformation("Registrar Viaje NC Async - Iniciado");
            try
            {

                var nc = await data.Query<NotaCredito>().Where(e => e.NotaCreditoId == request.NotaCreditoId).FirstAsync();
                var asignado = await data.Query<RelacionViajesNotasCredito>().Where(e => e.NotaCreditoId == request.NotaCreditoId).Select(e => e.Importe).SumAsync();
                var disponible = nc.Total - asignado;
                var porAsignar = request.Detalle.Sum(e => e.MontoNC);
                var c = await data.Query<ComprobanteNotaCredito>().Where(e => e.NotaCreditoId == request.NotaCreditoId).Select(e => e.Comprobante).FirstAsync();

                var fechaInfo = await data.ObtenerFechaAsync(DateTime.Today);

                if (disponible.Fix(2) > porAsignar.Fix(2))
                {
                    throw new Exception($"El monto por asignar ({porAsignar:C2}) de esta relación supera el monto disponible ({disponible:C2}) para asignar de la nota de Crédito.");
                }

                data.Begin();

                var relacion = request.Detalle.Select(e =>
                {
                    return new RelacionViajesNotasCredito
                    {
                        Uuid = c.UUID,
                        ContrareciboViajeId = e.ContrareciboViajeId,
                        ContrareciboViajeDetalleId = e.ContrareciboViajeDetalleId,
                        FechaRegistroId = fechaInfo.DimensionFechaId,
                        HoraRegistro = DateTime.Now.TimeOfDay,
                        Importe = e.MontoNC,
                        PorAplicar = e.MontoNC,
                        Aplicado = 0M,
                        NotaCreditoId = e.NotaCreditoId,
                        SocioId = e.SocioId,
                        Token = token
                    };
                });

                await data.RegisterAllAsync(relacion);

                data.Commit();
                logger.LogInformation("Registrar Viaje NC Async - Finalizado");
                return new RegistrarViajesNCResponse();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Registrar Viaje NC Async - Error");
                data.Rollback();
                throw;
            }
        }
        #endregion        

        internal GeneradorLiquidacionAbstract GetGenerator(ComprobanteConfigModel comp_config) => comp_config switch
        {
            //Escenario 0 - Sin notas de credito
            { es_carta_porte: _, viajes: _, socios: _, pagos: _, notas: 0 } => new LiquidacionSinNC(data),

            //Escenario 1 - 1 viaje de 1 socio con 1 pago y 1 nota
            { es_carta_porte: _, viajes: 1, socios: 1, pagos: 1, notas: 1 } => new Liquidacion1NC(data),
            //Escenario 2 - 1 viaje de 1 socio con 1 pago y 2 o mas notas
            { es_carta_porte: _, viajes: 1, socios: 1, pagos: 1, notas: var n } when n > 1 => new Liquidacion1V_1S_1P_NN(data),
            //Escenario 3 - 1 viaje de 1 socio con 2 o mas pagos y 1 nota
            { es_carta_porte: _, viajes: 1, socios: 1, pagos: var p, notas: 1 } when p > 1 => new Liquidacion1V_1S_NP_1NC(data),
            //Escenario 5 - 2 o mas viajes de 1 socio con 1 pago y 1 nota
            { es_carta_porte: _, viajes: var v, socios: 1, pagos: 1, notas: 1 } when v > 1 => new LiquidacionNV_NS_1P_NN(data),
            //Escenario 6 - 2 o mas viajes de 1 socio con 1 pago y 2 o mas notas
            { es_carta_porte: _, viajes: var v, socios: 1, pagos: 1, notas: var n } when v > 1 && n > 1 => new Liquidacion1V_1S_1P_NN(data),
            //Escenario 7 - 2 o mas viajes de 1 socio con 2 o mas pagos y 1 nota
            { es_carta_porte: _, viajes: var v, socios: 1, pagos: var p, notas: 1 } when v > 1 && p > 1 => new LiquidacionNV_NS_1P_NN(data),
            //Escenario 9 - 2 o mas viajes de 2 o mas socios con 1 pago y 1 nota
            { es_carta_porte: _, viajes: var v, socios: var s, pagos: 1, notas: 1 } when v > 1 && s > 1 => new LiquidacionNV_NS_1P_NN(data),
            //Escenario 10 - 2 o mas viajes de 2 o mas socios con 1 pago y 2 o mas notas
            { es_carta_porte: _, viajes: var v, socios: var s, pagos: 1, notas: var n } when v > 1 && s > 1 && n > 1 => new LiquidacionNV_NS_1P_NN(data),
            //Escenario 11 - 2 o mas viajes de 2 o mas socios con 2 o mas pagos y 1 nota
            { es_carta_porte: _, viajes: var v, socios: var s, pagos: var p, notas: 1 } when v > 1 && s > 1 && p > 1 => new LiquidacionNV_NS_1P_NN(data),

            //**Escenario 4 - 1 viaje de 1 socio con 2 o mas pagos y 2 o mas notas
            { es_carta_porte: _, viajes: 1, socios: 1, pagos: var p, notas: var n } when p > 1 && n > 1 => new LiquidacionNV_NS_NP_NN(data),
            //**Escenario 8 - 2 o mas viajes de 1 socio con 2 o mas pagos y 2 o mas notas
            { es_carta_porte: _, viajes: var v, socios: 1, pagos: var p, notas: var n } when v > 1 && p > 1 && n > 1 => new LiquidacionNV_NS_NP_NN(data),
            //**Escenario 12 - 2 o mas viajes de 2 o mas socios con 2 o mas pagos y 2 o mas notas
            { es_carta_porte: _, viajes: var v, socios: var s, pagos: var p, notas: var n } when v > 1 && s > 1 && p > 1 && n > 1 => new LiquidacionNV_NS_NP_NN(data),

            _ => throw new ConfiguracionClaveException(comp_config)
        };
    }

    public class ConfiguracionClaveException : Exception
    {
        public ConfiguracionClaveException(ComprobanteConfigModel comp_config)
            : base($"{TextoViaje(comp_config.viajes)}, {TextoSocio(comp_config.socios)}, {TextoPago(comp_config.pagos)} y {TextoNota(comp_config.notas)}.")
        {

        }

        static string TextoViaje(int viaje) => viaje switch
        {
            1 => "un viaje",
            > 1 => "muchos viajes",
            _ => "sin viajes"
        };

        static string TextoSocio(int socio) => socio switch
        {
            1 => "un socio",
            > 1 => "muchos socios",
            _ => "sin socios"
        };

        static string TextoPago(int pago) => pago switch
        {
            1 => "un pago",
            > 1 => "muchos pagos",
            _ => "sin pagos"
        };

        static string TextoNota(int notas) => notas switch
        {
            1 => "1 nota de crédito",
            > 1 => "muchas notas de crédito",
            _ => "sin notas de crédito"
        };
    }
}


