using FastReport;
using FastReport.Export.PdfSimple;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Data;
using SCT.Common.Models.Operations;
using SCT.Common.Models.Pagination;
using SCT.Common.Operaciones;
using SCT.Common.Utils;
using SCT.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Logic;

public class ViajeLogic : IViajeLogic
{
    private readonly ISCTData data;
    private readonly ISocioData socioData;
    private readonly IClienteData clienteData;
    private readonly ILogger<ViajeLogic> logger;
    private readonly AppSettings appSettings;
    private readonly IConfiguration configuration;

    public ViajeLogic(ILogger<ViajeLogic> logger, IConfiguration configuration, ISCTData data, ISocioData socioData, IClienteData clienteData, AppSettings appSettings)
    {
        this.data = data;
        this.socioData = socioData;
        this.clienteData = clienteData;
        this.logger = logger;
        this.appSettings = appSettings;
        this.configuration = configuration;
    }

    #region Consultas
    public async Task<ConsultarViajeResponse<dynamic>> ConsultarContrarecibosAsync(ConsultarViajesRequest request)
    {
        IQueryable<ContrareciboViaje> q = from e in data.Query<ContrareciboViaje>()
                                          where (int?)e.ClienteId == request.ClienteId && (int)e.Estatus == 1
                                          select e;
        if (request.Contrarecibos.Any())
        {
            q = q.Where((ContrareciboViaje e) => request.Contrarecibos.Contains(e.ContrareciboViajeId));
        }
        List<ContrareciboViajeResponse> d = await q.Select((ContrareciboViaje e) => new ContrareciboViajeResponse
        {
            Cantidad = e.Cantidad,
            ClienteId = e.ClienteId,
            ContrareciboViajeId = e.ContrareciboViajeId,
            Descripcion = e.Descripcion,
            Fecha = e.FechaRegistro.Fecha,
            Folio = $"{e.Folio}-{e.Serie}",
            ImpuestosRetenidos = e.ImpuestosRetenidos,
            ImpuestosTrasladados = e.ImpuestosTrasladados,
            PrecioUnidad = e.PrecioUnidad,
            SocioId = e.SocioId,
            SocioRazonSocial = $"{e.Socio.RazonSocial} ({e.Socio.Rfc})",
            SubTotal = e.SubTotal,
            Total = e.Total
        }).ToListAsync();
        ConsultarViajeResponse<object> obj = new ConsultarViajeResponse<object>
        {
            SubTotal = d.Sum((ContrareciboViajeResponse e) => e.SubTotal),
            ImpuestosRetenidos = d.Sum((ContrareciboViajeResponse e) => e.ImpuestosRetenidos),
            ImpuestosTrasladados = d.Sum((ContrareciboViajeResponse e) => e.ImpuestosTrasladados),
            Total = d.Sum((ContrareciboViajeResponse e) => e.Total),
            TotalRegistros = d.Count
        };
        object[] array2 = (obj.Datos = d.ToArray());
        return obj;
    }

    public async Task<ConsultarViajeResponse<dynamic>> ConsultarContrarecibosDetalleAsync(ConsultarViajesRequest request)
    {
        IQueryable<ContrareciboViajeDetalle> q = from e in data.Query<ContrareciboViajeDetalle>()
                                                 where (int?)e.ClienteId == request.ClienteId && (int)e.Estatus == 1
                                                 select e;
        if (request.Contrarecibos.Any())
        {
            q = q.Where((ContrareciboViajeDetalle e) => request.Contrarecibos.Contains(e.ContrareciboViajeId));
        }
        List<ContrareciboViajeDetalleResponse> d = await q.Select((ContrareciboViajeDetalle e) => new ContrareciboViajeDetalleResponse
        {
            ContrareciboViajeId = e.ContrareciboViajeId,
            ContrareciboViajeDetalleId = e.ContrareciboViajeDetalleId,
            CamionId = e.CamionId,
            Camion = e.Camion.Numero,
            PermisoId = e.PermisoId,
            Permiso = e.Permiso.Numero,
            Referencia = e.Referencia,
            Descripcion = e.Descripcion,
            Cantidad = e.Cantidad,
            PrecioUnidad = e.PrecioUnidad,
            Importe = e.SubTotal
        }).ToListAsync();
        ConsultarViajeResponse<object> obj = new ConsultarViajeResponse<object>
        {
            SubTotal = d.Sum((ContrareciboViajeDetalleResponse e) => e.Importe),
            ImpuestosRetenidos = 0m,
            ImpuestosTrasladados = 0m,
            Total = d.Sum((ContrareciboViajeDetalleResponse e) => e.Importe),
            TotalRegistros = d.Count
        };
        object[] array2 = (obj.Datos = d.ToArray());
        return obj;
    }

