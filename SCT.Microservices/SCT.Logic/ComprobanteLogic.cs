using FastReport;
using FastReport.Export.PdfSimple;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.DynamicLinq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OfficeOpenXml.Style;
using SCT.CFDI;
using SCT.CFDI.Models.Complementos.v2_0;
using SCT.CFDI.Models.v4_0;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.CFDI;
using SCT.Common.Models.Pagination;
using SCT.Common.Models.Settings;
using SCT.Common.Models.TableFunctions;
using SCT.Common.Operaciones;
using SCT.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text.Json;
using System.Threading.Tasks;
using ent = SCT.Common.Entities;
using v33 = SCT.CFDI.Models.v3_3;
using v40 = SCT.CFDI.Models.v4_0;

namespace SCT.Logic
{

    public class ComprobanteLogic : IComprobanteLogic
    {
        #region Variables
        private readonly ILogger<ComprobanteLogic> logger;
        private readonly ISCTData data;
        private readonly ProcesadorComprobantes procesador;
        private readonly AppSettings appSettings;
        private readonly AppSecureSettings secure;
        private readonly IConfiguration configuration;
        private readonly ISettingLogic settingLogic;
        private ContableModel contable;
        #endregion

        public ComprobanteLogic(ILogger<ComprobanteLogic> logger, ISCTData data, ISettingLogic settingLogic, ProcesadorComprobantes procesador, AppSettings appSettings, AppSecureSettings secure, IConfiguration configuration)
        {
            procesador.Init(data);
            this.logger = logger;
            this.data = data;
            this.procesador = procesador;
            this.appSettings = appSettings;
            this.configuration = configuration;
            this.settingLogic = settingLogic;
        }

        #region Generadores
        public async Task<GenericResponse> GenerarAsync(GenerarComprobanteModel model, string token, string basePath)
        {
            GenericResponse<Guid[]> response = new GenericResponse<Guid[]>();
            var listaCfdi = new List<ComprobanteAbstract>();
            try
            {
                logger.LogInformation("Iniciar la generación de comprobantes");
                await procesador.Init();
                data.Begin();

                List<Guid> guids = new List<Guid>();
                List<ent.FolioDetalle> folioDetalles = new List<ent.FolioDetalle>();
                var contable = await settingLogic.ObtenerContable();

                await foreach (var res in procesador.Procesar(model, token, basePath))
                {
                    (ComprobanteAbstract comprobante, DateTime fecha, ent.DimensionFecha fechaInfo, ent.FolioDetalle folio) = res;
                    if (!comprobante.Timbrado.SeTimbro)
                    {
                        throw new Exception($"{comprobante.Timbrado.Status} - {comprobante.Timbrado.Mensaje}");
                    }

                    (ent.Comprobante cfdi, ent.ComprobanteCuota[] cuotas, ent.ComprobanteViaje[] viajes) =
                        contable.VersionComprobante switch
                        {
                            "3.3" => CrearComprobante3_3(res, token, model),
                            "4.0" => CrearComprobante4_0(res, token, model)
                        };

                    folioDetalles.Add(folio);
                    guids.Add(cfdi.UUID);
                    folio.Estatus = FolioEstatus.Generado;
                    folio.Descripcion = Constants.Folios.Generado;

                    listaCfdi.Add(comprobante);

                    await data.RegisterAsync(cfdi);
                    await data.RegisterAllAsync(cuotas);
                    await data.RegisterAllAsync(viajes);
                    await data.RegisterAllAsync(comprobante.Pagos);
                    await data.RegisterAllAsync(comprobante.ComprobanteImpuestos);
                }

                await data.ActualizarFoliosAsync(folioDetalles);

                data.Commit();

                var qFolios = folioDetalles.Select((f) => $"{f.Folio}-{f.Serie}");

                var foliosGenerados = folioDetalles.Count == 1
                    ? qFolios.First()
                    : folioDetalles.Count > 1
                        ? qFolios.Aggregate((a, b) => $"{a}, {b}")
                        : "(NO SE GENERÓ NINGUN COMPROBANTE)";

                response.Data = guids.ToArray();
                response.Message = $"Se han generado los comprobantes con folio(s) {foliosGenerados} correctamente";
                response.Status = true;
                logger.LogInformation("Generación de comprobantes completada");
                return response;
            }
            catch (Exception ex)
            {
                data.Rollback();
                if (listaCfdi.Any())
                {
                    await procesador.Init();
                    foreach (var cfdi in listaCfdi)
                    {
                        var mm = new CancelarComprobanteModel
                        {
                            Motivo = $"Se cancela por error en el guardado de las entidades {ex.Message}",
                            MotivoCancelacion = "03",
                            Detalle = new[] {
                                CrearCancelarComprobanteDetalleModel(cfdi)
                            }
                        };

                        await foreach ((ComprobanteAbstract comprobante, DateTime fechaComprobante, DimensionFecha fechaCancelacion) in procesador.Cancelar(mm, token, token, basePath))
                        {
                        }
                    }
                }

                response.Message = ex.ToString();
                logger.LogError(ex, "Error en la generación de comprobantes");
                return response;
            }
        }

        public async Task<GenericResponse> GenerarCartaPorteAsync(GenerarCartaPorteModel model, string token, string basePath)
        {
            GenericResponse<List<Guid>> response = new GenericResponse<List<Guid>>();
            response.Data = new List<Guid>();
            var listaCfdi = new List<ComprobanteAbstract>();
            ContableModel contable = null;
            try
            {
                logger.LogInformation("Iniciar la generación de comprobantes de ingreso con carta porte.");
                await procesador.Init();
                data.Begin();
                string folioGenerado = string.Empty;

                contable = await settingLogic.ObtenerContable();

                var folios = new List<string>();

                List<ent.FolioDetalle> folioDetalles = new List<ent.FolioDetalle>();
                await foreach (var res in procesador.ProcesarCartaPorte(model, token, basePath))
                {
                    (ComprobanteAbstract comprobante, DateTime fecha, ent.DimensionFecha fechaInfo, ent.FolioDetalle folio) = res;

                    if (!comprobante.Timbrado.SeTimbro)
                    {
                        throw new Exception($"{comprobante.Timbrado.Status} - {comprobante.Timbrado.Mensaje}");
                    }

                    var jsonOptions = new JsonSerializerOptions { WriteIndented = true, IgnoreNullValues = true };

                    listaCfdi.Add(comprobante);

                    object cartaPorte = $"{contable.VersionComprobante}-{contable.VersionCartaPorte}" switch
                    {
                        "4.0-2.0" => (comprobante as Comprobante4_CP2).Complemento.CartaPorte,
                        "4.0-3.0" => (comprobante as Comprobante4_CP3).Complemento.CartaPorte,
                        "4.0-3.1" => (comprobante as Comprobante4_CP3_1).Complemento.CartaPorte,
                        _ => null
                    };

                    var cartaPorteJson =
                        cartaPorte == null ? "null" : JsonSerializer.Serialize(new { CartaPorte = cartaPorte }, jsonOptions);

                    (ent.Comprobante cfdi, ent.ComprobanteCuota[] cuotas, ent.ComprobanteViaje[] viajes) =
                        contable.VersionComprobante switch
                        {
                            "4.0" => CrearComprobante4_0(res, token, model, cartaPorteJson)
                        };

                    folio.Estatus = FolioEstatus.Generado;
                    folio.Descripcion = Constants.Folios.Generado;
                    folioDetalles.Add(folio);

                    folioGenerado = $"{folio.Folio}-{folio.Serie}";

                    folios.Add(folioGenerado);

                    response.Data.Add(cfdi.UUID);

                    await data.RegisterAsync(cfdi);
                    await data.RegisterAllAsync(cuotas);
                    await data.RegisterAllAsync(viajes);
                    await data.RegisterAllAsync(comprobante.ComprobanteImpuestos);
                }
                data.Commit();

                await data.ActualizarFoliosAsync(folioDetalles);

                response.Message = $"Se han generado los siguientes comprobante con carta porte:<br /><div class='cfdi-container'>{folios.Select(e=>$"<span>{e}</span>").Aggregate((a,b)=> $"{a}{b}")}</div>.";
                response.Status = true;
                logger.LogInformation("Generación de comprobantes de ingreso con carta porte generada con éxito.");
                return response;
            }
            catch (Exception ex)
            {
                data.Rollback();
                if (listaCfdi.Any())
                {
                    await procesador.Init();
                    foreach (var cfdi in listaCfdi)
                    {
                        var mm = new CancelarComprobanteModel
                        {
                            Motivo = $"Se cancela por error en el guardado de las entidades {ex.Message}",
                            MotivoCancelacion = "03",
                            Detalle = new [] { 
                                CrearCancelarComprobanteDetalleModel(cfdi)
                            }
                        };

                        await foreach (ResultadoCancelacion cancelacion in procesador.CancelarSinEntidades(mm, contable.VersionComprobante, token, token, basePath))
                        {
                        }
                    }
                }
                response.Message = ex.ToString();
                logger.LogError(ex, "Error en la generación de comprobantes de ingreso con carta porte.");
                return response;
            }
            finally
            {

            }
        }

