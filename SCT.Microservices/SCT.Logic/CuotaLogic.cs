using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FastReport;
using FastReport.Export.PdfSimple;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SCT.CFDI;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Data;
using SCT.Common.Models.Pagination;
using SCT.Common.Models.Settings;
using SCT.Data;
using SCT.Logic.Utils.Generadores;

namespace SCT.Logic;

public class CuotaLogic : ICuotaLogic
{
    private readonly ILogger<CuotaLogic> logger;
    private readonly ISettingLogic settingLogic;

    private readonly ISCTData data;

    private readonly IConfiguration configuration;
    private readonly AppSettings appSettings;
    private readonly ProcesadorComprobantes procesador;

    public CuotaLogic(ILogger<CuotaLogic> logger, IConfiguration configuration, ISCTData data, ISettingLogic settingLogic, AppSettings appSettings, ProcesadorComprobantes procesador)
    {
        procesador.Init(data);

        this.logger = logger;
        this.settingLogic = settingLogic;

        this.data = data;
        this.appSettings = appSettings;
        this.configuration = configuration;
        this.procesador = procesador;
    }

    public async Task<PaginatedResponse<CuotaNoPagadaModel>> GetPaginatedAsync(PaginatedRequest request)
    {
        return await data.ObtenerCuotasNoPagadasPaginadasAsync(request);
    }
    public async Task<PaginatedResponse<CuotaPagadaModel>> GetPaginatedPagadasAsync(PaginatedRequest request)
    {
        return await data.ObtenerCuotasPagadasPaginadasAsync(request);
    }
    public async Task<PaginatedResponse<CuotaCanceladaModel>> GetPaginatedCanceladasAsync(PaginatedRequest request)
    {
        return await data.ObtenerCuotasCanceladasPaginadasAsync(request);
    }

    public async Task<GenericResponse> ObtenerCuotasPorPagarSocio(int socioId)
    {
        CuotaPorPagarModel[] res = await (from e in data.ObtenerCuotasPorPagar()
                                          where e.SocioId == socioId
                                          select e).ToArrayAsync();
        return new GenericResponse<CuotaPorPagarModel[]>
        {
            Data = res,
            Message = "Cuotas del socio obtenidas",
            Status = true
        };
    }
    public async Task<GenericResponse> ObtenerCuotasPagadasSocio(Guid idPago)
    {
        Common.Models.CuotaPagadaDetalleModel[] res = await (from e in data.ObtenerCuotasPagadasDetalle()
                                                             where e.IdPago == idPago
                                                             select e).ToArrayAsync();
        return new GenericResponse<Common.Models.CuotaPagadaDetalleModel[]>
        {
            Data = res,
            Message = "Cuotas del socio obtenidas",
            Status = true
        };
    }
    public async Task<GenericResponse> ObtenerCuotasPagadasSinComprobanteSocio(int socioId)
    {
        var res = await (from e in data.ObtenerCuotasPagadasDetalleSinComprobante()
                         where e.SocioId == socioId
                         select e).ToArrayAsync();
        return new GenericResponse<CuotaPagadaDetalleSinComprobanteModel[]>
        {
            Data = res,
            Message = "Cuotas del socio obtenidas",
            Status = true
        };
    }
    public async Task<GenericResponse> ObtenerCuotasCanceladasSocio(int socioId)
    {
        var res = await (from e in data.ObtenerCuotasCanceladasDetalle()
                         where e.SocioId == socioId
                         select e).ToArrayAsync();
        return new GenericResponse<CuotaCanceladaDetalleModel[]>
        {
            Data = res,
            Message = "Cuotas del socio obtenidas",
            Status = true
        };
    }