    public async Task<ConsultarViajeResponse<dynamic>> ConsultarContrarecibosPadreHijoAsync(ConsultarViajesRequest request)
    {
        IQueryable<ContrareciboViajeDetalle> q =
            from cvd in data.Query<ContrareciboViajeDetalle>()
            join cv in data.Query<ContrareciboViaje>().Where(e => e.Estatus == Estatus.Activa) on cvd.ContrareciboViajeId equals cv.ContrareciboViajeId
            where (int?)cvd.ClienteId == request.ClienteId && (int)cvd.Estatus == 1
            select cvd into cv

            join ccv in from e in data.Query<ComprobanteViaje>()
                            //Generada o sustituida
                        where (int)e.Comprobante.Estatus == 1 || (int)e.Comprobante.Estatus == 2
                        select e on cv.ContrareciboViajeDetalleId equals ccv.ContrareciboViajeDetalleId into noQuiero

            from nq in noQuiero.DefaultIfEmpty()
            where nq == null
            select cv;

        if (request.Contrarecibos.Any())
        {
            q = q.Where((ContrareciboViajeDetalle e) => request.Contrarecibos.Contains(e.ContrareciboViajeId));
        }

        List<ContrareciboViajePadreHijoResponse> d = await q.Select((ContrareciboViajeDetalle cvd) => new ContrareciboViajePadreHijoResponse
        {
            ClienteId = cvd.ContrareciboViaje.ClienteId,
            ContrareciboViajeId = cvd.ContrareciboViaje.ContrareciboViajeId,
            Descripcion = cvd.ContrareciboViaje.Descripcion,
            Fecha = cvd.ContrareciboViaje.FechaRegistro.Fecha,
            Folio = $"{cvd.ContrareciboViaje.Folio}-{cvd.ContrareciboViaje.Serie}",
            SocioId = cvd.ContrareciboViaje.SocioId,
            SocioRazonSocial = $"{cvd.ContrareciboViaje.Socio.RazonSocial} ({cvd.ContrareciboViaje.Socio.Rfc})",
            ContrareciboViajeDetalleId = cvd.ContrareciboViajeDetalleId,
            CamionId = cvd.CamionId,
            Camion = cvd.Camion.Numero,
            PermisoId = cvd.PermisoId,
            Permiso = cvd.Permiso.Numero,
            Referencia = cvd.Referencia,
            DescripcionViaje = cvd.Descripcion,
            Cantidad = cvd.Cantidad,
            PrecioUnidad = cvd.PrecioUnidad,
            SubTotal = cvd.SubTotal,
            ImpuestosRetenidos = cvd.ImpuestosRetenidos,
            ImpuestosTrasladados = cvd.ImpuestosTrasladados,
            Total = cvd.Total
        }).ToListAsync();
        CalcularContrareciboViajeModel calculo = await new CalcularSaldoViajeOperation(new CalcularContrareciboViajeModel
        {
            SubTotal = d.Sum((ContrareciboViajePadreHijoResponse e) => e.SubTotal)
        }, data).Execute();
        ConsultarViajeResponse<object> obj = new ConsultarViajeResponse<object>
        {
            SubTotal = calculo.SubTotal,
            ImpuestosRetenidos = calculo.ImpuestosRetenidos,
            ImpuestosTrasladados = calculo.ImpuestosTrasladados,
            Total = calculo.Total,
            TotalRegistros = d.Count
        };
        object[] array2 = (obj.Datos = d.ToArray());
        return obj;
    }

    public async Task<ConsultarViajeResponse<dynamic>> ConsultarAsync(ConsultarViajesRequest request)
    {
        return request.Tipo switch
        {
            ConsultarViajeTipo.PorContrarecibos => await ConsultarContrarecibosAsync(request),
            ConsultarViajeTipo.PorContrarecibosDetalle => await ConsultarContrarecibosDetalleAsync(request),
            ConsultarViajeTipo.PorOrdenesTrabajo => null,
            ConsultarViajeTipo.PorOrdenesTrabajoDetalle => null,
            ConsultarViajeTipo.PorContrarecibosPadreHijo => await ConsultarContrarecibosPadreHijoAsync(request),
            _ => null,
        };
    }
    #endregion

    #region Busquedas
    public async Task<BuscarContrareciboModel[]> FindAsync(BuscarContrareciboRequest request)
    {
        IQueryable<BuscarContrareciboModel> query = data.BuscarContrarecibos();
        if (request.ClienteId.HasValue && request.ClienteId.Value > 0)
        {
            query = query.Where((BuscarContrareciboModel e) => (int?)e.ClienteId == request.ClienteId);
        }
        if (request.SocioId.HasValue && request.SocioId.Value > 0)
        {
            query = query.Where((BuscarContrareciboModel e) => (int?)e.SocioId == request.SocioId);
        }
        if (request.Folio.HasValue && request.Folio.Value > 0)
        {
            query = query.Where((BuscarContrareciboModel e) => (int?)e.Folio == request.Folio);
        }
        if (!string.IsNullOrWhiteSpace(request.Camion))
        {
            query = query.Where((BuscarContrareciboModel e) => e.CamionNumero.Contains(request.Camion));
        }
        if (!string.IsNullOrWhiteSpace(request.Pedido))
        {
            query = query.Where((BuscarContrareciboModel e) => e.Referencia.Contains(request.Pedido));
        }
        if (request.FechaDesde.HasValue)
        {
            query = query.Where((BuscarContrareciboModel e) => e.Fecha >= request.FechaDesde);
        }
        if (request.FechaHasta.HasValue)
        {
            query = query.Where((BuscarContrareciboModel e) => e.Fecha <= request.FechaHasta);
        }
        return await query.ToArrayAsync();
    }