        public async Task<GenericResponse> GenerarNotaCreditoAsync(GenerarNotaCreditoModel model, string token, string basePath)
        {
            GenericResponse<Guid> response = new GenericResponse<Guid>();
            var listaCfdi = new List<ComprobanteAbstract>();
            var fecha = DateTime.Today;
            ent.DimensionFecha fechaInfo = null;
            try
            {
                logger.LogInformation("Iniciar la generación de notas de crédito.");
                await procesador.Init();
                data.Begin();
                string folioGenerado = string.Empty;

                var contable = await settingLogic.ObtenerContable();

                if (string.IsNullOrWhiteSpace(contable.SerieNotaCredito))
                {
                    throw new Exception("No se ha configurado el valor de la serie para los comprobantes de nota de crédito.");
                }

                var uuid = new Guid(model.Informacion.UUID);

                var comprobanteBDQuery =
                    from c in data.Query<ent.Comprobante>().Where(e => e.UUID == uuid && e.Estatus == ComprobanteEstatus.Generada)
                    join cp in data.Query<ent.ComprobantePago>().Where(e => e.Estatus == ComprobantePagoEstatus.Pagado) on c.UUID equals cp.UUID_Comprobante into gcp
                    from dcp in gcp.DefaultIfEmpty()
                    where dcp != null
                    select c;

                if (comprobanteBDQuery.Any())
                {
                    throw new Exception("El comprobante no debe estar pagado, favor de cancelar sus pagos para continuar.");
                }

                ent.FolioDetalle folioNC = await data.ObtenerSiguienteFolioAsync(Constants.FOLIO_NOTA_CREDITO, token, "Serie para las notas de credito");
                fechaInfo = await data.ObtenerFechaAsync(fecha);

                CalcularSaldoNotaCreditoOperation operation = new CalcularSaldoNotaCreditoOperation(model.Informacion, data);
                model.Informacion = await operation.Execute();

                {
                    var impuestos = await data.Query<ent.Comprobante>().Where(e => e.UUID == uuid).SelectMany(e => e.Impuestos).ToListAsync();
                    var imp_ret = 0M;
                    var imp_tra = 0M;
                    var subtotal = model.Informacion.SubTotal.Fix(Constants.IMPORTE);
                    if (model.Informacion.CalcularImpuestos)
                    {
                        imp_tra = impuestos.Where(e => e.TipoImpuesto == Constants.TipoImpuesto.TRASLADO).Select(e => e.TasaOCuota).Sum();
                        if (!model.Informacion.ExcluirRetenciones)
                        {
                            imp_ret = impuestos.Where(e => e.TipoImpuesto == Constants.TipoImpuesto.RETENCION).Select(e => e.TasaOCuota).Sum();
                        }
                    }
                    var retencio = (subtotal * imp_ret).Fix(Constants.IMPORTE);
                    var traslado = (subtotal * imp_tra).Fix(Constants.IMPORTE);
                    var total = subtotal + traslado - retencio;

                    if (Math.Abs(total - model.Informacion.Total) != 0)
                    {
                        model.Informacion.SubTotal = subtotal;
                        model.Informacion.Retenciones = retencio;
                        model.Informacion.Traslados = traslado;
                        model.Informacion.Total = total;
                    }
                }

                var nc = new NotaCredito
                {
                    ClienteId = model.Informacion.ClienteId,
                    Estatus = Estatus.Activa,
                    HoraGeneracion = DateTime.Now.TimeOfDay,
                    HoraRegistro = DateTime.Now.TimeOfDay,
                    FechaGeneracionId = fechaInfo.DimensionFechaId,
                    FechaRegistroId = fechaInfo.DimensionFechaId,
                    Folio = $"{folioNC.Folio}",
                    Serie = folioNC.Serie,
                    SubTotal = model.Informacion.SubTotal,
                    Retenciones = model.Informacion.Retenciones,
                    Traslados = model.Informacion.Traslados,
                    Total = model.Informacion.Total,
                    Token = token
                };

                await data.RegisterAsync(nc);

                var ncd = new List<NotaCreditoDetalle>();
                foreach (var det in model.Informacion.Detalle)
                {
                    ncd.Add(new NotaCreditoDetalle
                    {
                        Descripcion = det.Descripcion,
                        Estatus = Estatus.Activa,
                        Importe = det.Importe,
                        NotaCreditoId = nc.NotaCreditoId,
                    });
                }
                ;

                await data.RegisterAllAsync(ncd);

                List<ent.FolioDetalle> folioDetalles = new List<ent.FolioDetalle>();
                await foreach (var res in procesador.ProcesarNotaCredito(model, token, basePath))
                {
                    (ComprobanteAbstract comprobante, DateTime _fecha, ent.DimensionFecha _fechaInfo, ent.FolioDetalle folio) = res;

                    if (!comprobante.Timbrado.SeTimbro)
                    {
                        throw new Exception($"{comprobante.Timbrado.Status} - {comprobante.Timbrado.Mensaje}");
                    }

                    var jsonOptions = new JsonSerializerOptions { WriteIndented = true, IgnoreNullValues = true };

                    (ent.Comprobante cfdi, ent.ComprobanteNotaCredito[] ncs) =
                        contable.VersionComprobante switch
                        {
                            "4.0" => CrearComprobante4_0(res, token, model, nc)
                        };

                    folio.Estatus = FolioEstatus.Generado;
                    folio.Descripcion = Constants.Folios.Generado;
                    folioDetalles.Add(folio);

                    folioGenerado = $"{folio.Folio}-{folio.Serie}";

                    response.Data = cfdi.UUID;

                    listaCfdi.Add(comprobante);

                    await data.RegisterAsync(cfdi);
                    await data.RegisterAllAsync(ncs);
                    if (comprobante.ComprobanteImpuestos != null && comprobante.ComprobanteImpuestos.Any())
                    {
                        await data.RegisterAllAsync(comprobante.ComprobanteImpuestos);
                    }
                }

                data.Commit();

                folioNC.Estatus = FolioEstatus.Generado;
                folioDetalles.Add(folioNC);

                await data.ActualizarFoliosAsync(folioDetalles);

                response.Message = $"Se ha generado la nota de crédito con folio {folioGenerado}.";
                response.Status = true;
                logger.LogInformation($"Generación de nota de crédito \"{folioGenerado}\" finalizada con éxito.");
                return response;
            }
            catch (Exception ex)
            {
                data.Rollback();

                if (listaCfdi.Any())
                {
                    await procesador.Init();
                    foreach (var cfdi in listaCfdi)
                    {
                        var mm = new CancelarComprobanteModel
                        {
                            Motivo = $"Se cancela por error en el guardado de las entidades {ex.Message}",
                            MotivoCancelacion = "03",
                            Detalle = new [] { 
                                CrearCancelarComprobanteDetalleModel(cfdi)
                            }
                        };

                        await foreach ((ComprobanteAbstract comprobante, DateTime fechaComprobante, DimensionFecha fechaCancelacion) in procesador.Cancelar(mm, token, token, basePath))
                        {
                        }
                    }
                }

                response.Message = ex.ToString();
                logger.LogError(ex, "Error en la generación de comprobantes de ingreso con carta porte.");
                return response;
            }
            finally
            {

            }
        }
        #endregion

        #region Cancelaciones
        public async Task<GenericResponse> CancelarAsync(CancelarComprobanteModel model, string token, (int, string) auth, string basePath)
        {
            GenericResponse response = new GenericResponse();
            try
            {
                logger.LogInformation("Iniciar la cancelación de comprobantes");
                this.contable = await settingLogic.ObtenerContable();
                var generales = await settingLogic.ObtenerGenerales();
                model.RfcEmisor = generales.Rfc;
                await procesador.Init();
                data.Begin();
                (int authId, string authToken) = auth;
                await foreach ((ComprobanteAbstract comprobante, DateTime fecha, ent.DimensionFecha fechaInfo) in procesador.Cancelar(model, token, authToken, basePath))
                {
                    var accion = await AccionSegunEstatus1vez(comprobante.Version, $"{comprobante.Cancelacion.Status}");
                    response.Message = await accion(model, token, authToken, comprobante, fechaInfo, fecha);
                }
                data.Commit();
                response.Status = true;
                logger.LogInformation("Cancelación de comprobantes terminada");
                return response;
            }
            catch (Exception ex)
            {
                data.Rollback();
                response.Message = ex.Message;
                logger.LogError(ex, "Error en la generación de comprobantes");
                return response;
            }
        }

        public async Task<GenericResponse> CancelarPagoAsync(CancelarComprobanteModel model, string token, (int, string) auth, string basePath)
        {
            GenericResponse response = new GenericResponse();
            try
            {
                logger.LogInformation("Iniciar la cancelación de comprobantes de pago");
                var generales = await settingLogic.ObtenerGenerales();
                model.RfcEmisor = generales.Rfc;
                await procesador.Init();
                data.Begin();
                (int authId, string authToken) = auth;
                await foreach ((ComprobanteAbstract comprobante, DateTime fecha, ent.DimensionFecha fechaInfo) in procesador.Cancelar(model, token, authToken, basePath))
                {
                    var accion = AccionPagoSegunEstatus($"{comprobante.Cancelacion.Status}");
                    response.Message = await accion(model, token, authToken, comprobante, fechaInfo, fecha);
                }
                data.Commit();
                response.Status = true;
                logger.LogInformation("Cancelación de comprobantes de pago terminada");
                return response;
            }
            catch (Exception ex)
            {
                data.Rollback();
                response.Message = ex.Message;
                logger.LogError(ex, "Error en la generación de comprobantes de pago");
                return response;
            }
        }