    public async Task<GenericResponse> PagarCuotasAsync(PagarCuotaRequest request, string token, (int, string) auth, string basePath)
    {
        try
        {
            (int authId, string authToken) = auth;

            if (request.Facturable)
            {
                await procesador.Init();
            }
            data.Begin();

            DateTime fechaHoy = DateTime.Now;
            DimensionFecha fechaBD = await data.ObtenerFechaAsync(fechaHoy.Date);

            var (recibo, folioRecibo) = await pagarCuotas(request.Cuotas, fechaHoy, fechaBD, token, authId, request.Facturable);

            List<FolioDetalle> folioDetalles = new List<FolioDetalle>();

            if (request.Facturable)
            {
                var model = new GenerarComprobanteModel
                {
                    AgregarInformacionBoleta = false,
                    Cardinalidad = Cardinalidad.Uno,
                    Modo = ModoFacturacion.FacturaCuotas,
                    DatosComprobante = request.DatosComprobante,
                    Tipo = TipoDocumento.Cuotas,
                    IdsParaTimbrar = request.Cuotas.Select(e => e.CuotaId).ToArray(),
                };

                await foreach ((ComprobanteAbstract comprobante, DateTime fecha, DimensionFecha fechaInfo, FolioDetalle folio) in procesador.Procesar(model, token, basePath))
                {
                    await AccionSegunEstatusUUID(comprobante.Timbrado.Status)(comprobante, fecha, fechaInfo, folio, folioDetalles, token, model.DatosComprobante.Notas);
                }
            }

            folioDetalles.Add(folioRecibo);

            await data.ActualizarFoliosAsync(folioDetalles);

            data.Commit();
            return new GenericResponse<string>
            {
                Data = recibo.IdPago.ToString(),
                Status = true,
                Message = $"Se generó el recibo de pago con folio {recibo.Folio}-{recibo.Serie}"
            };
        }
        catch (Exception ex)
        {
            data.Rollback();
            logger.LogError(ex, "Ocurrio un error en el pago de Cuotas");
            return new GenericResponse
            {
                Status = false,
                Message = $"Cuota(s) no pagada(s) - {ex.Message}"
            };
        }
    }