    public async Task<BuscarContrarecibo2Model[]> Find2Async(BuscarContrareciboV2Request request)
    {
        IQueryable<BuscarContrarecibo2Model> query = data.BuscarContrarecibos2();
        if (request.Tipo == TipoBusqueda.Socio && request.SocioId.HasValue && request.SocioId.Value > 0)
        {
            query = query.Where((BuscarContrarecibo2Model e) => (int?)e.SocioId == request.SocioId);
        }
        if (request.Tipo == TipoBusqueda.Folio && request.Folio.HasValue && request.Folio.Value > 0)
        {
            query = query.Where((BuscarContrarecibo2Model e) => (int?)e.Folio == request.Folio);
        }
        if (request.FechaDesde.HasValue)
        {
            query = query.Where((BuscarContrarecibo2Model e) => e.Fecha >= request.FechaDesde);
        }
        if (request.FechaHasta.HasValue)
        {
            query = query.Where((BuscarContrarecibo2Model e) => e.Fecha <= request.FechaHasta);
        }
        if (request.Estatus == ViajeEstatus.Generada || request.Estatus == ViajeEstatus.Cancelada)
        {
            var estatus = request.Estatus == ViajeEstatus.Generada ? Estatus.Activa : Estatus.Inactiva;
            query = query.Where((BuscarContrarecibo2Model e) => e.EstatusContrarecibo == estatus && e.EstatusViaje == estatus);
        }
        return await query.ToArrayAsync();
    }
    #endregion

    #region Paginaciones
    public async Task<PaginatedResponse<ViajePaginated>> GetPaginatedAsync(PaginatedRequest request)
    {
        return await data.ObtenerViajesPaginadosAsync(request);
    }

    public async Task<PaginatedResponse<ViajeODTPaginated>> GetPaginatedODTAsync(PaginatedRequest request)
    {
        return await data.ObtenerODTViajesPaginadosAsync(request);
    }

    public async Task<PaginatedResponse<ContrareciboPaginated>> GetContrareciboPaginatedAsync(PaginatedRequest request)
    {
        return await data.ObtenerContrarecibosPaginadosAsync(request);
    }

    public async Task<PaginatedResponse<ContrareciboDetallePaginated>> GetContrareciboDetallePaginatedAsync(int id, PaginatedRequest request)
    {
        return await data.ObtenerContrarecibosDetallePaginadosAsync(id, request);
    }
    #endregion

    #region Orden de trabajo
    public async Task<OrdenTrabajo> ObtenerOdtAsync(int id)
    {
        return await data.ObtenerOrdenTrabajoAsync(id);
    }
    public async Task<List<OrdenTrabajoModel>> ObtenerOdtClienteAsync(int id)
    {
        try
        {
            return await (from e in data.ObtenerOrdenesTrabajo()
                          where e.ClienteId == id
                          select e).ToListAsync();
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            logger.LogError(ex, "Error al obtener ordenes de trabajo.");
            throw ex;
        }
    }
    public async Task<OrdenTrabajo> RegistrarOdt(OrdenTrabajo entity, string token)
    {
        try
        {
            DimensionFecha fechaRegistro = await data.ObtenerFechaAsync(DateTime.Today);
            data.Begin();
            FolioDetalle folio = await data.ObtenerSiguienteFolioAsync("OT", token, "Serie para ordenes de trabajo de viaje");

            var ids = entity.Detalle.Select((OrdenTrabajoDetalle e) => e.ContrareciboViajeDetalleId).ToArray();
            var subTotal = data.Query<ContrareciboViajeDetalle>().Where(e => ids.Contains(e.ContrareciboViajeDetalleId)).Select(e => e.SubTotal).Sum();
            CalcularContrareciboViajeModel calculo = await new CalcularSaldoViajeOperation(new CalcularContrareciboViajeModel
            {
                SubTotal = subTotal
            }, data).Execute();

            foreach (OrdenTrabajoDetalle det in entity.Detalle)
            {
                det.OrdenTrabajo = entity;
            }
            IEnumerable<OrdenTrabajoImpuesto> impuestosTrasladados = calculo.Traslados.Select(e => new OrdenTrabajoImpuesto
            {
                PorcentajeImpuesto = e.TasaOCuota,
                TipoImpuesto = e.TipoImpuesto
            });
            IEnumerable<OrdenTrabajoImpuesto> impuestosRetenidos = calculo.Retenciones.Select(e => new OrdenTrabajoImpuesto
            {
                PorcentajeImpuesto = e.TasaOCuota,
                TipoImpuesto = e.TipoImpuesto
            });
            entity.Impuestos = new List<OrdenTrabajoImpuesto>();
            entity.Impuestos.AddRange(impuestosTrasladados);
            entity.Impuestos.AddRange(impuestosRetenidos);
            entity.Estatus = Estatus.Activa;
            entity.FechaRegistroId = fechaRegistro.DimensionFechaId;
            entity.Folio = folio.Folio;
            entity.HoraRegistro = DateTime.Now.TimeOfDay;
            entity.ImpuestosRetenidos = calculo.ImpuestosRetenidos;
            entity.ImpuestosTrasladados = calculo.ImpuestosTrasladados;
            entity.Serie = folio.Serie;
            entity.SubTotal = calculo.SubTotal;
            entity.Token = token;
            entity.Total = calculo.Total;
            await data.GuardarOdtAsync(entity);
            data.Commit();
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            data.Rollback();
            logger.LogError(ex, "Error en la generación de la orden de trabajo.");
            throw ex;
        }
        return entity;
    }
    #endregion