        public async Task<GenericResponse> VerificarCancelacionAsync()
        {
            GenericResponse response = new GenericResponse();
            try
            {
                logger.LogInformation("Iniciar la verificacion de cancelación de comprobantes");
                this.contable = await settingLogic.ObtenerContable();
                await procesador.Init();
                data.Begin();
                await foreach (var (comprobanteInfo, comprobante, fecha, fechaInfo) in procesador.VerificarCancelacion())
                {
                    var can = comprobante.Cancelacion;
                    var accion = await AccionSegunEstatusNvez(comprobante.Version, $"{can.Status}");
                    if (accion != null)
                    {
                        GenericResponse genericResponse = response;
                        genericResponse.Message = await accion(comprobanteInfo, comprobante, fechaInfo, fecha);
                    }
                }
                data.Commit();
                response.Status = true;
                logger.LogInformation("Verificacion de cancelación de comprobantes terminada");
                return response;
            }
            catch (Exception ex2)
            {
                data.Rollback();
                Exception ex = ex2;
                data.Rollback();
                response.Message = ex.Message;
                logger.LogError(ex, "Error en la verificación de cancelación de comprobantes");
                return response;
            }
        }
        #endregion

        #region Paginados
        public async Task<PaginatedResponse<ComprobanteNewModel>> GetPaginatedAsync(PaginatedRequest request)
        {
            return await data.ObtenerComprobantesPaginadosAsync(request);
        }

        public async Task<PaginatedResponse<ComprobanteModel>> GetPaginatedCanceladasAsync(PaginatedRequest request)
        {
            return await data.ObtenerComprobantesCanceladosPaginadosAsync(request);
        }

        public async Task<PaginatedResponse<object>> GetPaginatedNCAsync(PaginatedRequest request)
        {
            return await data.ObtenerComprobantesNCPaginadosAsync(request);
        }
        #endregion

        #region Marcadores
        public async Task<Func<CancelarComprobanteModel, string, string, ComprobanteAbstract, ent.DimensionFecha, DateTime, Task<string>>> AccionSegunEstatus1vez(string version, string estatusUUID)
        {
            var cancelCodes = await settingLogic.ObtenerCancelation(version);
            var status = int.Parse(estatusUUID);

            if (cancelCodes.ToCancel.Contains(status))
            {
                return MarcarComoCancelada;
            }
            else if(cancelCodes.ToPending.Contains(status))
            {
                return MarcarComoEnProcesoDeCancelacion;
            }
            return NoProcesar;
        }

        public async Task<Func<ent.Comprobante, ComprobanteAbstract, ent.DimensionFecha, DateTime, Task<string>>> AccionSegunEstatusNvez(string version, string estatusUUID)
        {
            var cancelCodes = await settingLogic.ObtenerCancelation(version);
            var status = int.Parse(estatusUUID);

            if (cancelCodes.ToCancel.Contains(status))
            {
                return MarcarComoCanceladaEstabanEnProceso;
            }
            else if (cancelCodes.ToReject.Contains(status))
            {
                return MarcarComoRechazadaPorReceptor;
            }
            else if (cancelCodes.ToActive.Contains(status))
            {
                return MarcarComoActivaEstabanEnProceso;
            }
            return null;
        }

        public async Task<Func<CancelarComprobanteModel, string, string, ComprobanteAbstract, ent.DimensionFecha, DateTime, Task<string>>> AccionSegunEstatusPago(string version, string estatusUUID)
        {
            var cancelCodes = await settingLogic.ObtenerCancelation(version);
            var status = int.Parse(estatusUUID);

            if (cancelCodes.ToCancel.Contains(status))
            {
                return MarcarPagoComoCancelada;
            }
            if (cancelCodes.ToReject.Contains(status))
            {
                return MarcarPagoComoRechazadaPorReceptor;
            }
            else if (cancelCodes.ToPending.Contains(status))
            {
                return MarcarPagoComoEnProcesoDeCancelacion;
            }
            return NoProcesar;
        }

        public Func<CancelarComprobanteModel, string, string, ComprobanteAbstract, ent.DimensionFecha, DateTime, Task<string>> AccionPagoSegunEstatus(string estatusUUID) =>
            estatusUUID switch
            {
                "201" => MarcarPagoComoCancelada,
                "202" => MarcarPagoComoCancelada,
                "211" => MarcarPagoComoEnProcesoDeCancelacion,
                _ => NoProcesar,
            };

        private async Task CrearCancelacion(CancelarComprobanteModel model, string token, ComprobanteAbstract comprobante, DimensionFecha fechaInfo, DateTime fecha, int auth)
        {
            ent.ComprobanteCancelado canc = await data.Query<ent.ComprobanteCancelado>().Where(e => e.UUID == comprobante.Cancelacion.UUID).FirstOrDefaultAsync();
            if (canc == null)
            {
                canc = new ent.ComprobanteCancelado
                {
                    StatusUUID = $"{comprobante.Cancelacion.Status}",
                    Mensaje = comprobante.Cancelacion.Mensaje,
                    Status = comprobante.Cancelacion.Status,
                    UUID = comprobante.Cancelacion.UUID,
                    MotivoCancelacion = model.MotivoCancelacion,
                    FechaCancelacionId = fechaInfo.DimensionFechaId,
                    HoraCancelacion = fecha.TimeOfDay,
                    Motivo = model.Motivo,
                    Token = token,
                    AuthorizationId = auth
                };

                await data.RegisterAsync(canc);
            }
            else
            {
                canc.StatusUUID = $"{comprobante.Cancelacion.Status}";
                canc.Mensaje = comprobante.Cancelacion.Mensaje;
                canc.Status = comprobante.Cancelacion.Status;
                canc.MotivoCancelacion = model.MotivoCancelacion;
                await data.UpdateAsync(canc,
                    (ent.ComprobanteCancelado e) => e.StatusUUID,
                    (ent.ComprobanteCancelado e) => e.Mensaje,
                    (ent.ComprobanteCancelado e) => e.Status,
                    (ent.ComprobanteCancelado e) => e.MotivoCancelacion);
            }
        }

        private async Task ActualizarCancelacion(ent.Comprobante cfdi, ComprobanteAbstract comprobante, ComprobanteCancelado cfdi_cancel)
        {
            cfdi.UUID = comprobante.Cancelacion.UUID;
            cfdi.Mensaje = comprobante.Cancelacion.Mensaje;
            cfdi.Status = comprobante.Cancelacion.Status;
            cfdi_cancel.StatusUUID = $"{comprobante.Cancelacion.Status}";
            cfdi_cancel.Mensaje = comprobante.Cancelacion.Mensaje;
            cfdi_cancel.Status = comprobante.Cancelacion.Status;
            await data.UpdateAsync(cfdi, (ent.Comprobante e) => e.Estatus);
            await data.UpdateAsync(cfdi_cancel, (ent.ComprobanteCancelado e) => e.Status, (ent.ComprobanteCancelado e) => e.StatusUUID, (ent.ComprobanteCancelado e) => e.Mensaje);
        }

        public async Task<string> MarcarComoCancelada(CancelarComprobanteModel model, string token, string tokenAuth, ComprobanteAbstract comprobante, ent.DimensionFecha fechaInfo, DateTime fecha)
        {
            ent.Comprobante cfdi = await (from e in data.Query<ent.Comprobante>()
                                          where e.UUID == comprobante.Cancelacion.UUID
                                          select e).FirstAsync();
            ent.ComprobantePago[] cfdi_pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                      where e.UUID_Comprobante == comprobante.Cancelacion.UUID
                                                      select e).ToArrayAsync();
            cfdi.Estatus = ComprobanteEstatus.Cancelada;
            var auth = await data.Query<ent.Authorization>().Where(e => e.Token == tokenAuth).Select(e => e.AuthorizationId).FirstAsync();

            cfdi_pagos = cfdi_pagos.Select(delegate (ent.ComprobantePago e)
            {
                e.Estatus = ComprobantePagoEstatus.ComprobanteCancelado;
                return e;
            }).ToArray();
            await data.UpdateAsync(cfdi, (ent.Comprobante e) => e.Estatus);
            await data.UpdateManyAsync(cfdi_pagos, (ent.ComprobantePago e) => e.Estatus);
            await CrearCancelacion(model, token, comprobante, fechaInfo, fecha, auth);
            await CancelaNC(model, comprobante);
            return comprobante.Cancelacion.Mensaje;
        }