    public async Task GenerarCuotasOrdinaria(string token)
    {
        try
        {
            logger.LogInformation("Inicio - Generación de cuotas ordinarias");
            ContableModel contable = await settingLogic.ObtenerContable();
            if (contable.DiaOrdinaria <= 0)
            {
                logger.LogWarning("No se ha especificado el dÃ­a de ordinaria.");
            }
            bool puedeProcesar = contable.Ordinaria > 0m;
            if (!puedeProcesar)
            {
                logger.LogWarning("No se ha especificado la cantidad de la cuota de ordinaria.");
            }
            if (!puedeProcesar)
            {
                return;
            }

            data.Begin();
            DateTime dFecha = DateTime.Today.Subtract(TimeSpan.FromDays(DateTime.Today.Day - 1));
            DimensionFecha fecha = await data.ObtenerFechaAsync(dFecha);
            List<Cuota> cuotas = new List<Cuota>();
            List<FolioDetalle> folios = new List<FolioDetalle>();
            IQueryable<PermisoSinCuotaOrdinariaModel> q = from sp in data.ObtenerPermisosSinCuotaOrdinaria(fecha)
                                                          select sp;
            foreach (PermisoSinCuotaOrdinariaModel sp2 in await q.ToListAsync())
            {
                var folio = await data.ObtenerSiguienteFolioAsync(contable.SerieOrdinaria, token, Constants.CUOTA.ORDINARIA_FOLIO_DESCRIPCION);
                cuotas.Add(new Cuota
                {
                    PermisoId = sp2.PermisoId,
                    SocioId = sp2.SocioId,
                    FechaRegistroId = fecha.DimensionFechaId,
                    HoraRegistro = DateTime.Now.TimeOfDay,
                    Concepto = $"Cuota ordinaria de la concesión {sp2.Numero} correspondiente al mes de {fecha.MesNombre} del año {fecha.Anio}",
                    TipoCuota = CuotaTipo.Ordinaria,
                    Importe = contable.Ordinaria,
                    Estatus = CuotaEstatus.Generada,
                    Folio = folio.Folio,
                    Serie = folio.Serie,
                    Token = token
                });
                folios.Add(folio);
            }
            if (cuotas.Any())
            {
                await data.GuardarCuotasAsync(cuotas);
                foreach (var folio in folios)
                {
                    folio.Estatus = FolioEstatus.Generado;
                }
                await data.ActualizarFoliosAsync(folios);
            }
            data.Commit();
            logger.LogInformation($"Se generaron {cuotas.Count} cuotas ordinarias.");
            logger.LogInformation("Finalizó con éxito - Generación de cuotas ordinarias");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error en la generación de cuotas ordinarias");
            data.Rollback();
            throw ex;
        }
    }
    public async Task GenerarCuotasCastigo(string token)
    {
        try
        {
            logger.LogInformation("Inicio - Generación de cuotas castigo");
            ContableModel contable = await settingLogic.ObtenerContable();
            if (!contable.AplicarCuotaCastigo)
            {
                logger.LogInformation("La generación de cuota de castigo estÃ¡ desactivada.");
                return;
            }
            if (contable.DiaCastigo <= 0)
            {
                logger.LogWarning("No se ha especificado el dÃ­a de castigo.");
            }
            bool puedeProcesar = contable.Castigo > 0m;
            if (!puedeProcesar)
            {
                logger.LogWarning("No se ha especificado la cantidad de la cuota de castigo.");
            }
            if (!puedeProcesar)
            {
                throw new Exception();
            }
            if (DateTime.Now.Day < contable.DiaCastigo)
            {
                return;
            }

            data.Begin();
            List<Cuota> cuotas = new List<Cuota>();
            List<FolioDetalle> folios = new List<FolioDetalle>();
            DimensionFecha fecha = await data.ObtenerFechaAsync(DateTime.Today);
            var q = from cps in data.ObtenerCuotasVencidas(fecha, contable.DiaCastigo)
                    select new { cps.CuotaId, cps.SocioId, cps.PermisoId, cps.Numero };
            foreach (var sp in await q.ToListAsync())
            {
                var folio = await data.ObtenerSiguienteFolioAsync(contable.SerieCastigo, token, Constants.CUOTA.CASTIGO_FOLIO_DESCRIPCION);
                cuotas.Add(new Cuota
                {
                    PermisoId = sp.PermisoId,
                    SocioId = sp.SocioId,
                    FechaRegistroId = fecha.DimensionFechaId,
                    HoraRegistro = DateTime.Now.TimeOfDay,
                    Concepto = $"Cuota castigo de la concesión {sp.Numero} correspondiente al mes de {fecha.MesNombre} del año {fecha.Anio}",
                    TipoCuota = CuotaTipo.Castigo,
                    Importe = contable.Castigo,
                    Estatus = CuotaEstatus.Generada,
                    Folio = folio.Folio,
                    Serie = folio.Serie,
                    Token = token
                });
                folios.Add(folio);
            }
            if (cuotas.Any())
            {
                await data.GuardarCuotasAsync(cuotas);
                foreach (var folio in folios)
                {
                    folio.Estatus = FolioEstatus.Generado;
                }
                await data.ActualizarFoliosAsync(folios);
            }
            data.Commit();
            logger.LogInformation($"Se generaron {cuotas.Count} cuotas castigo.");
            logger.LogInformation("Finalizó con éxito - Generación de cuotas castigo.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error en la generación de cuotas ordinarias");
            data.Rollback();
            throw ex;
        }
    }
    public async Task<GenericResponse> GenerateAsync(GenerarCuotaModel model, string token)
    {
        try
        {
            logger.LogInformation("Inicia generación de cuota");
            ContableModel contable = await settingLogic.ObtenerContable();
            IGeneradorCuota generador = ObtenerGeneradorCuota(model.Audiencia, model.Cardinalidad, model.Seleccion);
            List<Cuota> cuotas = new List<Cuota>();
            List<FolioDetalle> folios = new List<FolioDetalle>();
            await foreach (Cuota cuota in generador.Generacion(model, data))
            {
                (string serie, string message) = model.Tipo switch
                {
                    CuotaTipo.Ordinaria => (contable.SerieOrdinaria, Constants.CUOTA.ORDINARIA_FOLIO_DESCRIPCION),
                    CuotaTipo.Castigo => (contable.SerieCastigo, Constants.CUOTA.CASTIGO_FOLIO_DESCRIPCION),
                    CuotaTipo.Manejo_Cuenta => (contable.SerieExtraordinaria + "0", Constants.CUOTA.MANEJO_CUENTA_FOLIO_DESCRIPCION),
                    CuotaTipo.Nuevo_Ingreso => (contable.SerieExtraordinaria + "1", Constants.CUOTA.NUEVO_INGRESO_FOLIO_DESCRIPCION),
                    _ => (contable.SerieExtraordinaria, Constants.CUOTA.EXTRAORDINARIA_FOLIO_DESCRIPCION)
                };
                var folio = await data.ObtenerSiguienteFolioAsync(serie, token, message);
                cuota.Token = token;
                cuota.Folio = folio.Folio;
                cuota.Serie = folio.Serie;
                cuotas.Add(cuota);
                folios.Add(folio);
            }
            if (cuotas.Any())
            {
                await data.GuardarCuotasAsync(cuotas);
                foreach (var folio in folios)
                {
                    folio.Estatus = FolioEstatus.Generado;
                }
                await data.ActualizarFoliosAsync(folios);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al generar cuota");
            return ex.ToResponse();
        }
        logger.LogInformation("Termina generación de cuota");
        return new GenericResponse
        {
            Status = true,
            Message = "Cuota(s) generada(s) con éxito"
        };
    }
    public async Task<byte[]> GenerateCuotaPrintDocument(string uuid, string basePath)
    {
        try
        {
            var directoryReports = System.IO.Directory.CreateDirectory(appSettings.ReportsFolder.Base.Replace("~\\", ""));
            var directoryTemp = System.IO.Directory.CreateDirectory($"{appSettings.TempFolder.Replace("~\\", "")}\\cuotas");

            string filePath = System.IO.Path.Combine(directoryReports.FullName, appSettings.ReportsFolder.Cuota);
            string tempPath = directoryTemp.FullName;

            using Report report = Report.FromFile(filePath);
            report.Dictionary.Connections[0].ConnectionString = configuration.GetSCTConnectionString();
            using PDFSimpleExport pdf = new PDFSimpleExport();
            pdf.ImageDpi = Constants.Settings.PdfImageDpi;
            report.SetParameterValue("id", uuid);
            report.Prepare();
            report.Export(pdf, $"{tempPath}\\cuota_{uuid.ToString().Replace("-", "_")}.pdf");
            return await File.ReadAllBytesAsync(pdf.GeneratedFiles.First());
        }
        catch (Exception ex)
        {
            logger.LogError("Error al generar recibo de cuotas", ex);
            return new byte[] { };
        }
    }

    public async Task<GenericResponse> CancelarCuotasAsync(CuotaPorCancelarModel[] cuotasPorCancelar, string token, (int, string) auth)
    {
        try
        {
            //Redefinir para cancelar solo si no estan pagadas 
            (int authId, string authToken) = auth;

            IEnumerable<int> cuotasIDS = cuotasPorCancelar.Select((CuotaPorCancelarModel e) => e.CuotaId).Distinct();
            List<Cuota> cuotasBD = await (from c in data.ObtenerCuotas()
                                          where cuotasIDS.Contains(c.CuotaId)
                                          select c).ToListAsync();

            Dictionary<int, string> cuotasConcepto = cuotasBD.ToDictionary((Cuota c) => c.CuotaId, (Cuota c) => c.Concepto);

            var qCuotasPagadas = from rc in data.Query<ReciboCuota>()
                                 join cp in data.Query<CuotaPagada>() on rc.ReciboCuotaId equals cp.ReciboCuotaId
                                 where cp.Estatus == CuotaPagadaEstatus.Pagada && rc.Estatus == CuotaPagadaEstatus.Pagada && cuotasIDS.Contains(cp.CuotaId)
                                 select rc;

            if (qCuotasPagadas.Any())
            {
                return new GenericResponse
                {
                    Status = false,
                    Message = "Cuota(s) no cancelada(s), una o mas cuotas estan pagadas, se deben cancelar los pagos para cancelar las cuotas."
                };
            }

            data.Begin();

            DateTime fechaHoy = DateTime.Now;
            DimensionFecha fechaBD = await data.ObtenerFechaAsync(fechaHoy.Date);

            List<CuotaCancelada> cuotasCanceladas = cuotasPorCancelar.Select(e => e.ToCuotaCancelada(fechaBD, fechaHoy, token, authId))
                .Distinct()
                .ToList();
            await data.GuardarCuotasCanceladasAsync(cuotasCanceladas);

            List<FolioDetalle> folios = new List<FolioDetalle>();
            cuotasBD = cuotasBD.Select(cuotaBD =>
            {
                var folioTask = data.ObtenerFolioAsync(cuotaBD.Folio, cuotaBD.Serie);
                folioTask.Wait();
                var folio = folioTask.Result;
                folio.Estatus = FolioEstatus.Cancelado;
                folios.Add(folio);
                cuotaBD.Estatus = CuotaEstatus.Cancelada;
                return cuotaBD;
            }).ToList();

            await data.ActualizarCuotasAsync(cuotasBD);
            await data.ActualizarFoliosAsync(folios);

            data.Commit();
            return new GenericResponse
            {
                Status = true,
                Message = "Cuota(s) cancelada(s)"
            };
        }
        catch (Exception ex)
        {
            data.Rollback();
            logger.LogError(ex, "Ocurrio un error en la cancelación de Cuotas");
            return new GenericResponse
            {
                Status = false,
                Message = "Cuota(s) no cancelada(s)"
            };
        }
    }
    public async Task<GenericResponse> CancelaReciboCuotasPagadasAsync(ReciboCuotasPagadasPorCancelarModel cuotaPago, string token, (int, string) auth)
    {
        try
        {
            logger.LogInformation("Se inicia la cancelación del recibo de pagos de cuota");

            (int authId, string authToken) = auth;
            data.Begin();

            DateTime fechaHoy = DateTime.Now;
            DimensionFecha fechaBD = await data.ObtenerFechaAsync(fechaHoy.Date);

            var (reciboCancelado, folioReciboCancelado) = await cancelacionReciboCuota(cuotaPago.IdPago, cuotaPago.Motivo, fechaHoy, fechaBD, token, authId);

            List<FolioDetalle> folioDetalles = new List<FolioDetalle>();
            folioDetalles.Add(folioReciboCancelado);
            await data.ActualizarFoliosAsync(folioDetalles);

            data.Commit();

            logger.LogInformation($"Se finaliza la cancelación del recibo de pagos de cuota con folio {reciboCancelado.Folio}-{reciboCancelado.Serie}");

            return new GenericResponse
            {
                Status = true,
                Message = $"Recibo de pago de cuotas {reciboCancelado.Folio}-{reciboCancelado.Serie} cancelado"
            };
        }
        catch (Exception ex)
        {
            data.Rollback();
            logger.LogError(ex, "Ocurrio un error en la cancelación del recibo de pagos de cuota");
            return new GenericResponse
            {
                Status = false,
                Message = "Recibo de pago de cuotas no cancelado"
            };
        }
    }
    public async Task<GenericResponse> CancelaCuotasPagadasAsync(CuotasPagadasPorCancelarModel cuotaPago, string token, (int, string) auth)
    {
        try
        {
            logger.LogInformation("Se inicia la cancelación de pagos de cuota");

            (int authId, string authToken) = auth;
            DateTime fechaHoy = DateTime.Now;

            data.Begin();
            DimensionFecha fechaBD = await data.ObtenerFechaAsync(fechaHoy.Date);

            /// Cancelación del recibo de cuota anterior
            var (reciboCancelado, folioReciboCancelado) = await cancelacionReciboCuota(cuotaPago.IdPago, cuotaPago.Motivo, fechaHoy, fechaBD, token, authId);

            /// Se genera el nuevo recibo de cuota con las cuotas restantes
            var fechaPago = reciboCancelado.FechaPago.Fecha.Add(reciboCancelado.HoraPago);
            var cuotasCanceladas = cuotaPago.Cuotas.Select(e => e.CuotaId).Distinct().ToArray();
            var cuotasPorPagar = (from cp in reciboCancelado.CuotasPagadas
                                  where !cuotasCanceladas.Contains(cp.CuotaId)
                                  select cp).ToArray();

            var (reciboSustitucion, folioReciboSustitucion) = await pagarCuotas(cuotasPorPagar.Select(e =>
            {
                return new CuotaPorPagarModel
                {
                    CuotaId = e.CuotaId,
                    Descuento = e.Descuento,
                    Importe = e.Importe + e.Descuento,
                    PorPagar = e.Total,
                    SocioId = e.Cuota.SocioId
                };
            }).ToArray(), fechaPago, reciboCancelado.FechaPago, token, authId);

            List<FolioDetalle> folioDetalles = new List<FolioDetalle>();
            folioDetalles.Add(folioReciboSustitucion);
            folioDetalles.Add(folioReciboCancelado);
            await data.ActualizarFoliosAsync(folioDetalles);

            data.Commit();

            logger.LogInformation($"Se finaliza la cancelación de pagos de cuota con exito, se genera el recibo de pagos de cuota con folio {reciboSustitucion.Folio}-{reciboSustitucion.Serie} en sustitución del recibo con folio {reciboCancelado.Folio}-{reciboCancelado.Serie}");

            return new GenericResponse
            {
                Status = true,
                Message = $"Se ha generado el recibo de pago de cuotas {reciboSustitucion.Folio}-{reciboSustitucion.Serie} en sustitución al recibo de pago de cuotas {reciboCancelado.Folio}-{reciboCancelado.Serie} cancelado"
            };
        }
        catch (Exception ex)
        {
            data.Rollback();
            logger.LogError(ex, "Ocurrio un error en la cancelación de pagos de cuotas");
            return new GenericResponse
            {
                Status = false,
                Message = "Pago(s) de cuota(s) no cancelado(s)"
            };
        }
        finally
        {

        }
    }

    private static IGeneradorCuota ObtenerGeneradorCuota(CuotaAudiencia audiencia, CuotaCardinalidad cardinalidad, CuotaSeleccion seleccion)
        => (audiencia, cardinalidad, seleccion) switch
        {
            (CuotaAudiencia.Socios, CuotaCardinalidad.Un_Socio, CuotaSeleccion.No_Especificado) => new GeneradorCuotaSocio(),
            (CuotaAudiencia.Socios, CuotaCardinalidad.Muchos_Socios, CuotaSeleccion.Seleccion) => new GeneradorCuotaAlgunosSocios(),
            (CuotaAudiencia.Socios, CuotaCardinalidad.Muchos_Socios, CuotaSeleccion.Todos) => new GeneradorCuotaTodosSocios(),
            (CuotaAudiencia.Concesiones, CuotaCardinalidad.No_Especificado, CuotaSeleccion.No_Especificado) => new GeneradorCuotaConcesion(),
            (_, _, _) => null,
        };
    private async Task<(ReciboCuota, FolioDetalle)> pagarCuotas(CuotaPorPagarModel[] cuotasPorPagar, DateTime fechaPago, DimensionFecha fechaPagoEntidad, string tokenSesion, int authDescuento, bool esFacturable = false)
    {
        List<int> cuotasId = cuotasPorPagar.Select(e => e.CuotaId).Distinct().ToList();
        List<Cuota> cuotasBD = await (from c in data.ObtenerCuotas()
                                      where cuotasId.Contains(c.CuotaId)
                                      select c).ToListAsync();
        cuotasBD.ToDictionary((Cuota c) => c.CuotaId, (Cuota c) => c.Importe);
        Dictionary<int, string> cuotasConceptos = cuotasBD.ToDictionary((Cuota c) => c.CuotaId, (Cuota c) => c.Concepto);
        var folio = await data.ObtenerSiguienteFolioAsync(Constants.CUOTA.PAGO_SERIE, tokenSesion, Constants.CUOTA.CASTIGO_FOLIO_DESCRIPCION);
        var recibo = new ReciboCuota
        {
            Folio = folio.Folio,
            Serie = folio.Serie,
            IdPago = Guid.NewGuid(),
            FechaPagoId = fechaPagoEntidad.DimensionFechaId,
            HoraPago = fechaPago.TimeOfDay,
            Estatus = CuotaPagadaEstatus.Pagada,
            Token = tokenSesion,
            CuotasPagadas = new List<CuotaPagada>()
        };

        foreach (CuotaPorPagarModel cuotaPorPagar in cuotasPorPagar)
        {
            CuotaPagada cuotaPagada = cuotaPorPagar.ToCuotaPagada();
            if (cuotaPorPagar.Descuento > 0m && authDescuento == -1)
            {
                throw new Exception("Se ha detectado un movimiento no autorizado.");
            }
            if (cuotaPorPagar.Descuento > 0m)
            {
                cuotaPagada.AuthorizationId = authDescuento;
            }
            if (cuotaPorPagar.PorPagar > 0m && !esFacturable)
            {
                cuotaPagada.Caja = cuotaPorPagar.ToCajaIngresada(fechaPagoEntidad, fechaPago, tokenSesion, $"Ingreso por pago de cuota {cuotaPorPagar.CuotaId} - {cuotasConceptos[cuotaPorPagar.CuotaId]}");
                await data.RegisterAsync(cuotaPagada.Caja);
                cuotaPagada.CajaId = cuotaPagada.Caja.CajaId;
            }
            cuotaPagada.Folio = folio.Folio;
            cuotaPagada.Serie = folio.Serie;
            recibo.CuotasPagadas.Add(cuotaPagada);
        }

        recibo.Descuento = recibo.CuotasPagadas.Sum(e => e.Descuento);
        recibo.Importe = recibo.CuotasPagadas.Sum(e => e.Importe);
        recibo.Total = recibo.CuotasPagadas.Sum(e => e.Total);

        await data.GuardarReciboCuotaAsync(recibo);
        cuotasBD = cuotasBD.Select(delegate (Cuota e)
        {
            e.Estatus = CuotaEstatus.Pagada;
            return e;
        }).ToList();
        await data.ActualizarCuotasAsync(cuotasBD);

        return (recibo, folio);
    }
    private async Task<(ReciboCuota, FolioDetalle)> cancelacionReciboCuota(Guid idPagoACancelar, string motivo, DateTime fechaCancelacion, DimensionFecha fechaCancelacionEntidad, string tokenSesion, int authCancelacion)
    {
        var recibo = await data.Query<ReciboCuota>().Where(e => e.IdPago == idPagoACancelar)
            .Select(e => new ReciboCuota
            {
                CuotasPagadas = e.CuotasPagadas.Select(f => new CuotaPagada
                {
                    AuthorizationId = f.AuthorizationId,
                    Cuota = f.Cuota,
                    CajaId = f.CajaId,
                    CuotaId = f.CuotaId,
                    CuotaPagadaId = f.CuotaPagadaId,
                    Descuento = f.Descuento,
                    Estatus = f.Estatus,
                    Folio = f.Folio,
                    Importe = f.Importe,
                    ReciboCuotaId = f.ReciboCuotaId,
                    Serie = f.Serie,
                    Total = f.Total
                }).ToList(),
                Descuento = e.Descuento,
                Estatus = e.Estatus,
                FechaPago = e.FechaPago,
                FechaPagoId = e.FechaPagoId,
                Folio = e.Folio,
                HoraPago = e.HoraPago,
                IdPago = e.IdPago,
                Importe = e.Importe,
                ReciboCuotaId = e.ReciboCuotaId,
                Serie = e.Serie,
                Sesion = e.Sesion,
                Token = e.Token,
                Total = e.Total
            })
            .FirstAsync();

        recibo.Estatus = CuotaPagadaEstatus.PagoCancelado;
        var folio = await data.ObtenerFolioAsync(recibo.Folio, recibo.Serie);
        folio.Estatus = FolioEstatus.Cancelado;

        List<CuotaPagadaCancelada> cuotasPagadasCanceladas = new List<CuotaPagadaCancelada>();
        foreach (var cuotaPagada in recibo.CuotasPagadas.Where(e => e.Estatus == CuotaPagadaEstatus.Pagada))
        {
            cuotaPagada.Estatus = CuotaPagadaEstatus.PagoCancelado;
            cuotaPagada.Cuota.Estatus = CuotaEstatus.Generada;
            CuotaPagadaCancelada cuotaPagadaCancelada = cuotaPagada.ToCuotaPagadaCancelada(fechaCancelacionEntidad, fechaCancelacion, tokenSesion, motivo);
            cuotaPagadaCancelada.AuthorizationId = authCancelacion;

            if (cuotaPagadaCancelada.Importe > 0m)
            {
                cuotaPagadaCancelada.Caja = cuotaPagadaCancelada.ToCajaEgresada(fechaCancelacionEntidad, fechaCancelacion, tokenSesion,
                    $"Egreso por cancelación de pago de cuota {cuotaPagada.Cuota.Folio}-{cuotaPagada.Cuota.Serie} - {cuotaPagada.Cuota.Concepto}");
                await data.RegisterAsync(cuotaPagadaCancelada.Caja);
                cuotaPagadaCancelada.CajaId = cuotaPagadaCancelada.Caja.CajaId;
            }
            cuotasPagadasCanceladas.Add(cuotaPagadaCancelada);
        }
        await data.GuardarReciboCuotaAsync(recibo);
        await data.GuardarCuotasPagadasCanceladasAsync(cuotasPagadasCanceladas);

        return (recibo, folio);
    }

    private Func<ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle, List<FolioDetalle>, string, string, Task> AccionSegunEstatusUUID(int estatusUUID) =>
        estatusUUID switch
        {
            200 => ProcesarConExito,
            _ => ProcesarConError,
        };

    private async Task ProcesarConExito(ComprobanteAbstract comprobante, DateTime fecha, DimensionFecha fechaInfo, FolioDetalle folio, List<FolioDetalle> folioDetalles, string token, string notas)
    {
        Comprobante cfdi = new Comprobante
        {
            CadenaOriginal = comprobante.Timbrado.CadenaOriginal,
            CertificadoSAT = comprobante.Timbrado.CertificadoSAT,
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
            CartaPorte = System.Text.Json.JsonDocument.Parse("null"),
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
            Notas = notas
        };
        ComprobanteCuota[] cuotas = comprobante.Cuotas.Select(delegate (ComprobanteCuota e)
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
        folio.Estatus = FolioEstatus.Generado;
        folio.Descripcion = Constants.Folios.Generado;
        folioDetalles.Add(folio);
        await data.RegisterAsync(cfdi);
        await data.RegisterAllAsync(cuotas);
        await data.RegisterAllAsync(comprobante.Pagos);
        await data.RegisterAllAsync(comprobante.ComprobanteImpuestos);
    }
    private Task ProcesarConError(ComprobanteAbstract comprobante, DateTime fecha, DimensionFecha fechaInfo, FolioDetalle folio, List<FolioDetalle> folioDetalles, string token, string notas)
    {
        return Task.FromException(new Exception(comprobante.Timbrado.Mensaje));
    }
}