    public async Task<OperacionResponse<T>> HacerOperacionAsync<T>(OperacionEnum op, T modelo) where T : class
    {
        try
        {
            IOperation<T> operation = op switch
            {
                OperacionEnum.CalcularContrareciboViaje => (IOperation<T>)new CalcularSaldoViajeOperation(modelo as CalcularContrareciboViajeModel, data),
                _ => null,
            };
            IOperation<T> operacion = operation;
            T res = await operacion.Execute();
            return new OperacionResponse<T>
            {
                Modelo = res,
                Message = "Ok",
                Status = true
            };
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return new OperacionResponse<T>
            {
                Status = false,
                Message = ex.Message,
                Modelo = modelo
            };
        }
    }

    #region Contrarecibo de viaje
    public async Task<ContrareciboViaje> ObtenerContrareciboAsync(int id, ObtenerOptions options)
    {
        var contrarecibo = await data.ObtenerContrarecibo(id);
        if (contrarecibo != null)
        {
            var q = from d in contrarecibo.Detalle select d;

            if (!options.TraerHijosInactivos)
            {
                q = q.Where(d => d.Estatus == Estatus.Activa);
            }

            foreach (var detalle in q)
            {
                detalle.ContrareciboViaje = null;
                if (detalle.Comprobantes != null)
                {
                    foreach (var comprobante in detalle.Comprobantes)
                    {
                        comprobante.ContrareciboViaje = null;
                        comprobante.ContrareciboViajeDetalle = null;
                    }
                }
            }

            contrarecibo.Detalle = q.ToList();

            foreach (var impuesto in contrarecibo.Impuestos)
            {
                impuesto.ContrareciboViaje = null;
            }
        }
        return contrarecibo;
    }
    public async Task<ContrareciboViaje> RegistrarContraRecibo(ContrareciboViaje entity, string token)
    {
        logger.LogInformation("Inicia la generación del contrarecibo de viaje.");
        if (entity.Detalle.Count > 9)
        {
            throw new Exception("No se puede registrar este contrarecibo ya que excede el numero máximo de viajes que son 9.");
        }
        Cliente cliente;
        Socio socio;
        CamionSocioModel camion;
        DimensionFecha fechaRegistro;
        FolioDetalle folio;
        CalcularSaldoViajeOperation calculadora;
        CalcularContrareciboViajeModel saldo;
        Dictionary<int, CamionSocioModel> camiones = null;
        ContrareciboViajeImpuesto[] impuestosTrasladados = null;
        ContrareciboViajeImpuesto[] impuestosRetenidos = null;
        try
        {

            var qSocio = (from e in socioData.GetAll()
                          where e.SocioId == entity.SocioId && e.Rfc == entity.Socio.Rfc
                          select e);
            var qCliente = (from e in clienteData.GetAll()
                            where e.ClienteId == entity.ClienteId && e.Rfc == entity.Cliente.Rfc
                            select e);

            if (!(await qSocio.AnyAsync())) throw new Exception("El socio no se encuentra registrado.");
            if (!(await qCliente.AnyAsync())) throw new Exception("El cliente no se encuentra registrado.");

            camiones = new Dictionary<int, CamionSocioModel>();
            socio = await qSocio.FirstOrDefaultAsync();
            cliente = await qCliente.FirstOrDefaultAsync();
            calculadora = new CalcularSaldoViajeOperation(data);

            foreach (var (camionId, elCamion) in entity.Detalle.Select((ContrareciboViajeDetalle e) => (e.CamionId, e.Camion.Numero)))
            {
                var (noCamion, noPermiso) = elCamion.Split(" ");

                var qCamion = (from e in socioData.ObtenerSociosCamiones()
                               where e.SocioId == socio.SocioId && e.CamionId == camionId && e.Camion == noCamion
                               select e);
                if (!(await qCamion.AnyAsync())) throw new Exception("El camión " + elCamion + " no se encuentra registrado o no tiene permiso asignado.");

                camion = await qCamion.FirstOrDefaultAsync();
                if (!camiones.ContainsKey(camion.CamionId)) camiones.Add(camion.CamionId, camion);
            }

            fechaRegistro = await data.ObtenerFechaAsync(DateTime.Today);
            var calcularRetencion = entity.ImpuestosRetenidos > 0;

            data.Begin();
            folio = await data.ObtenerSiguienteFolioAsync("CV", token, "Serie para contrarecibos de viaje");

            foreach (var detalle in entity.Detalle)
            {
                detalle.ContrareciboViaje = entity;
                detalle.PermisoId = camiones[detalle.CamionId].PermisoId;
                detalle.FechaRegistroId = fechaRegistro.DimensionFechaId;
                detalle.SocioId = socio.SocioId;
                detalle.ClienteId = cliente.ClienteId;
                detalle.Estatus = Estatus.Activa;
                detalle.Rfc = socio.Rfc;
                detalle.Placas = data.Query<Camion>().Where(e => e.CamionId == detalle.CamionId).Select(e => e.Placas).FirstOrDefault();
                detalle.Token = token;

                saldo = await calculadora.ExecuteAsync(new CalcularContrareciboViajeModel
                {
                    SubTotal = detalle.Cantidad * detalle.PrecioUnidad,
                    CalcularRetencion = calcularRetencion
                });

                detalle.Cantidad = detalle.Cantidad;
                detalle.PrecioUnidad = detalle.PrecioUnidad;
                detalle.SubTotal = saldo.SubTotal;
                detalle.ImpuestosRetenidos = saldo.ImpuestosRetenidos;
                detalle.ImpuestosTrasladados = saldo.ImpuestosTrasladados;
                detalle.Total = saldo.Total;
            }

            saldo = await calculadora.ExecuteAsync(new CalcularContrareciboViajeModel
            {
                SubTotal = entity.Detalle.Sum(e => e.SubTotal),
                CalcularRetencion = calcularRetencion
            });

            impuestosTrasladados = saldo.Traslados.Select(e => new ContrareciboViajeImpuesto
            {
                TasaOCuota = e.TasaOCuota,
                TipoImpuesto = Constants.TipoImpuesto.TRASLADO,
                Impuesto = e.Impuesto
            }).ToArray();

            impuestosRetenidos = saldo.Retenciones.Select(e => new ContrareciboViajeImpuesto
            {
                TasaOCuota = e.TasaOCuota,
                TipoImpuesto = Constants.TipoImpuesto.RETENCION,
                Impuesto = e.Impuesto
            }).ToArray();

            entity.Impuestos = new List<ContrareciboViajeImpuesto>();
            entity.Impuestos.AddRange(impuestosTrasladados);
            entity.Impuestos.AddRange(impuestosRetenidos);
            entity.Folio = folio.Folio;
            entity.Serie = folio.Serie;
            entity.FechaRegistroId = fechaRegistro.DimensionFechaId;
            entity.HoraRegistro = DateTime.Now.TimeOfDay;
            entity.SocioId = socio.SocioId;
            entity.ClienteId = cliente.ClienteId;
            entity.Cantidad = entity.Detalle.Sum((ContrareciboViajeDetalle e) => e.Cantidad);
            entity.SubTotal = saldo.SubTotal;
            entity.ImpuestosRetenidos = saldo.ImpuestosRetenidos;
            entity.ImpuestosTrasladados = saldo.ImpuestosTrasladados;
            entity.Total = saldo.Total;
            entity.Estatus = Estatus.Activa;
            entity.Token = token;
            await data.GuardarContrareciboAsync(entity);
            data.Commit();
            logger.LogInformation("Fin de la generación del contrarecibo de viaje.");
        }
        catch (Exception ex)
        {
            data.Rollback();
            logger.LogError(ex, "Error en la generación del contrarecibo de viaje.");
            throw ex;
        }
        finally
        {
            cliente = null;
            socio = null;
            camion = null;
            fechaRegistro = null;
            folio = null;
            calculadora = null;
            saldo = null;
            Utilities.Clear(camiones);
            Utilities.Clear(impuestosTrasladados);
            Utilities.Clear(impuestosRetenidos);
        }
        return entity;
    }
    public async Task<ContrareciboViaje> EditarContraRecibo(ContrareciboViaje entity, string token)
    {
        Dictionary<int, CamionSocioModel> camiones = null;
        CalcularSaldoViajeOperation calculadora;
        DimensionFecha fechaRegistro;
        CamionSocioModel camion;
        ContrareciboViajeImpuesto[] impuestosTrasladados = null;
        ContrareciboViajeImpuesto[] impuestosRetenidos = null;
        try
        {
            logger.LogInformation($"Inicia la actualización del contrarecibo de viaje ${entity.Folio}-${entity.Serie}.");

            var cantidadRegistrada = entity.Detalle.Where(e => e.ContrareciboViajeDetalleId > 0).Count();
            var cantidadNoRegistrada = entity.Detalle.Where(e => e.ContrareciboViajeDetalleId == 0).Count();

            if (
                (cantidadRegistrada >= 9 && cantidadNoRegistrada > 0)
                || (cantidadRegistrada < 9 && (cantidadRegistrada + cantidadNoRegistrada) > 9)
                )
                throw new Exception("No se puede registrar este contrarecibo ya que excede el numero máximo de viajes que son 9.");

            camiones = new Dictionary<int, CamionSocioModel>();
            calculadora = new CalcularSaldoViajeOperation(data);

            foreach (var (camionId, elCamion) in entity.Detalle.Select(e => (e.CamionId, e.Camion.Numero)))
            {
                var (numeroCamion, numeroPermiso) = elCamion.Split(' ');
                var qCamion = (from e in socioData.ObtenerSociosCamiones()
                               where e.SocioId == entity.SocioId && e.CamionId == camionId && e.Camion == numeroCamion
                               select e);
                if (!(await qCamion.AnyAsync())) throw new Exception("El camión " + elCamion + " no se encuentra registrado o no tiene permiso asignado.");

                camion = await qCamion.FirstOrDefaultAsync();
                if (!camiones.ContainsKey(camion.CamionId)) camiones.Add(camion.CamionId, camion);
            }

            var idsViajes = entity.Detalle.Where(e => e.ContrareciboViajeDetalleId > 0 && e.Token == "X").Select(e => e.ContrareciboViajeDetalleId).ToList();

            var qFacturado = from c in data.BuscarComprobantes().Where(e => e.Estatus == ComprobanteEstatus.Generada)
                             join cv in data.Query<ComprobanteViaje>() on c.Uuid equals cv.UUID
                             join cvd in data.Query<ContrareciboViajeDetalle>() on cv.ContrareciboViajeDetalleId equals cvd.ContrareciboViajeDetalleId
                             where idsViajes.Contains(cv.ContrareciboViajeDetalleId)
                             select new { c, cv, cvd };

            if (await qFacturado.AnyAsync())
            {
                var qSelect = qFacturado.Select(a => $"Referencia de viaje {a.cvd.Referencia} en comprobante {a.c.Folio}-{a.c.Serie}");
                var sonMuchos = qFacturado.Count() > 1;
                var folios = sonMuchos
                    ? qSelect.Aggregate((e1, e2) => $"{e1}, {e2}")
                    : qSelect.FirstOrDefault();
                throw new Exception($"No se puede actualizar el contrarecibo por que uno o mas viajes estan facturados: {folios}");
            }

            fechaRegistro = await data.ObtenerFechaAsync(DateTime.Today);
            var calcularRetencion = entity.ImpuestosRetenidos > 0;
            var saldo = await calculadora.ExecuteAsync(new CalcularContrareciboViajeModel
            {
                SubTotal = entity.Detalle.Sum(e => e.SubTotal),
                CalcularRetencion = calcularRetencion
            });

            foreach (var detalle in entity.Detalle)
            {
                saldo = await calculadora.ExecuteAsync(new CalcularContrareciboViajeModel
                {
                    SubTotal = detalle.Cantidad * detalle.PrecioUnidad,
                    CalcularRetencion = calcularRetencion
                });
                detalle.FechaRegistroId = fechaRegistro.DimensionFechaId;
                detalle.Cantidad = detalle.Cantidad;
                detalle.PrecioUnidad = detalle.PrecioUnidad;
                detalle.SubTotal = saldo.SubTotal;
                detalle.ImpuestosRetenidos = saldo.ImpuestosRetenidos;
                detalle.ImpuestosTrasladados = saldo.ImpuestosTrasladados;
                detalle.PermisoId = camiones[detalle.CamionId].PermisoId;
                detalle.Estatus = Estatus.Activa;
                detalle.Rfc = data.Query<Socio>().Where(e => e.SocioId == detalle.SocioId).Select(e => e.Rfc).FirstOrDefault();
                detalle.Placas = data.Query<Camion>().Where(e => e.CamionId == detalle.CamionId).Select(e => e.Placas).FirstOrDefault();
                detalle.Token = token;
                detalle.Total = saldo.Total;
            }

            saldo = await calculadora.ExecuteAsync(new CalcularContrareciboViajeModel
            {
                SubTotal = entity.Detalle.Sum(e => e.SubTotal),
                CalcularRetencion = calcularRetencion
            });

            impuestosTrasladados = saldo.Traslados.Select(e => new ContrareciboViajeImpuesto
            {
                TasaOCuota = e.TasaOCuota,
                TipoImpuesto = Constants.TipoImpuesto.TRASLADO,
                Impuesto = e.Impuesto
            }).ToArray();

            impuestosRetenidos = saldo.Retenciones.Select(e => new ContrareciboViajeImpuesto
            {
                TasaOCuota = e.TasaOCuota,
                TipoImpuesto = Constants.TipoImpuesto.RETENCION,
                Impuesto = e.Impuesto
            }).ToArray();

            entity.Impuestos = new List<ContrareciboViajeImpuesto>();
            entity.Impuestos.AddRange(impuestosTrasladados);
            entity.Impuestos.AddRange(impuestosRetenidos);
            entity.Cantidad = entity.Detalle.Sum((ContrareciboViajeDetalle e) => e.Cantidad);
            entity.SubTotal = saldo.SubTotal;
            entity.ImpuestosRetenidos = saldo.ImpuestosRetenidos;
            entity.ImpuestosTrasladados = saldo.ImpuestosTrasladados;
            entity.Total = saldo.Total;

            data.Begin();

            await data.GuardarContrareciboAsync(entity);

            data.Commit();
            logger.LogInformation("Fin de la generación del contrarecibo de viaje.");
        }
        catch (Exception ex)
        {
            data.Rollback();
            logger.LogError(ex, "Error en la generación del contrarecibo de viaje.");
            throw ex;
        }
        finally
        {
            camion = null;
            calculadora = null;
            Utilities.Clear(camiones);
        }
        return entity;
    }
    public async Task CancelarContraRecibo(CancelarContraReciboViajeRequest model, string token)
    {
        try
        {
            await data.CancelarContrareciboViajeAsync(model.ContrareciboId, model.Motivo, token);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cancelar el contrarecibo de viaje");
            throw;
        }
    }
    public async Task<(byte[], ContrareciboViaje)> GenerateContrareciboPrintDocument(int id, string basePath)
    {
        var directoryReports = System.IO.Directory.CreateDirectory(appSettings.ReportsFolder.Base.Replace("~\\", ""));
        var directoryTemp = System.IO.Directory.CreateDirectory($"{appSettings.TempFolder.Replace("~\\", "")}\\contrarecibos");

        string filePath = System.IO.Path.Combine(directoryReports.FullName, appSettings.ReportsFolder.Viaje);
        string tempPath = directoryTemp.FullName;

        var contrarecibo = await data.Query<ContrareciboViaje>().Where(e => e.ContrareciboViajeId == id).FirstOrDefaultAsync();

        using Report report = Report.FromFile(filePath);
        report.Dictionary.Connections[0].ConnectionString = configuration.GetSCTConnectionString();
        using PDFSimpleExport pdf = new PDFSimpleExport();
        pdf.ImageDpi = Constants.Settings.PdfImageDpi;
        report.SetParameterValue("id", id);
        report.Prepare();
        report.Export(pdf, $"{tempPath}\\contrarecibo_viaje_{contrarecibo.Folio}-{contrarecibo.Serie}.pdf");
        var buffer = await File.ReadAllBytesAsync(pdf.GeneratedFiles.First());
        System.IO.File.Delete($"{tempPath}\\contrarecibo_viaje_{contrarecibo.Folio}-{contrarecibo.Serie}.pdf");
        return (buffer, contrarecibo);
    }