        public async Task<string> MarcarComoEnProcesoDeCancelacion(CancelarComprobanteModel model, string token, string tokenAuth, ComprobanteAbstract comprobante, ent.DimensionFecha fechaInfo, DateTime fecha)
        {
            ent.Comprobante cfdi = await (from e in data.Query<ent.Comprobante>()
                                          where e.UUID == comprobante.Cancelacion.UUID
                                          select e).FirstAsync();
            ent.ComprobantePago[] cfdi_pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                      where e.UUID_Comprobante == comprobante.Cancelacion.UUID
                                                      select e).ToArrayAsync();
            cfdi.Estatus = ComprobanteEstatus.EnProcesoCancelacion;
            var auth = await data.Query<ent.Authorization>().Where(e => e.Token == tokenAuth).Select(e => e.AuthorizationId).FirstAsync();

            cfdi_pagos = cfdi_pagos.Select(delegate (ent.ComprobantePago e)
            {
                e.Estatus = ComprobantePagoEstatus.ComprobanteEnProcesoCancelacion;
                return e;
            }).ToArray();
            await data.UpdateAsync(cfdi, (ent.Comprobante e) => e.Estatus);
            await data.UpdateManyAsync(cfdi_pagos, (ent.ComprobantePago e) => e.Estatus);
            await CrearCancelacion(model, token, comprobante, fechaInfo, fecha, auth);
            await CancelaNC(model, comprobante);
            return comprobante.Cancelacion.Mensaje;
        }

        public async Task<string> MarcarComoRechazadaPorReceptor(ent.Comprobante model, ComprobanteAbstract comprobante, ent.DimensionFecha fechaInfo, DateTime fecha)
        {
            ent.Comprobante cfdi = await (from e in data.Query<ent.Comprobante>()
                                          where e.UUID == comprobante.Cancelacion.UUID
                                          select e).FirstAsync();
            ent.ComprobantePago[] cfdi_pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                      where e.UUID_Comprobante == comprobante.Cancelacion.UUID
                                                      select e).ToArrayAsync();
            ent.ComprobanteCancelado cfdi_cancel = await (from e in data.Query<ent.ComprobanteCancelado>()
                                                          where e.UUID == comprobante.Cancelacion.UUID
                                                          select e).FirstOrDefaultAsync();

            cfdi.Estatus = ComprobanteEstatus.Generada;
            cfdi_pagos = cfdi_pagos.Select(delegate (ent.ComprobantePago e)
            {
                e.Estatus = ComprobantePagoEstatus.Pagado;
                return e;
            }).ToArray();
            await ActualizarCancelacion(cfdi, comprobante, cfdi_cancel);
            await data.UpdateManyAsync(cfdi_pagos, (ent.ComprobantePago e) => e.Estatus);
            await DescancelaNC(model, comprobante);
            return comprobante.Cancelacion.Mensaje;
        }

        public async Task<string> MarcarComoCanceladaEstabanEnProceso(ent.Comprobante cfdi, ComprobanteAbstract comprobante, ent.DimensionFecha fechaInfo, DateTime fecha)
        {
            logger.LogInformation($"Cancelando comprobante {cfdi.UUID} en BD");
            ent.ComprobanteCancelado cfdi_cancel = await (from e in data.Query<ent.ComprobanteCancelado>()
                                                          where e.UUID == cfdi.UUID
                                                          select e).FirstOrDefaultAsync();
            ent.ComprobantePago[] cfdi_pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                      where e.UUID_Comprobante == comprobante.Cancelacion.UUID
                                                      select e).ToArrayAsync();
            cfdi.Estatus = ComprobanteEstatus.Cancelada;
            cfdi_pagos = cfdi_pagos.Select(delegate (ent.ComprobantePago e)
            {
                e.Estatus = ComprobantePagoEstatus.ComprobanteCancelado;
                return e;
            }).ToArray();
            await ActualizarCancelacion(cfdi, comprobante, cfdi_cancel);
            await data.UpdateManyAsync(cfdi_pagos, (ent.ComprobantePago e) => e.Estatus);
            return comprobante.Cancelacion.Mensaje;
        }

        public async Task<string> MarcarComoActivaEstabanEnProceso(ent.Comprobante cfdi, ComprobanteAbstract comprobante, ent.DimensionFecha fechaInfo, DateTime fecha)
        {
            logger.LogInformation($"Activando comprobante {cfdi.UUID} en BD");
            ent.ComprobanteCancelado cfdi_cancel = await (from e in data.Query<ent.ComprobanteCancelado>()
                                                          where e.UUID == cfdi.UUID
                                                          select e).FirstOrDefaultAsync();
            ent.ComprobantePago[] cfdi_pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                      where e.UUID_Comprobante == comprobante.Cancelacion.UUID
                                                      select e).ToArrayAsync();
            cfdi.Estatus = ComprobanteEstatus.Generada;
            cfdi_pagos = cfdi_pagos.Select(delegate (ent.ComprobantePago e)
            {
                e.Estatus = ComprobantePagoEstatus.Pagado;
                return e;
            }).ToArray();
            await ActualizarCancelacion(cfdi, comprobante, cfdi_cancel);
            await data.UpdateManyAsync(cfdi_pagos, (ent.ComprobantePago e) => e.Estatus);
            return comprobante.Cancelacion.Mensaje;
        }

        public async Task<string> MarcarPagoComoCancelada(CancelarComprobanteModel model, string token, string tokenAuth, ComprobanteAbstract comprobante, ent.DimensionFecha fechaInfo, DateTime fecha)
        {
            ent.Comprobante cfdi = await (from e in data.Query<ent.Comprobante>()
                                          where e.UUID == comprobante.Cancelacion.UUID
                                          select e).FirstAsync();
            ent.ComprobantePago[] cfdi_pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                      where e.UUID_Pago == comprobante.Cancelacion.UUID
                                                      select e).ToArrayAsync();
            cfdi.Estatus = ComprobanteEstatus.Cancelada;
            var auth = await data.Query<ent.Authorization>().Where(e => e.Token == tokenAuth).Select(e => e.AuthorizationId).FirstAsync();
            cfdi_pagos = cfdi_pagos.Select(delegate (ent.ComprobantePago e)
            {
                e.Estatus = ComprobantePagoEstatus.ComprobanteCancelado;
                return e;
            }).ToArray();
            await data.UpdateAsync(cfdi, (ent.Comprobante e) => e.Estatus);
            await data.UpdateManyAsync(cfdi_pagos, (ent.ComprobantePago e) => e.Estatus);
            await CrearCancelacion(model, token, comprobante, fechaInfo, fecha, auth);
            return comprobante.Cancelacion.Mensaje;
        }

        public async Task<string> MarcarPagoComoEnProcesoDeCancelacion(CancelarComprobanteModel model, string token, string tokenAuth, ComprobanteAbstract comprobante, ent.DimensionFecha fechaInfo, DateTime fecha)
        {
            ent.Comprobante cfdi = await (from e in data.Query<ent.Comprobante>()
                                          where e.UUID == comprobante.Cancelacion.UUID
                                          select e).FirstAsync();
            ent.ComprobantePago[] cfdi_pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                      where e.UUID_Pago == comprobante.Cancelacion.UUID
                                                      select e).ToArrayAsync();
            cfdi.Estatus = ComprobanteEstatus.EnProcesoCancelacion;
            var auth = await data.Query<ent.Authorization>().Where(e => e.Token == tokenAuth).Select(e => e.AuthorizationId).FirstAsync();
            cfdi_pagos = cfdi_pagos.Select(delegate (ent.ComprobantePago e)
            {
                e.Estatus = ComprobantePagoEstatus.ComprobanteEnProcesoCancelacion;
                return e;
            }).ToArray();
            await data.UpdateAsync(cfdi, (ent.Comprobante e) => e.Estatus);
            await data.UpdateManyAsync(cfdi_pagos, (ent.ComprobantePago e) => e.Estatus);
            await CrearCancelacion(model, token, comprobante, fechaInfo, fecha, auth);
            return comprobante.Cancelacion.Mensaje;
        }

        public async Task<string> MarcarPagoComoRechazadaPorReceptor(CancelarComprobanteModel model, string token, string tokenAuth, ComprobanteAbstract comprobante, ent.DimensionFecha fechaInfo, DateTime fecha)
        {
            ent.Comprobante cfdi = await (from e in data.Query<ent.Comprobante>()
                                          where e.UUID == comprobante.Cancelacion.UUID
                                          select e).FirstAsync();
            ent.ComprobantePago[] cfdi_pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                      where e.UUID_Pago == comprobante.Cancelacion.UUID
                                                      select e).ToArrayAsync();
            ent.ComprobanteCancelado cfdi_cancel = await (from e in data.Query<ent.ComprobanteCancelado>()
                                                          where e.UUID == cfdi.UUID
                                                          select e).FirstOrDefaultAsync();
            cfdi.Estatus = ComprobanteEstatus.Generada;
            cfdi_pagos = cfdi_pagos.Select(delegate (ent.ComprobantePago e)
            {
                e.Estatus = ComprobantePagoEstatus.Pagado;
                return e;
            }).ToArray();
            await ActualizarCancelacion(cfdi, comprobante, cfdi_cancel);
            await data.UpdateManyAsync(cfdi_pagos, (ent.ComprobantePago e) => e.Estatus);
            return comprobante.Cancelacion.Mensaje;
        }

        public async Task<string> NoProcesar(CancelarComprobanteModel model, string token, string tokenAuth, ComprobanteAbstract comprobante, ent.DimensionFecha fechaInfo, DateTime fecha)
        {
            Func<string> fn = () => comprobante.Cancelacion.Mensaje;
            return await Task.Run(fn);
        }
        #endregion

        #region NC
        public async Task CancelaNC(CancelarComprobanteModel model, ComprobanteAbstract comprobante)
        {
            var contable = await settingLogic.ObtenerContable();
            if (contable.SerieNotaCredito != comprobante.Serie)
                return;
            var uuid = model.Detalle.First().Uuid;
            var cnc = await data.Query<ComprobanteNotaCredito>().Where(e => e.UUID_NotaCredito == uuid).FirstOrDefaultAsync();
            var nc = await data.Query<NotaCredito>().Where(e => e.NotaCreditoId == cnc.NotaCreditoId).FirstOrDefaultAsync();
            cnc.Estatus = Estatus.Inactiva;
            nc.Estatus = Estatus.Inactiva;
            await data.UpdateAsync(cnc, (ent.ComprobanteNotaCredito e) => e.Estatus);
            await data.UpdateAsync(nc, (ent.NotaCredito e) => e.Estatus);
        }
        public async Task DescancelaNC(ent.Comprobante model, ComprobanteAbstract comprobante)
        {
            if (contable.SerieNotaCredito != comprobante.Serie)
                return;
            var uuid = model.UUID;
            var cnc = await data.Query<ComprobanteNotaCredito>().Where(e => e.UUID_NotaCredito == uuid).FirstOrDefaultAsync();
            var nc = await data.Query<NotaCredito>().Where(e => e.NotaCreditoId == cnc.NotaCreditoId).FirstOrDefaultAsync();
            cnc.Estatus = Estatus.Activa;
            nc.Estatus = Estatus.Activa;
            await data.UpdateAsync(cnc, (ent.ComprobanteNotaCredito e) => e.Estatus);
            await data.UpdateAsync(nc, (ent.NotaCredito e) => e.Estatus);
        }
        #endregion

        #region impresiones
        public async Task<byte[]> GenerateCFDIPrintDocument(ent.Comprobante comprobante, string basePath)
        {
            var directoryReports = System.IO.Directory.CreateDirectory(appSettings.ReportsFolder.Base.Replace("~\\", ""));
            var directoryTemp = System.IO.Directory.CreateDirectory($"{appSettings.TempFolder.Replace("~\\", "")}\\comprobantes");

            string filePath = System.IO.Path.Combine(directoryReports.FullName, appSettings.ReportsFolder.Cfdi);
            string tempPath = directoryTemp.FullName;

            using Report report = Report.FromFile(filePath);
            report.Dictionary.Connections[0].ConnectionString = configuration.GetSCTConnectionString();
            using PDFSimpleExport pdf = new PDFSimpleExport();
            pdf.ImageDpi = Constants.Settings.PdfImageDpi;
            report.SetParameterValue("uuid", comprobante.UUID.ToString());
            report.Prepare();
            report.Export(pdf, $"{tempPath}\\cfdi_{comprobante.UUID.ToString().Replace("-", "_")}.pdf");
            var pdfFilePath = pdf.GeneratedFiles.First();
            var cfdi = await File.ReadAllBytesAsync(pdfFilePath);
            File.Delete(pdfFilePath);
            return cfdi;
        }

        public async Task<byte[]> GenerateCFDIPagoPrintDocument(ent.Comprobante comprobante, string basePath)
        {
            var directoryReports = System.IO.Directory.CreateDirectory(appSettings.ReportsFolder.Base.Replace("~\\", ""));
            var directoryTemp = System.IO.Directory.CreateDirectory($"{appSettings.TempFolder.Replace("~\\", "")}\\comprobantes");

            string filePath = System.IO.Path.Combine(directoryReports.FullName, appSettings.ReportsFolder.Pago);
            string tempPath = directoryTemp.FullName;

            using Report report = Report.FromFile(filePath);
            report.Dictionary.Connections[0].ConnectionString = configuration.GetSCTConnectionString();
            using PDFSimpleExport pdf = new PDFSimpleExport();
            pdf.ImageDpi = Constants.Settings.PdfImageDpi;
            report.SetParameterValue("uuid", comprobante.UUID.ToString());
            report.Prepare();
            report.Export(pdf, $"{tempPath}\\pago_{comprobante.UUID.ToString().Replace("-", "_")}.pdf");
            var pdfFilePath = pdf.GeneratedFiles.First();
            var cfdi = await File.ReadAllBytesAsync(pdfFilePath);
            File.Delete(pdfFilePath);
            return cfdi;
        }
        #endregion

        #region utilerias
        public async Task<bool> EnviarComprobantes(Guid[] uuids, string token, string basePath)
        {
            try
            {
                EnvioComprobantesEmail enviarComprobantes = new EnvioComprobantesEmail(token, basePath, appSettings, secure, data, this);
                await enviarComprobantes.EnviarComprobantes(uuids);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al enviar comprobantes");
                throw;
            }
        }

        public async Task<BuscarComprobanteResponse[]> BuscarAsync(BuscarComprobanteRequest request, string token)
        {
            try
            {
                ent.Setting settingContable = await data.ObtenerConfiguracionAsync("contable");
                if (settingContable == null)
                {
                    throw new Exception("No existe la configuración de contabilidad");
                }
                ContableModel contable = JsonSerializer.Deserialize<ContableModel>(settingContable.Data.RootElement.GetRawText(), new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                var query = request.ComprobantesSinViaje
                    ? data.BuscarComprobantesSinViaje() 
                    : data.BuscarComprobantes();

                if (request.TipoBusqueda == BuscarComprobanteTipoBusqueda.Folio && request.Folio.HasValue)
                {
                    string folio = request.Folio.Value.ToString();
                    query = query.Where(e => e.Folio == folio);
                }

                switch (request.TipoComprobante)
                {
                    case BuscarComprobanteTipo.Viajes:
                        query = query.Where(e => e.Serie == contable.serieViaje || e.Serie == contable.serieViajeMigracion);
                        break;
                    case BuscarComprobanteTipo.Cuotas:
                        query = query.Where(e => e.Serie == contable.serieCuota);
                        break;
                    case BuscarComprobanteTipo.Normales:
                        query = query.Where(e => e.Serie == contable.serieNormal);
                        break;
                }

                if (request.FechaDesde.HasValue)
                {
                    query = query.Where(e => e.Fecha >= request.FechaDesde.Value);
                }
                if (request.FechaHasta.HasValue)
                {
                    query = query.Where(e => e.Fecha <= request.FechaHasta.Value);
                }

                List<ComprobanteEstatus> estatus = new List<ComprobanteEstatus>();
                estatus.AddRange(new[] { ComprobanteEstatus.Generada, ComprobanteEstatus.Sustituida });
                switch (request.Estatus)
                {
                    case BuscarComprobanteEstatus.Generada:
                        query = query.Where(e => estatus.Contains(e.Estatus));
                        break;
                    case BuscarComprobanteEstatus.Pagada:
                        query = query.Where(e => estatus.Contains(e.Estatus) && e.PorPagar == 0);
                        break;
                    case BuscarComprobanteEstatus.Cancelada:
                        estatus.Clear();
                        estatus.AddRange(new[] { ComprobanteEstatus.EnProcesoCancelacion, ComprobanteEstatus.Cancelada });
                        query = query.Where(e => estatus.Contains(e.Estatus));
                        break;
                }

                if (request.PorPagar.HasValue && request.PorPagar.Value)
                {
                    query = query.Where(e => e.PorPagar > 0);
                }

                if (request.ClienteId.HasValue)
                {
                    query = query.Where(e => e.Id == request.ClienteId.Value && (e.Serie == contable.serieViaje || e.Serie == contable.serieViajeMigracion));
                }
                else if (request.SocioId.HasValue)
                {
                    query = query.Where(e => e.Id == request.SocioId.Value && e.Serie == contable.serieCuota);
                }

                var result = query.Select(c => new BuscarComprobanteResponse
                {
                    Id = c.Id,
                    Fecha = c.Fecha,
                    Folio = c.Folio + "-" + c.Serie,
                    RazonSocial = c.RazonSocial,
                    Tipo = (c.Serie == contable.serieViaje || c.Serie == contable.serieViajeMigracion) ? BuscarComprobanteTipo.Viajes : c.Serie == contable.serieCuota ? BuscarComprobanteTipo.Cuotas : BuscarComprobanteTipo.Normales,
                    SubTotal = c.SubTotal,
                    Notas = c.Notas,
                    ImpuestosTrasladados = c.ImpuestosTrasladados,
                    ImpuestosRetenidos = c.ImpuestosRetenidos,
                    Total = c.Total,
                    Pagado = c.Pagado,
                    PorPagar = c.PorPagar,
                    Uuid = c.Uuid
                });

                return await result.OrderBy(e => e.Fecha).ToArrayAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<BuscarNCResponse[]> BuscarNCAsync(BuscarNCRequest request, string token)
        {
            try
            {
                var query = from nc in data.Query<NotaCredito>()
                            join cnc in data.Query<ComprobanteNotaCredito>() on nc.NotaCreditoId equals cnc.NotaCreditoId
                            select new BuscarNCResponse
                            {
                                notaCreditoId = nc.NotaCreditoId,
                                uuid = cnc.Comprobante.UUID,
                                folio = nc.Folio + "-" + nc.Serie,
                                folioComprobante = cnc.Comprobante.Folio + "-" + cnc.Comprobante.Serie,
                                fecha = nc.FechaGeneracion.Fecha,
                                razonSocial = nc.Cliente.RazonSocial,
                                total = nc.Total,
                                pendiente = nc.Total - data.Query<RelacionViajesNotasCredito>().Where(e => e.NotaCreditoId == nc.NotaCreditoId).Sum(e => e.Importe),
                                estatus = nc.Estatus
                            };

                if (!string.IsNullOrWhiteSpace(request.FolioNotaCredito))
                {
                    query = query.Where(e => e.folio.ToLower().Contains(request.FolioNotaCredito.ToLower()));
                }

                if (!string.IsNullOrWhiteSpace(request.FolioFactura))
                {
                    query = query.Where(e => e.folioComprobante.ToLower().Contains(request.FolioFactura.ToLower()));
                }

                if (!string.IsNullOrWhiteSpace(request.RazonSocial))
                {
                    query = query.Where(e => e.razonSocial.ToLower().Contains(request.RazonSocial.ToLower()));
                }

                return await query.ToArrayAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<PaginatedResponse<ComprobanteModel>> ExportAsync(PaginatedRequest request)
        {
            request.Length = $"{int.MaxValue}";
            var result = await data.ExportarComprobantesAsync(request);
            return null;
        }

        public async IAsyncEnumerable<(string, ent.Comprobante)> ObtenerCFDIs(string[] ids)
        {
            var uuids = ids.Select((string e) => new Guid(e)).ToList();
            foreach (ent.Comprobante comprobante in await (from e in data.Query<ent.Comprobante>()
                                                           where uuids.Contains(e.UUID)
                                                           select e).ToListAsync())
            {
                yield return (comprobante.UUID.ToString(), comprobante);
            }
        }

        public async Task<GenericResponse> GetDetailAsync(Guid uuid)
        {
            ent.Comprobante comprobante = await (from e in data.Query<ent.Comprobante>()
                                                 where e.UUID == uuid
                                                 select e).FirstOrDefaultAsync();
            List<ent.ComprobantePago> pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                     where e.UUID_Comprobante == uuid && (int)e.Estatus == 1
                                                     select e into p
                                                     select new ent.ComprobantePago
                                                     {
                                                         Descuento = p.Descuento,
                                                         Estatus = p.Estatus,
                                                         FechaRegistro = p.FechaRegistro,
                                                         HoraRegistro = p.HoraRegistro,
                                                         Importe = p.Importe,
                                                         UUID_Pago = p.UUID_Pago,
                                                         Retenciones = p.Retenciones,
                                                         Total = p.Total,
                                                         Traslados = p.Traslados
                                                     }).ToListAsync();
            List<ent.ComprobanteCuota> cuotas = await (from e in data.Query<ent.ComprobanteCuota>()
                                                       where e.UUID == uuid
                                                       select e into c
                                                       select new ent.ComprobanteCuota
                                                       {
                                                           ComprobanteCuotaId = c.ComprobanteCuotaId,
                                                           Cuota = c.Cuota,
                                                           FechaRegistro = c.FechaRegistro,
                                                           HoraRegistro = c.HoraRegistro,
                                                           Permiso = c.Permiso,
                                                           Socio = c.Socio,
                                                           UUID = uuid
                                                       }).ToListAsync();
            List<ent.ComprobanteViaje> viajes = await (from e in data.Query<ent.ComprobanteViaje>()
                                                       where e.UUID == uuid
                                                       select e into v
                                                       select new ent.ComprobanteViaje
                                                       {
                                                           Camion = v.Camion,
                                                           ContrareciboViaje = v.ContrareciboViaje,
                                                           ContrareciboViajeDetalle = v.ContrareciboViajeDetalle,
                                                           FechaRegistro = v.FechaRegistro,
                                                           HoraRegistro = v.HoraRegistro,
                                                           Permiso = v.Permiso,
                                                           Socio = v.Socio,
                                                           UUID = v.UUID,
                                                           ComprobanteViajeId = v.ComprobanteViajeId
                                                       }).ToListAsync();
            List<ent.ComprobanteNotaCredito> notasCredito = await (from e in data.Query<ent.ComprobanteNotaCredito>()
                                                                   where e.UUID_Comprobante == uuid && e.Estatus == Estatus.Activa
                                                                   select e into v
                                                                   select new ent.ComprobanteNotaCredito
                                                                   {
                                                                       FechaPago = v.FechaPago,
                                                                       FechaRegistro = v.FechaRegistro,
                                                                       HoraRegistro = v.HoraRegistro,
                                                                       Importe = v.Importe,
                                                                   }).ToListAsync();

            foreach (ent.ComprobanteCuota cuota in cuotas)
            {
                cuota.Comprobante = null;
            }
            foreach (ent.ComprobanteViaje viaje in viajes)
            {
                viaje.Comprobante = null;
                viaje.ContrareciboViaje.Detalle = null;
                viaje.ContrareciboViajeDetalle.ContrareciboViaje = null;
            }
            comprobante.Descuento = notasCredito.Sum(e => e.Importe);
            comprobante.Total -= comprobante.Descuento;
            procesador.RecoverCFDI(comprobante);
            var cfdi = comprobante.ComprobanteCfdi;
            comprobante.ComprobanteCfdi = null;
            ent.ComprobantePago ultimoPago = pagos.LastOrDefault();
            ComprobanteDetalleModel res = new ComprobanteDetalleModel
            {
                Comprobante = comprobante,
                CFDI = cfdi,
                TipoDocumento = (cuotas.Any() ? TipoDocumento.Cuotas : TipoDocumento.Viajes),
                Cuotas = cuotas,
                Viajes = viajes,
                Pago = new ent.ComprobantePago
                {
                    Descuento = pagos.Sum((ent.ComprobantePago e) => e.Descuento),
                    Estatus = (pagos.Any() ? ComprobantePagoEstatus.Pagado : ComprobantePagoEstatus.SinPago),
                    FechaRegistro = ultimoPago?.FechaRegistro,
                    HoraRegistro = (ultimoPago?.HoraRegistro ?? TimeSpan.Zero),
                    Importe = pagos.Sum((ent.ComprobantePago e) => e.Importe),
                    Retenciones = pagos.Sum((ent.ComprobantePago e) => e.Retenciones),
                    Total = pagos.Sum((ent.ComprobantePago e) => e.Total),
                    Traslados = pagos.Sum((ent.ComprobantePago e) => e.Traslados),
                    UUID_Pago = (ultimoPago?.UUID_Pago ?? Guid.Empty)
                }
            };
            return new GenericResponse<ComprobanteDetalleModel>
            {
                Data = res,
                Status = true,
                Message = "Detalle de comprobate recuperado"
            };
        }

        public static CancelarComprobanteDetalleModel CrearCancelarComprobanteDetalleModel(ComprobanteAbstract cfdi)
        {
            return creadoresCancelarComprobanteDetalleModel[cfdi.Version](cfdi);
        }

        static Dictionary<string, Func<ComprobanteAbstract, CancelarComprobanteDetalleModel>> creadoresCancelarComprobanteDetalleModel = new Dictionary<string, Func<ComprobanteAbstract, CancelarComprobanteDetalleModel>>
        {
            { "3.3", (cfdi) => {
                    v33.Comprobante comp = (v33.Comprobante )cfdi;
                    return new CancelarComprobanteDetalleModel
                    {
                        Folio = $"{comp.Folio}-{comp.Serie}",
                        RazonSocial = comp.Receptor.Nombre,
                        Rfc = comp.Receptor.Rfc,
                        Uuid = cfdi.Timbrado.UUID
                    };
                }
            },
            { "4.0", (cfdi) => {
                    v40.Comprobante comp = (v40.Comprobante )cfdi;
                    return new CancelarComprobanteDetalleModel
                    {
                        Folio = $"{comp.Folio}-{comp.Serie}",
                        RazonSocial = comp.Receptor.Nombre,
                        Rfc = comp.Receptor.Rfc,
                        Uuid = cfdi.Timbrado.UUID
                    };
                }
            }
        };

        public async Task<RelacionarViajeResponse> RelacionarViaje(RelacionarViajeRequest model, string token)
        {
            //Validaciones de viajes

            var qViaje = from cv in data.Query<ContrareciboViaje>()
                        join cvd in data.Query<ContrareciboViajeDetalle>() on cv.ContrareciboViajeId equals cvd.ContrareciboViajeId
                        where cvd.ContrareciboViajeDetalleId == model.ViajeId
                        select cvd;

            if (!await qViaje.AnyAsync())
            {
                throw new InvalidOperationException("No existe el viaje especificado.");
            }

            var qVal1 = from v in qViaje
                        where v.Estatus == Estatus.Activa && v.ContrareciboViaje.Estatus == Estatus.Activa
                        select v;

            if (!await qVal1.AnyAsync())
            {
                throw new InvalidOperationException("El viaje no se encuentra activo");
            }

            var qVal2 = from v in qViaje
                        join cv in data.Query<ComprobanteViaje>() on v.ContrareciboViajeDetalleId equals cv.ContrareciboViajeDetalleId
                        where cv.Comprobante.Estatus == ComprobanteEstatus.Generada && cv.UUID != model.Uuid
                        select cv;

            if (await qVal2.AnyAsync())
            {
                throw new InvalidOperationException("El viaje ya se encuentra asignado a otro comprobante.");
            }

            var qVal3 = from v in qViaje
                        join cv in data.Query<ComprobanteViaje>() on v.ContrareciboViajeDetalleId equals cv.ContrareciboViajeDetalleId
                        where cv.Comprobante.Estatus == ComprobanteEstatus.Generada && cv.UUID == model.Uuid
                        select cv;

            if (await qVal3.AnyAsync())
            {
                throw new InvalidOperationException("El viaje y el comprobante ya están relacionados.");
            }

            //Validaciones de comprobantes

            var qCompr = from c in data.Query<ent.Comprobante>()
                         where c.UUID == model.Uuid
                         select c;

            if (!await qCompr.AnyAsync())
            {
                throw new InvalidOperationException("No existe el comprobante especificado.");
            }

            if (!await qCompr.Where(e => e.Estatus == ComprobanteEstatus.Generada).AnyAsync())
            {
                throw new InvalidOperationException("El comprobante seleccionado no está activo.");
            }

            if (!await qCompr.Where(e => e.CartaPorte.RootElement.ValueKind != JsonValueKind.Null).AnyAsync())
            {
                throw new InvalidOperationException("El comprobante no tiene carta porte.");
            }

            var compr = await qCompr.FirstAsync();
            var viaje = await qViaje.FirstAsync();

            compr.RecoverCFDI();

            var cfdi = compr.ComprobanteCfdi as v40.Comprobante;

            if (!cfdi.Complemento.PFIntegranteCoordinado.Any())
            {
                throw new InvalidOperationException("El comprobante no tiene relación de viajes de coordinado.");
            }

            var pfic = cfdi.Complemento.PFIntegranteCoordinado.First();

            if (string.Compare(pfic.RFCPF, viaje.Rfc, true) != 0)
            {
                throw new InvalidOperationException("El socio del comprobante no corresponde al socio del viaje.");
            }

            var placas = await qViaje.Select(e => e.Camion.Placas).FirstAsync();

            if (string.Compare(pfic.Placa, placas, true) != 0)
            {
                throw new InvalidOperationException("El camión del comprobante no corresponde al camión del viaje.");
            }

            if(viaje.Total.ToImporteMXN() != cfdi.Total)
            {
                throw new InvalidOperationException("Los importes del viaje y del comprobante no coinciden.");
            }

            try
            {
                var fechaInfo = await data.ObtenerFechaAsync(DateTime.Today);

                var cv = new ComprobanteViaje
                {
                    CamionId = viaje.CamionId,
                    ClienteId = viaje.ClienteId,
                    ContrareciboViajeDetalleId = viaje.ContrareciboViajeDetalleId,
                    ContrareciboViajeId = viaje.ContrareciboViajeId,
                    FechaRegistroId = fechaInfo.DimensionFechaId,
                    HoraRegistro = DateTime.Now.TimeOfDay,
                    PermisoId = viaje.PermisoId,
                    Placas = placas,
                    Rfc = viaje.Rfc,
                    SocioId = viaje.SocioId,
                    UUID = compr.UUID,
                    Token = token
                };

                await data.RegisterAsync(cv);
            }
            catch 
            {
                throw;
            }


            return new RelacionarViajeResponse();
        }
        #endregion

        #region Pagos
        public async Task<PagarComprobanteResponse> PagarAsync(PagarComprobanteModel model, string token, string basePath)
        {
            try
            {
                logger.LogInformation("Pago de comprobantes iniciado");
                await procesador.Init();
                data.Begin();
                await foreach ((ComprobanteAbstract comprobante, DateTime fecha, ent.DimensionFecha fechaInfo, ent.FolioDetalle folio) in procesador.Pagar(model, token, basePath))
                {
                    if (!comprobante.Timbrado.SeTimbro)
                    {
                        throw new Exception($"{comprobante.Timbrado.Status} - {comprobante.Timbrado.Mensaje}");
                    }

                    ent.Comprobante cfdi = new ent.Comprobante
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
                        HoraRegistro = fecha.TimeOfDay,
                        Token = token,
                        FormaPago = comprobante.FormaPago,
                        SubTotal = comprobante.Saldo.SubTotal,
                        Total = comprobante.Saldo.Total,
                        ImpuestosRetenidos = comprobante.Saldo.ImpuestosRetenidos,
                        ImpuestosTrasladados = comprobante.Saldo.ImpuestosTrasladados,
                        Descuento = comprobante.Saldo.Descuento,
                        Notas = model.Notas ?? String.Empty
                    };
                    ent.ComprobanteCuota[] cuotas = comprobante.Cuotas.Select(delegate (ent.ComprobanteCuota e)
                    {
                        e.UUID = comprobante.Timbrado.UUID;
                        return e;
                    }).ToArray();
                    ent.ComprobanteViaje[] viajes = comprobante.Viajes.Select(delegate (ent.ComprobanteViaje e)
                    {
                        e.UUID = comprobante.Timbrado.UUID;
                        return e;
                    }).ToArray();
                    ent.ComprobantePago[] pagos = comprobante.Pagos.ToArray();

                    await data.RegisterAsync(cfdi);
                    await data.RegisterAllAsync(cuotas);
                    await data.RegisterAllAsync(viajes);
                    await data.RegisterAllAsync(pagos);
                }
                data.Commit();
                logger.LogInformation("Pago de comprobantes completado");
                return new PagarComprobanteResponse();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al pagar comprobantes");
                data.Rollback();
                throw ex;
            }
        }

        public async Task<ObtenerPagosComprobanteResponse> ObtenerPagosComprobanteAsync(Guid uuid, string token)
        {
            var qc = from e in data.ObtenerComprobantesPagosDetalle()
                     group e by new { e.UUID, e.Folio, e.Fecha, e.Receptor } into g
                     select new ObtenerPagosComprobanteResponse
                     {
                         UUID = g.Key.UUID,
                         Receptor = g.Key.Receptor,
                         Fecha = g.Key.Fecha,
                         Folio = g.Key.Folio,
                         ImpuestosRetenidos = g.Sum(f => f.ImpuestosRetenidos),
                         ImpuestosTrasladados = g.Sum(f => f.ImpuestosTrasladados),
                         SubTotal = g.Sum(f => f.SubTotal),
                         Total = g.Sum(f => f.Total)
                     };

            var qd = from e in data.ObtenerComprobantesPagosDetalle()
                     select new ObtenerPagosComprobanteDetalleResponse
                     {
                         UUID = e.UUIDPago,
                         UUIDComprobante = e.UUID,
                         FolioPago = e.FolioPago,
                         SeriePago = e.SeriePago,
                         Fecha = e.FechaPago,
                         Parcialidad = e.Parcialidad,
                         SubTotal = e.SubTotal,
                         Referencia = e.Referencia,
                         Retenciones = e.ImpuestosRetenidos,
                         Traslados = e.ImpuestosTrasladados,
                         Total = e.Total
                     };

            var comprobante = await qc.Where(e => e.UUID == uuid).FirstOrDefaultAsync();

            if (comprobante != null)
            {
                comprobante.Pagos = await qd.Where(e => e.UUIDComprobante == uuid).ToArrayAsync();

                foreach (var pago in comprobante.Pagos)
                {
                    var cfdi = await data.Query<ent.Comprobante>().Where(e => e.UUID == pago.UUID).Select(e => new ent.Comprobante
                    {
                        Version = e.Version,
                        UUID = e.UUID,
                        Folio = e.Folio,
                        Serie = e.Serie,
                        Cfdi = e.Cfdi
                    }).FirstAsync();
                    cfdi.RecoverCFDI();
                    pago.Comprobante = new CancelarComprobanteDetalleModel
                    {
                        Uuid = cfdi.UUID,
                        Folio = $"{cfdi.Folio}-{cfdi.Serie}",
                        Rfc = cfdi.ComprobanteCfdi.Receptor.Rfc,
                        RazonSocial = cfdi.ComprobanteCfdi.Receptor.Nombre
                    };
                }
            }

            return comprobante;
        }
        #endregion

        #region Creadores de Comprobantes
        private (ent.Comprobante, ent.ComprobanteCuota[], ent.ComprobanteViaje[]) CrearComprobante3_3((ComprobanteAbstract, DateTime, ent.DimensionFecha, ent.FolioDetalle) res, string token, GenerarComprobanteModel model)
        {
            (ComprobanteAbstract comprobante, DateTime fecha, ent.DimensionFecha fechaInfo, ent.FolioDetalle folio) = res;
            var cfdi = new Common.Entities.Comprobante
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
                HoraRegistro = fecha.TimeOfDay,
                Token = token,
                FormaPago = comprobante.FormaPago,
                SubTotal = comprobante.Saldo.SubTotal,
                Total = comprobante.Saldo.Total,
                ImpuestosRetenidos = comprobante.Saldo.ImpuestosRetenidos,
                ImpuestosTrasladados = comprobante.Saldo.ImpuestosTrasladados,
                Descuento = comprobante.Saldo.Descuento,
                Notas = model.DatosComprobante.Notas
            };
            ent.ComprobanteCuota[] cuotas = comprobante.Cuotas.Select(delegate (ent.ComprobanteCuota e)
            {
                e.UUID = cfdi.UUID;
                return e;
            }).ToArray();
            ent.ComprobanteViaje[] viajes = comprobante.Viajes.Select(delegate (ent.ComprobanteViaje e)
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

            return (cfdi, cuotas, viajes);
        }

        private (ent.Comprobante, ent.ComprobanteCuota[], ent.ComprobanteViaje[]) CrearComprobante4_0((ComprobanteAbstract, DateTime, ent.DimensionFecha, ent.FolioDetalle) res, string token, GenerarComprobanteModel model)
        {
            (ComprobanteAbstract comprobante, DateTime fecha, ent.DimensionFecha fechaInfo, ent.FolioDetalle folio) = res;
            var cfdi = new Common.Entities.Comprobante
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
                HoraRegistro = fecha.TimeOfDay,
                Token = token,
                FormaPago = comprobante.FormaPago,
                SubTotal = comprobante.Saldo.SubTotal,
                Total = comprobante.Saldo.Total,
                ImpuestosRetenidos = comprobante.Saldo.ImpuestosRetenidos,
                ImpuestosTrasladados = comprobante.Saldo.ImpuestosTrasladados,
                Descuento = comprobante.Saldo.Descuento,
                Notas = model.DatosComprobante.Notas
            };
            ent.ComprobanteCuota[] cuotas = comprobante.Cuotas.Select(delegate (ent.ComprobanteCuota e)
            {
                e.UUID = cfdi.UUID;
                return e;
            }).ToArray();
            ent.ComprobanteViaje[] viajes = comprobante.Viajes.Select(delegate (ent.ComprobanteViaje e)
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

            return (cfdi, cuotas, viajes);
        }

        private (ent.Comprobante, ent.ComprobanteCuota[], ent.ComprobanteViaje[]) CrearComprobante4_0((ComprobanteAbstract, DateTime, ent.DimensionFecha, ent.FolioDetalle) res, string token, GenerarCartaPorteModel model, string cartaPorteJson)
        {
            (ComprobanteAbstract comprobante, DateTime fecha, ent.DimensionFecha fechaInfo, ent.FolioDetalle folio) = res;
            var cfdi = new Common.Entities.Comprobante
            {
                CadenaOriginal = comprobante.Timbrado.CadenaOriginal,
                CertificadoSAT = comprobante.Timbrado.CertificadoSAT,
                Cfdi = comprobante.Timbrado.Cfdi,
                CartaPorte = JsonDocument.Parse(cartaPorteJson),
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
                HoraRegistro = fecha.TimeOfDay,
                Token = token,
                FormaPago = comprobante.FormaPago,
                SubTotal = comprobante.Saldo.SubTotal,
                Total = comprobante.Saldo.Total,
                ImpuestosRetenidos = comprobante.Saldo.ImpuestosRetenidos,
                ImpuestosTrasladados = comprobante.Saldo.ImpuestosTrasladados,
                Descuento = comprobante.Saldo.Descuento,
                Notas = model.DatosComprobante.Notas
            };
            ent.ComprobanteCuota[] cuotas = comprobante.Cuotas.Select(delegate (ent.ComprobanteCuota e)
            {
                e.UUID = cfdi.UUID;
                return e;
            }).ToArray();
            ent.ComprobanteViaje[] viajes = comprobante.Viajes.Select(delegate (ent.ComprobanteViaje e)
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

            return (cfdi, cuotas, viajes);
        }

        private (ent.Comprobante, ent.ComprobanteNotaCredito[]) CrearComprobante4_0((ComprobanteAbstract, DateTime, ent.DimensionFecha, ent.FolioDetalle) res, string token, GenerarNotaCreditoModel model, NotaCredito nc)
        {
            (ComprobanteAbstract comprobante, DateTime fecha, ent.DimensionFecha fechaInfo, ent.FolioDetalle folio) = res;
            var cfdi = new Common.Entities.Comprobante
            {
                CadenaOriginal = comprobante.Timbrado.CadenaOriginal,
                CertificadoSAT = comprobante.Timbrado.CertificadoSAT,
                Cfdi = comprobante.Timbrado.Cfdi,
                CartaPorte = JsonDocument.Parse("null"),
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
                HoraRegistro = fecha.TimeOfDay,
                Token = token,
                FormaPago = comprobante.FormaPago,
                SubTotal = model.Informacion.SubTotal,
                Total = model.Informacion.Total,
                ImpuestosRetenidos = model.Informacion.Retenciones,
                ImpuestosTrasladados = model.Informacion.Traslados,
                Descuento = 0M,
                Notas = model.DatosComprobante.Notas ?? string.Empty
            };
            ent.ComprobanteNotaCredito[] ncs = comprobante.NotasCredito.Select(e =>
            {
                e.UUID_NotaCredito = cfdi.UUID;
                e.NotaCredito = nc;
                return e;
            }).ToArray();
            if (comprobante.ComprobanteImpuestos != null && comprobante.ComprobanteImpuestos.Any())
            {
                cfdi.Impuestos = comprobante.ComprobanteImpuestos.Select(e =>
                {
                    e.UUID = cfdi.UUID;
                    e.Comprobante = cfdi;
                    return e;
                }).ToList();
            }

            return (cfdi, ncs);
        }

        #endregion

        #region Monitor de Cancelacion
        public async Task<PaginatedResponse<ObtenerMonitorCancelacion>> ObtenerMonitorCancelacion(PaginatedRequest request) 
        {
            return await data.FnObtenerMonitorCancelacion(request);
        }
        public async Task<IList<ObtenerMonitorCancelacionDetalle>> ObtenerMonitorCancelacionDetalle(Guid uuid)
        {
            return await data.FnObtenerMonitorCancelacionDetalle(uuid).ToListAsync();
        }
        public async Task<GenericResponse> RetryCancel(Guid uuid)
        {
            var qCancelacion_previa = data.Query<ComprobanteCancelado>()
                .Where(e => e.UUID == uuid && e.Comprobante.Estatus == ComprobanteEstatus.EnProcesoCancelacion)
                .Select(e => new ComprobanteCancelado
                {
                    Autorizacion = e.Autorizacion,
                    Motivo = e.Motivo,
                    MotivoCancelacion = e.MotivoCancelacion,
                    Token = e.Token,
                    AuthorizationId = e.AuthorizationId,
                    Comprobante = e.Comprobante
                });

            if (!qCancelacion_previa.Any())
            {
                throw new InvalidProgramException($"El comprobante con UUID {uuid} no se encuentra en proceso de cancelacion.");
            }

            var cancelado = await qCancelacion_previa.FirstAsync();

            var monitor = await data.Query<MonitorCancelacion>().Where(e => e.Uuid == uuid).FirstAsync();

            var model = new CancelarComprobanteModel
            {
                Motivo = cancelado.Motivo,
                MotivoCancelacion = cancelado.MotivoCancelacion,
                Detalle = new[] {
                    new CancelarComprobanteDetalleModel
                    {
                        Uuid = uuid,
                        Folio = monitor.Folio,
                        Rfc = monitor.Rfc,
                        RazonSocial = monitor.RazonSocial
                    }
                }
            };

            GenericResponse response = new GenericResponse();
            try
            {
                this.contable = await settingLogic.ObtenerContable();
                var generales = await settingLogic.ObtenerGenerales();
                model.RfcEmisor = generales.Rfc;
                await procesador.Init();
                data.Begin();

                await foreach (var (result, comprobante, fecha, fechaInfo) in procesador.ReintentarCancelacion(model, cancelado.Token))
                {
                    comprobante.Cancelacion = new ResultadoCancelacion
                    {
                        AcuseSAT = result.AcuseSAT,
                        Mensaje = result.Mensaje,
                        UUID = result.UUID,
                        Status = result.Status
                    };
                    if (comprobante.TipoDeComprobante == "P")
                    {
                        var accion = await AccionSegunEstatusPago(comprobante.Version, $"{result.Status}");
                        response.Message = await accion(model, cancelado.Token, cancelado.Autorizacion.Token, comprobante, fechaInfo, fecha);
                    }
                    else
                    {
                        var accion = await AccionSegunEstatus1vez(comprobante.Version, $"{result.Status}");
                        response.Message = await accion(model, cancelado.Token, cancelado.Autorizacion.Token, comprobante, fechaInfo, fecha);
                    }
                }

                data.Commit();
                response.Status = true;
                logger.LogInformation("Cancelación de comprobantes terminada");
                return response;
            }
            catch (Exception ex)
            {
                data.Rollback();
                response.Message = ex.Message;
                logger.LogError(ex, "Error en la generación de comprobantes");
                return response;
            }
        }
        #endregion
    }
}
