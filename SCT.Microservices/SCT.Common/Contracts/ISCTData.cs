using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Data;
using SCT.Common.Models.Pagination;
using SCT.Common.Models.TableFunctions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;

namespace SCT.Common.Contracts;

public interface ISCTData : IData, IReporteData
{
    #region Paginaciones

    #region Paginacion de Cuotas
    /// <summary>
    /// Task<PaginatedResponse<CuotaNoPagadaModel>> GetPaginatedAsync(PaginatedRequest request)
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<PaginatedResponse<CuotaNoPagadaModel>> ObtenerCuotasNoPagadasPaginadasAsync(PaginatedRequest request);
    /// <summary>
    /// Task<PaginatedResponse<CuotaPagadaModel>> GetPaginatedPagadasAsync(PaginatedRequest request)
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<PaginatedResponse<CuotaPagadaModel>> ObtenerCuotasPagadasPaginadasAsync(PaginatedRequest request);
    /// <summary>
    /// Task<PaginatedResponse<CuotaCanceladaModel>> GetPaginatedCanceladasAsync(PaginatedRequest request)
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<PaginatedResponse<CuotaCanceladaModel>> ObtenerCuotasCanceladasPaginadasAsync(PaginatedRequest request);
    #endregion

    #region Paginacion de Cajas
    Task<PaginatedResponse<CajaPaginated>> ObtenerCajasPaginadasAsync(PaginatedRequest request);
    #endregion

    #region Paginacion de Comprobantes
    Task<PaginatedResponse<ComprobanteNewModel>> ObtenerComprobantesPaginadosAsync(PaginatedRequest request);
    Task<PaginatedResponse<object>> ExportarComprobantesAsync(PaginatedRequest request);
    Task<PaginatedResponse<ComprobanteModel>> ObtenerComprobantesCanceladosPaginadosAsync(PaginatedRequest request);
    Task<PaginatedResponse<object>> ObtenerComprobantesNCPaginadosAsync(PaginatedRequest request);
    
    #endregion

    #region Paginacion de Camiones
    Task<PaginatedResponse<CamionPaginated>> ObtenerCamionesPaginadosAsync(PaginatedRequest request);
    #endregion

    #region Paginacion de Bancos
    Task<PaginatedResponse<BancoPaginated>> ObtenerBancosPaginadosAsync(PaginatedRequest request);
    #endregion

    #region Paginacion de Permisos
    Task<PaginatedResponse<PermisoPaginated>> ObtenerPermisosPaginadosAsync(PaginatedRequest request);
    #endregion

    #region Paginacion de Viajes
    Task<PaginatedResponse<ViajePaginated>> ObtenerViajesPaginadosAsync(PaginatedRequest request);
    Task<PaginatedResponse<ViajeODTPaginated>> ObtenerODTViajesPaginadosAsync(PaginatedRequest request);
    Task<PaginatedResponse<ContrareciboPaginated>> ObtenerContrarecibosPaginadosAsync(PaginatedRequest request);
    Task<PaginatedResponse<ContrareciboDetallePaginated>> ObtenerContrarecibosDetallePaginadosAsync(int id, PaginatedRequest request);

    #endregion

    #region Paginacion de Liquidaciones
    Task<PaginatedResponse<LiquidacionPaginated>> ObtenerPaginadoLiquidacionesAsync(PaginatedRequest request);
    #endregion

    #endregion

    #region Cuotas
    IQueryable<PermisoSinCuotaOrdinariaModel> ObtenerPermisosSinCuotaOrdinaria(DimensionFecha fecha);
    IQueryable<CuotaVencidaModel> ObtenerCuotasVencidas(DimensionFecha fecha, int diaVencimiento);
    IQueryable<CuotaPagadaDetalleModel> ObtenerCuotasPagadasDetalle();
    IQueryable<CuotaPagadaDetalleSinComprobanteModel> ObtenerCuotasPagadasDetalleSinComprobante();
    IQueryable<Cuota> ObtenerCuotas();
    IQueryable<CuotaPagada> ObtenerCuotasPagadas();
    IQueryable<CuotaPorPagarModel> ObtenerCuotasPorPagar();
    IQueryable<CuotaCanceladaDetalleModel> ObtenerCuotasCanceladasDetalle();
    IQueryable<DashboardMensual> DashboardCuotasMensual();
    Task GuardarCuotasAsync(List<Cuota> cuotas);
    Task GuardarCuotasPagadasCanceladasAsync(List<CuotaPagadaCancelada> cuotas_canceladas);
    Task GuardarCuotasCanceladasAsync(List<CuotaCancelada> cuotas_canceladas);
    Task GuardarReciboCuotaAsync(ReciboCuota recibo);
    Task ActualizarCuotasAsync(List<Cuota> cuotas);
    Task ActualizarCuotasPagadasAsync(List<CuotaPagada> cuotas_pagadas);
    #endregion

    #region Fechas
    Task<DimensionFecha> ObtenerFechaAsync(DateTime fecha);
    IAsyncEnumerable<DimensionFecha> ObtenerRangoFechasAsync(DateTime start, DateTime end);
    #endregion

    #region Folios
    Task<FolioDetalle> ObtenerSiguienteFolioAsync(string serie, string token, string descripcion = "", string nota = "");
    Task ActualizarFoliosAsync(List<FolioDetalle> folioDetalles);
    Task<FolioDetalle> ObtenerFolioAsync(int folio, string serie);
    #endregion