    public async Task<GenericResponse> ConciliacionAsync(ConciliacionViajeRequest request)
    {
        try
        {
            return new GenericResponse<dynamic>()
            {
                Data = await obtenerConciliacionSwitch(request.Tipo)(request),
                Message = "Conciliacion obtenida",
                Status = true
            };
        }
        catch (Exception ex)
        {
            logger.LogError("Error en conciliacion de viajes", ex);
            throw ex;
        }
    }

    public async Task<ObtenerViajesPorNCResponse[]> ObtenerViajesporNCAsync(int notaCreditoId)
    {
        try
        {
            var query = from nc in data.Query<NotaCredito>()
                        join cnc in data.Query<ComprobanteNotaCredito>() on nc.NotaCreditoId equals cnc.NotaCreditoId
                        join cv in data.Query<ComprobanteViaje>() on cnc.Comprobante.UUID equals cv.UUID
                        where nc.NotaCreditoId == notaCreditoId
                        select new ObtenerViajesPorNCResponse
                        {
                            NotaCreditoId  = nc.NotaCreditoId,
                            ContrareciboViajeId  = cv.ContrareciboViajeId,
                            ContrareciboViajeDetalleId  = cv.ContrareciboViajeDetalleId,
                            SocioId  = cv.ContrareciboViaje.SocioId,
                            RazonSocial  = cv.ContrareciboViaje.Socio.RazonSocial,
                            Folio  = $"{cv.ContrareciboViaje.Folio} {cv.ContrareciboViaje.Serie}", // + " " + cv.ContrareciboViaje.Serie,
                            Detalle  = cv.ContrareciboViaje.Descripcion + " " + cv.ContrareciboViajeDetalle.Descripcion,
                            Referencia  = cv.ContrareciboViajeDetalle.Referencia,
                            Importe = cv.ContrareciboViajeDetalle.SubTotal,
                            Total = cv.ContrareciboViajeDetalle.Total
                        };

            var viajesPorNC = await query.ToArrayAsync();

            var queryRNC = from rvnc in data.Query<RelacionViajesNotasCredito>()
                           where rvnc.NotaCreditoId == notaCreditoId
                           select rvnc;

            if (await queryRNC.AnyAsync())
            {
                var rncs = await queryRNC.ToListAsync();

                foreach (var viaje in viajesPorNC)
                {
                    var q = rncs.Where(e => e.ContrareciboViajeDetalleId == viaje.ContrareciboViajeDetalleId);
                    if (q.Any())
                    {
                        var p = q.First();
                        viaje.MontoNC = p.Importe;
                    }
                }
            }

            return viajesPorNC;
        }
        catch
        {
            throw;
        }
    }