    #region Configuraciones
    Task<Setting> ObtenerConfiguracionAsync(string name);
    Task GuardarConfiguracionAsync(Setting setting);
    Task ActualizarConfiguracionAsync(Setting info, dynamic data);
    #endregion

    #region Permisos
    IQueryable<SocioPermisoModel> ObtenerSocioPermisoAsync();
    IQueryable<Permiso> ObtenerPermisos();
    Task<Permiso> ObtenerPermisoAsync(int permisoId);
    Task GuardarPermisoAsync(Permiso info);
    Task ActualizarPermisoAsync(Permiso info);
    IQueryable<Permiso> ObtenerPermisosSinAsignar();
    IQueryable<Permiso> ObtenerPermisosAsignadosPorSocio(int socioId);
    IQueryable<PermisoSocioCamionModel> ObtenerPermisoSocioCamion();
    Task GuardarPermisosAsignadosASocioAsync(int socioId, int[] permisos, string token, int authId);
    Task<Socio> GetPartner(int permisoId);
    #endregion

    #region Cajas
    Task GuardarCajasAsync(List<Caja> cajas);
    Task GuardarCajaAsync(Caja info);
    Task ActualizarCajasAsync(List<Caja> cajas);
    #endregion

    #region Viajes 
    IQueryable<DashboardMensual> DashboardViajesMensual();
    Task GuardarContrareciboAsync(ContrareciboViaje entity);
    Task CancelarContrareciboViajeAsync(int contrareciboId, MotivoCancelacionModel motivo, string token);
    IQueryable<BuscarContrareciboModel> BuscarContrarecibos();
    IQueryable<BuscarContrarecibo2Model> BuscarContrarecibos2();
    Task GuardarOdtAsync(OrdenTrabajo entity);
    IQueryable<OrdenTrabajoModel> ObtenerOrdenesTrabajo();
    Task<OrdenTrabajo> ObtenerOrdenTrabajoAsync(int id);
    IQueryable<ObtenerConciliacionViajeModel> ObtenerConciliacionViaje();
    #endregion

    #region Comprobantes
    IQueryable<BuscarComprobanteModel> BuscarComprobantes();
    IQueryable<BuscarComprobanteModel> BuscarComprobantesSinViaje();
    IQueryable<PagosComprobanteModel> ObtenerComprobantesPagosDetalle();
    IQueryable<ComprobanteViajeModel> ObtenerComprobanteViaje(string uuid);

    #endregion

    #region Camiones
    IQueryable<Camion> ObtenerCamiones();
    Task<Camion> ObtenerCamionAsync(int id);
    Task GuardarCamionAsync(Camion info);
    Task ActualizarCamionAsync(Camion info);
    IQueryable<Camion> ObtenerCamionesSinAsignar();
    IQueryable<Camion> ObtenerCamionesAsignados(int id);
    Task<Camion> ObtenerDatosCamionAsync(Camion camion);
    Task AsignarCamionesASocio(int socioId, SaveTruck[] camiones);
    #endregion

    #region Bancos
    IQueryable<Banco> ObtenerBancos();
    Task<Banco> ObtenerBancoAsync(int id);
    Task GuardarBancoAsync(Banco info);
    Task ActualizarBancoAsync(Banco info);
    #endregion

    #region Liquidaciones
    Task CancelarLiquidacionAsync(LiquidacionCancelada entity);
    IQueryable<ObtenerPagoComprobanteModel> ObtenerPagosComprobantes();
    IQueryable<ObtenerParticipacionViajeModel> ObtenerParticipacionViajes();
    IQueryable<ObtenerLiquidacionPorGenerarModel> ObtenerLiquidacionesPorGenerar(int? clienteId, int? socioId, int? fechaPagoId);
    Task RegistrarLiquidacionesAsync(List<Liquidacion> liquidaciones);
    Task<Liquidacion> ObtenerLiquidacionPorId(int id);
    IQueryable<BuscarLiquidacionModel> BuscarLiquidaciones();
    IQueryable<FnProcesoLiquidacionModel> FnProcesoLiquidacion(int psocioid, int pclienteid, Guid puuid);
    IQueryable<ViajesPorLiquidarModel> ObtenerViajesPorLiquidar();

    #endregion

    #region FE Catalogs
    IQueryable<CodeNameItem> ObtenerCatalogoFE(string code, string name, string type, string stype, string ver);
    Task<ContrareciboViaje> ObtenerContrarecibo(int id);
    #endregion

    #region Importador
    IQueryable<ImportadorCuota> ObtenerCuotasImportadas();
    #endregion

    #region Notas de Credito
    Task EliminarViajesPorNC(int notaCreditoId);
    #endregion

    #region Funciones
    IQueryable<ComprobanteConfigModel> FEComprobantesConfig(Guid uuid);
    #endregion

    #region Monitor de Cancelacion
    Task<PaginatedResponse<ObtenerMonitorCancelacion>> FnObtenerMonitorCancelacion(PaginatedRequest request);
    IQueryable<ObtenerMonitorCancelacionDetalle> FnObtenerMonitorCancelacionDetalle(Guid puuid);
    #endregion
}