    public async Task LimpiarViajesporNCAsync(int notaCreditoId)
    {
        logger.LogInformation("Limpiar Viaje NC Async - Iniciado");

        try
        {
            data.Begin();

            await data.EliminarViajesPorNC(notaCreditoId);

            data.Commit();

            logger.LogInformation("Registrar Viaje NC Async - Finalizado");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Limpiar Viaje NC Async - Error");
            data.Rollback();
            throw;
        }
    }


    private Func<ConciliacionViajeRequest, Task<object>> obtenerConciliacionSwitch(TipoConciliacion tipo) => tipo switch
    {
        TipoConciliacion.Viaje => ObtenerConciliacionViaje,
        TipoConciliacion.Factura => ObtenerConciliacionFactura,
        TipoConciliacion.Liquidacion => ObtenerConciliacionLiquidacion,
        _ => throw new NotImplementedException()
    };

    private async Task<Object> ObtenerConciliacionViaje(ConciliacionViajeRequest request)
    {
        var q = data.ObtenerConciliacionViaje().Where(e => e.ContrareciboViajeId == request.Id);

        var qFacturas = from c in data.Query<Comprobante>()
                        join x in q on c.UUID equals x.Uuid
                        select c;

        var qLiquidaciones = from l in data.Query<Liquidacion>()
                             join x in q on l.LiquidacionId equals x.LiquidacionId
                             select l;

        var qViajes = from v in data.Query<ContrareciboViaje>()
                      join x in q on v.ContrareciboViajeId equals x.ContrareciboViajeId
                      select v;

        var model = new ConciliacionViajeResponse
        {
            ContrareciboViaje = await qViajes.FirstOrDefaultAsync(),
            Facturas = await qFacturas.ToListAsync(),
            Liquidaciones = await qLiquidaciones.ToListAsync(),
        };

        return model;
    }
    private async Task<Object> ObtenerConciliacionFactura(ConciliacionViajeRequest request)
    {
        var folio = $"{request.Folio}";
        var q = data.ObtenerConciliacionViaje().Where(e => e.FolioFactura == folio);

        var qFacturas = from c in data.Query<Comprobante>()
                        join x in q on c.UUID equals x.Uuid
                        select c;

        var qLiquidaciones = from l in data.Query<Liquidacion>()
                             join x in q on l.LiquidacionId equals x.LiquidacionId
                             select l;

        var qViajes = from v in data.Query<ContrareciboViaje>()
                      join x in q on v.ContrareciboViajeId equals x.ContrareciboViajeId
                      select v;

        var model = new ConciliacionFacturaResponse
        {
            Factura = await qFacturas.FirstOrDefaultAsync(),
            ContrarecibosViaje = await qViajes.ToListAsync(),
            Liquidaciones = await qLiquidaciones.ToListAsync(),
        };

        return model;
    }
    private async Task<Object> ObtenerConciliacionLiquidacion(ConciliacionViajeRequest request)
    {
        var q = data.ObtenerConciliacionViaje().Where(e => e.FolioLiquidacion == request.Folio);

        var qFacturas = from c in data.Query<Comprobante>()
                        join x in q on c.UUID equals x.Uuid
                        select c;

        var qLiquidaciones = from l in data.Query<Liquidacion>()
                             join x in q on l.LiquidacionId equals x.LiquidacionId
                             select l;

        var qViajes = from v in data.Query<ContrareciboViaje>()
                      join x in q on v.ContrareciboViajeId equals x.ContrareciboViajeId
                      select v;

        var model = new ConciliacionLiquidacionResponse
        {
            Liquidacion = await qLiquidaciones.FirstOrDefaultAsync(),
            Facturas = await qFacturas.ToListAsync(),
            ContrarecibosViaje = await qViajes.ToListAsync(),
        };

        return model;

    }

    #endregion
}
