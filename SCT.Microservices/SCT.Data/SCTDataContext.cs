using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Data;
using SCT.Common.Models.Operations;
using SCT.Common.Models.Pagination;
using SCT.Common.Models.TableFunctions;

namespace SCT.Data;

public class SCTDataContext : DbContext
{
    private readonly IConfiguration config;

    public SCTDataContext(IConfiguration _config)
    {
        config = _config;
        ChangeTracker.AutoDetectChangesEnabled = false;
    }

    #region Properties Tables
    #region Security
    public DbSet<User> Users { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Pass> Passs { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Authorization> Authorizations { get; set; }
    public DbSet<Rol> Roles { get; set; }
    public DbSet<Access> Accesses { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<Logger> Loggers { get; set; }
    #endregion

    #region Generales
    public DbSet<Setting> Settings { get; set; }
    public DbSet<DimensionFecha> DimensionFechas { get; set; }
    public DbSet<Caja> Cajas { get; set; }
    public DbSet<Folio> Folios { get; set; }
    public DbSet<FolioDetalle> FoliosDetalle { get; set; }
    #endregion

    #region Catalogos
    public DbSet<Camion> Camiones { get; set; }
    public DbSet<Banco> Bancos { get; set; }
    public DbSet<Socio> Socios { get; set; }
    public DbSet<Permiso> Permisos { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<UserRol> UsersRoles { get; set; }
    public DbSet<UserRoute> UsersRoutes { get; set; }
    public DbSet<RouteRol> RoutesRoles { get; set; }
    public DbSet<AccessRol> AccessesRoles { get; set; }
    public DbSet<SocioTarea> SociosTareas { get; set; }
    public DbSet<SocioCamion> SociosCamiones { get; set; }
    public DbSet<SocioPermiso> SociosPermisos { get; set; }
    public DbSet<PermisoCamion> PermisosCamiones { get; set; }
    public DbSet<SocioPermisoEliminado> SociosPermisosEliminados { get; set; }
    #endregion

    #region Cuotas
    public DbSet<Cuota> Cuotas { get; set; }
    public DbSet<CuotaCancelada> CuotasCanceladas { get; set; }
    public DbSet<CuotaPagada> CuotasPagadas { get; set; }
    public DbSet<CuotaPagadaCancelada> CuotasPagadasCanceladas { get; set; }
    public DbSet<CuotaRevision> CuotasRevision { get; set; }
    #endregion

    #region Comprobantes
    public DbSet<FECatalog> FECatalogs { get; set; }
    public DbSet<Comprobante> Comprobantes { get; set; }
    public DbSet<ComprobanteImpuesto> ComprobantesImpuesto { get; set; }
    public DbSet<ComprobanteCuota> ComprobantesCuota { get; set; }
    public DbSet<ComprobanteViaje> ComprobantesViaje { get; set; }
    public DbSet<ComprobantePago> ComprobantesPago { get; set; }
    public DbSet<ComprobanteCancelado> ComprobantesCancelados { get; set; }
    public DbSet<ComprobanteNotaCredito> ComprobantesNotaCredito { get; set; }
    public DbSet<MonitorCancelacion> MonitorCancelaciones { get; set; }
    public DbSet<MonitorCancelacionDetalle> MonitorCancelacionesDetalle { get; set; }
    #endregion

    #region Viajes
    public DbSet<ContrareciboViaje> ContrarecibosViaje { get; set; }
    public DbSet<ContrareciboViajeCancelado> ContrarecibosViajeCancelados { get; set; }
    public DbSet<ContrareciboViajeDetalle> ContrarecibosViajeDetalle { get; set; }
    public DbSet<ContrareciboViajeImpuesto> ContrarecibosViajeImpuesto { get; set; }
    public DbSet<OrdenTrabajo> OrdenesTrabajo { get; set; }
    public DbSet<OrdenTrabajoDetalle> OrdenesTrabajoDetalle { get; set; }
    public DbSet<OrdenTrabajoImpuesto> OrdenesTrabajoImpuestos { get; set; }
    #endregion

    #region Liquidaciones
    public DbSet<Liquidacion> Liquidaciones { get; set; }
    public DbSet<LiquidacionDatos> LiquidacionesDatos { get; set; }
    public DbSet<LiquidacionComprobante> LiquidacionesComprobantes { get; set; }
    public DbSet<LiquidacionDeduccion> LiquidacionesDeducciones { get; set; }
    public DbSet<LiquidacionImpuesto> LiquidacionesImpuestos { get; set; }
    public DbSet<LiquidacionPoliza> LiquidacionesPolizas { get; set; }
    public DbSet<LiquidacionPagada> LiquidacionesPagadas { get; set; }
    public DbSet<ComprobanteLiquidacion> ComprobantesLiquidaciones { get; set; }

    public DbSet<LiquidacionCancelada> LiquidacionesCancelaciones { get; set; }
    public DbSet<LiquidacionComprobanteDetalle> LiquidacionesComprobantesDetalle { get; set; }
    #endregion

    #region Importador
    public DbSet<ImportadorCuota> ImportadorCuotas { get; set; }
    #endregion

    #region Notas de Credito

    public DbSet<NotaCredito> NotasCredito { get; set; }
    public DbSet<NotaCreditoDetalle> NotasCreditoDetalle { get; set; }
    public DbSet<RelacionViajesNotasCredito> RelacionViajesNotasCredito { get; set; }

    #endregion

    #endregion

    #region Functions
    public IQueryable<CuotaPagada> VistaCuotasPagadas() => FromExpression(() => VistaCuotasPagadas());
    public IQueryable<CuotaOrdinariaActivaModel> ObtenerCuotasCastigoActivas(int p_fecha_id) => FromExpression(() => ObtenerCuotasCastigoActivas(p_fecha_id));
    public IQueryable<CuotaNoPagadaModel> ObtenerCuotasNoPagadas() => FromExpression(() => ObtenerCuotasNoPagadas());
    public IQueryable<CajaPaginated> ObtenerCajas() => FromExpression(() => ObtenerCajas());
    public IQueryable<CuotaPagadaModel> ObtenerCuotasPagadas() => FromExpression(() => ObtenerCuotasPagadas());
    public IQueryable<CuotaCanceladaModel> ObtenerCuotasCanceladas() => FromExpression(() => ObtenerCuotasCanceladas());
    public IQueryable<ComprobanteModel> ObtenerComprobantes() => FromExpression(() => ObtenerComprobantes());
    public IQueryable<ComprobanteNewModel> ObtenerComprobantesNew() => FromExpression(() => ObtenerComprobantesNew());
    public IQueryable<ViajePaginated> ObtenerViajes() => FromExpression(() => ObtenerViajes());
    public IQueryable<ComprobantesPorte> ObtenerComprobantesPorte() => FromExpression(() => ObtenerComprobantesPorte());
    public IQueryable<ViajeODTPaginated> ObtenerViajesODT() => FromExpression(() => ObtenerViajesODT());
    public IQueryable<ComprobanteCuotaDetalleModel> ObtenerComprobantesCuotaDetalle() => FromExpression(() => ObtenerComprobantesCuotaDetalle());
    public IQueryable<ComprobanteViajeDetalleModel> ObtenerComprobantesViajeDetalle() => FromExpression(() => ObtenerComprobantesViajeDetalle());
    public IQueryable<ComprobanteViajeModel> ObtenerComprobanteViaje(string puuid) => FromExpression(() => ObtenerComprobanteViaje(puuid));
    public IQueryable<CuotaOrdinariaActivaModel> ObtenerCuotasOrdinariasActivas(int p_fecha_id) => FromExpression(() => ObtenerCuotasOrdinariasActivas(p_fecha_id));
    public IQueryable<CuotaOrdinariaCanceladaModel> ObtenerCuotasOrdinariasCanceladas(int p_fecha_id) => FromExpression(() => ObtenerCuotasOrdinariasCanceladas(p_fecha_id));
    public IQueryable<CuotaOrdinariaPagadaModel> ObtenerCuotasOrdinariasPagadas(int p_fecha_id) => FromExpression(() => ObtenerCuotasOrdinariasPagadas(p_fecha_id));
    public IQueryable<CuotaOtraActivaModel> ObtenerCuotasOtrasActivas(int p_fecha_id) => FromExpression(() => ObtenerCuotasOtrasActivas(p_fecha_id));
    public IQueryable<CuotaPorPagarModel> ObtenerCuotasPorPagar() => FromExpression(() => ObtenerCuotasPorPagar());
    public IQueryable<CuotaPagadaDetalleModel> ObtenerCuotasPagadasDetalle() => FromExpression(() => ObtenerCuotasPagadasDetalle());
    public IQueryable<CuotaPagadaDetalleSinComprobanteModel> ObtenerCuotasPagadasDetalleSinComprobantes() => FromExpression(() => ObtenerCuotasPagadasDetalleSinComprobantes());
    public IQueryable<CuotaCanceladaDetalleModel> ObtenerCuotasCanceladasDetalle() => FromExpression(() => ObtenerCuotasCanceladasDetalle());
    public IQueryable<CuotaVencidaModel> ObtenerCuotasVencidas(int p_fecha_id, int p_dia) => FromExpression(() => ObtenerCuotasVencidas(p_fecha_id, p_dia));
    public IQueryable<PermisoSinCuotaOrdinariaModel> ObtenerPermisosSinCuotaOrdinaria(int p_fecha_id) => FromExpression(() => ObtenerPermisosSinCuotaOrdinaria(p_fecha_id));
    public IQueryable<SocioPermisoModel> ObtenerSociosPermisos() => FromExpression(() => ObtenerSociosPermisos());
    public IQueryable<CamionSocioModel> ObtenerSociosCamiones() => FromExpression(() => ObtenerSociosCamiones());
    public IQueryable<DashboardMensual> DashboardCuotasMensual() => FromExpression(() => DashboardCuotasMensual());
    public IQueryable<DashboardMensual> DashboardViajesMensual() => FromExpression(() => DashboardViajesMensual());
    public IQueryable<BuscarContrareciboModel> BuscarContrarecibos() => FromExpression(() => BuscarContrarecibos());
    public IQueryable<BuscarContrarecibo2Model> BuscarContrarecibos2() => FromExpression(() => BuscarContrarecibos2());
    public IQueryable<OrdenTrabajoModel> ObtenerOrdenesTrabajo() => FromExpression(() => ObtenerOrdenesTrabajo());
    public IQueryable<BuscarComprobanteModel> BuscarComprobantes() => FromExpression(() => BuscarComprobantes());
    public IQueryable<PermisoSocioCamionModel> ObtenerPermisoSocioCamion() => FromExpression(() => ObtenerPermisoSocioCamion());
    public IQueryable<ContrareciboPaginated> ObtenerContrarecibosPaginated() => FromExpression(() => ObtenerContrarecibosPaginated());
    public IQueryable<ContrareciboDetallePaginated> ObtenerContrarecibosDetallePaginated() => FromExpression(() => ObtenerContrarecibosDetallePaginated());
    public IQueryable<PagosComprobanteModel> ObtenerComprobantesPagosDetalle() => FromExpression(() => ObtenerComprobantesPagosDetalle());
    public IQueryable<CodeNameItem> ObtenerFECatalog(string pcode, string pname, string ptype, string pstype, string pver) => FromExpression(() => ObtenerFECatalog(pcode, pname, ptype, pstype, pver));
    public IQueryable<ObtenerConciliacionViajeModel> ObtenerConciliacionViajes() => FromExpression(() => ObtenerConciliacionViajes());
    public IQueryable<FnReporteCuotaNoPagadaModel> FnReporteCuotasNoPagadas() => FromExpression(() => FnReporteCuotasNoPagadas());
    public IQueryable<FnReporteSocioDeudor> FnReporteSociosDeudores(int? p_socio_id, DateTime? p_fecha_desde, DateTime? p_fecha_hasta) => FromExpression(() => FnReporteSociosDeudores(p_socio_id, p_fecha_desde, p_fecha_hasta));
    public IQueryable<FnProcesoLiquidacionModel> FnProcesoLiquidacion(int psocioid, int pclienteid, Guid puuid) => FromExpression(() => FnProcesoLiquidacion(psocioid, pclienteid, puuid));
    public IQueryable<ObtenerMonitorCancelacion> FnObtenerMonitorCancelacion() => FromExpression(() => FnObtenerMonitorCancelacion());
    public IQueryable<ObtenerMonitorCancelacionDetalle> FnObtenerMonitorCancelacionDetalle(Guid puuid) => FromExpression(() => FnObtenerMonitorCancelacionDetalle(puuid));

    #region Liquidaciones
    public IQueryable<LiquidacionPaginated> ObtenerPaginadoLiquidaciones() => FromExpression(() => ObtenerPaginadoLiquidaciones());
    public IQueryable<ObtenerLiquidacionPorGenerarModel> ObtenerLiquidacionesPorGenerar(int? p_cliente_id, int? p_socio_id, int? p_fecha_pago_id) => FromExpression(() => ObtenerLiquidacionesPorGenerar(p_cliente_id, p_socio_id, p_fecha_pago_id));
    public IQueryable<ObtenerPagoComprobanteModel> ObtenerPagosComprobantes() => FromExpression(() => ObtenerPagosComprobantes());
    public IQueryable<ObtenerParticipacionViajeModel> ObtenerParticipacionViajes() => FromExpression(() => ObtenerParticipacionViajes());
    public IQueryable<BuscarLiquidacionModel> BuscarLiquidaciones() => FromExpression(() => BuscarLiquidaciones());
    #endregion

    #region Comprobantes
    public IQueryable<ComprobanteConfigModel> FnComprobantesConfig(Guid p_uuid) => FromExpression(() => FnComprobantesConfig(p_uuid));
    #endregion

    #endregion

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connStr = config.GetSCTConnectionString();
        optionsBuilder.UseNpgsql(connStr).UseSnakeCaseNamingConvention().EnableSensitiveDataLogging();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region Funciones Tipo Tabla
        {
            modelBuilder.Entity<BuscarComprobanteModel>().HasNoKey();
            modelBuilder.Entity<BuscarContrarecibo2Model>().HasNoKey();
            modelBuilder.Entity<OrdenTrabajoModel>().HasNoKey();
            modelBuilder.Entity<BuscarContrareciboModel>().HasNoKey();
            modelBuilder.Entity<DashboardMensual>().HasNoKey();
            modelBuilder.Entity<CamionSocioModel>().HasNoKey();
            modelBuilder.Entity<SocioPermisoModel>().HasNoKey();
            modelBuilder.Entity<PermisoSinCuotaOrdinariaModel>().HasNoKey();
            modelBuilder.Entity<CuotaVencidaModel>().HasNoKey();
            modelBuilder.Entity<CuotaCanceladaDetalleModel>().HasNoKey();
            modelBuilder.Entity<CuotaPagadaDetalleSinComprobanteModel>().HasNoKey();
            modelBuilder.Entity<CuotaPagadaDetalleModel>().HasNoKey();
            modelBuilder.Entity<CuotaPorPagarModel>().HasNoKey();
            modelBuilder.Entity<CuotaOtraActivaModel>().HasNoKey();
            modelBuilder.Entity<CuotaOrdinariaPagadaModel>().HasNoKey();
            modelBuilder.Entity<CuotaOrdinariaCanceladaModel>().HasNoKey();
            modelBuilder.Entity<CuotaOrdinariaActivaModel>().HasNoKey();
            modelBuilder.Entity<ComprobanteViajeDetalleModel>().HasNoKey();

            modelBuilder.Entity<ComprobanteViajeModel>().HasNoKey();
            modelBuilder.Entity<ComprobanteViajeModel>().Ignore(e => e.CamionId);
            modelBuilder.Entity<ComprobanteViajeModel>().Ignore(e => e.SocioId);

            modelBuilder.Entity<ComprobanteCuotaDetalleModel>().HasNoKey();
            modelBuilder.Entity<ViajeODTPaginated>().HasNoKey();
            modelBuilder.Entity<ViajePaginated>().HasNoKey();
            modelBuilder.Entity<ComprobanteModel>().HasNoKey();
            modelBuilder.Entity<ComprobanteNewModel>().HasNoKey();
            modelBuilder.Entity<CuotaCanceladaModel>().HasNoKey();
            modelBuilder.Entity<CuotaPagadaModel>().HasNoKey();
            modelBuilder.Entity<CuotaNoPagadaModel>().HasNoKey();
            modelBuilder.Entity<VistaCuotaPagadaModel>().HasNoKey();
            modelBuilder.Entity<PermisoSocioCamionModel>().HasNoKey();
            modelBuilder.Entity<ContrareciboPaginated>().HasNoKey();
            modelBuilder.Entity<ContrareciboDetallePaginated>().HasNoKey();
            modelBuilder.Entity<PagosComprobanteModel>().HasNoKey();
            modelBuilder.Entity<CajaPaginated>().HasNoKey();
            modelBuilder.Entity<CodeNameItem>().HasNoKey();
            modelBuilder.Entity<ObtenerConciliacionViajeModel>().HasNoKey();
            modelBuilder.Entity<FnReporteCuotaNoPagadaModel>().HasNoKey();
            {
                var fnReporteSocioDeudor = modelBuilder.Entity<FnReporteSocioDeudor>();
                fnReporteSocioDeudor.HasNoKey();
            }
            modelBuilder.Entity<FnProcesoLiquidacionModel>().HasNoKey();
            modelBuilder.Entity<ComprobantesPorte>().HasNoKey();

            #region Liquidaciones
            modelBuilder.Entity<LiquidacionPaginated>().HasNoKey();
            var etb = modelBuilder.Entity<ObtenerLiquidacionPorGenerarModel>();
            etb.HasNoKey();
            modelBuilder.Entity<ObtenerPagoComprobanteModel>().HasNoKey();
            modelBuilder.Entity<ObtenerParticipacionViajeModel>().HasNoKey();
            modelBuilder.Entity<BuscarLiquidacionModel>().HasNoKey();

            {
                var t = modelBuilder.Entity<LiquidacionCalculoMalla>().HasNoKey();
                //t.Ignore(p => p.nota_id);
                t.Ignore(p => p.nc);
                t.Ignore(p => p.t_pagos_nc);
                t.Ignore(p => p.t_pago_calc);
                t.Ignore(p => p.t_pago_real);
            }
            #endregion

            #region Comprobantes
            modelBuilder.Entity<ComprobanteConfigModel>().HasNoKey();
            #endregion

            #region Monitor
            modelBuilder.Entity<ObtenerMonitorCancelacion>().HasNoKey();
            modelBuilder.Entity<ObtenerMonitorCancelacionDetalle>().HasNoKey();
            #endregion

        }

        {
            #region Funciones
            modelBuilder.HasDbFunction(typeof(SessionData).GetMethod("Close", new Type[2] { typeof(int), typeof(string) })).HasName("fn_close_sessions");
            modelBuilder.HasDbFunction(typeof(SessionData).GetMethod("Expire", Type.EmptyTypes)).HasName("fn_expire_sessions");
            modelBuilder.HasDbFunction(typeof(UsersData).GetMethod("HasAccess", new Type[2] { typeof(int), typeof(int) })).HasName("fn_user_has_access");
            modelBuilder.HasDbFunction(typeof(UsersData).GetMethod("HasRoute", new Type[2] { typeof(int), typeof(int) })).HasName("fn_user_has_route");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("VistaCuotasPagadas", Type.EmptyTypes)).HasName("fn_vista_cuotas_pagadas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasCastigoActivas", new Type[1] { typeof(int) })).HasName("fn_obtener_cuotas_castigo_activas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasNoPagadas", Type.EmptyTypes)).HasName("fn_obtener_cuotas_no_pagadas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasPagadas", Type.EmptyTypes)).HasName("fn_obtener_cuotas_pagadas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasCanceladas", Type.EmptyTypes)).HasName("fn_obtener_cuotas_canceladas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerComprobantes", Type.EmptyTypes)).HasName("fn_obtener_comprobantes");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerComprobantesNew", Type.EmptyTypes)).HasName("fn_new_comprobantes");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerViajes", Type.EmptyTypes)).HasName("fn_obtener_viajes_paginated");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerViajesODT", Type.EmptyTypes)).HasName("fn_obtener_viajes_paginated_odt");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerComprobantesCuotaDetalle", Type.EmptyTypes)).HasName("fn_obtener_comprobantes_cuota_detalle");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerComprobantesViajeDetalle", Type.EmptyTypes)).HasName("fn_obtener_comprobantes_viaje_detalle");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerComprobantesPorte", Type.EmptyTypes)).HasName("fn_obtener_comprobantes_porte");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerComprobanteViaje", new Type[1] { typeof(string) })).HasName("fn_comprobantes_viaje");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasOrdinariasActivas", new Type[1] { typeof(int) })).HasName("fn_obtener_cuotas_ordinarias_activas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasOrdinariasCanceladas", new Type[1] { typeof(int) })).HasName("fn_obtener_cuotas_ordinarias_canceladas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasOrdinariasPagadas", new Type[1] { typeof(int) })).HasName("fn_obtener_cuotas_ordinarias_pagadas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasOtrasActivas", new Type[1] { typeof(int) })).HasName("fn_obtener_cuotas_otras_activas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasPorPagar", Type.EmptyTypes)).HasName("fn_obtener_cuotas_por_pagar");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasPagadasDetalle", Type.EmptyTypes)).HasName("fn_obtener_cuotas_pagadas_detalle");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasPagadasDetalleSinComprobantes", Type.EmptyTypes)).HasName("fn_obtener_cuotas_pagadas_detalle_sin_comprobantes");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasCanceladasDetalle", Type.EmptyTypes)).HasName("fn_obtener_cuotas_canceladas_detalle");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCuotasVencidas", new Type[2] { typeof(int), typeof(int) })).HasName("fn_obtener_cuotas_vencidas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerPermisosSinCuotaOrdinaria", new Type[1] { typeof(int) })).HasName("fn_obtener_permisos_sin_cuota_ordinaria");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerSociosPermisos", Type.EmptyTypes)).HasName("fn_obtener_socios_permisos");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerSociosCamiones", Type.EmptyTypes)).HasName("fn_obtener_camiones_socios");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerPermisoSocioCamion", Type.EmptyTypes)).HasName("fn_obtener_permiso_socio_camion");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("DashboardCuotasMensual", Type.EmptyTypes)).HasName("fn_dashboard_cuotas_mensuales");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("DashboardViajesMensual", Type.EmptyTypes)).HasName("fn_dashboard_viajes_mensuales");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("BuscarContrarecibos", Type.EmptyTypes)).HasName("fn_buscar_contrarecibos");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("BuscarContrarecibos2", Type.EmptyTypes)).HasName("fn_buscar_contrarecibos_v2");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerOrdenesTrabajo", Type.EmptyTypes)).HasName("fn_obtener_ordenes_trabajo");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("BuscarComprobantes", Type.EmptyTypes)).HasName("fn_buscar_comprobantes");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerContrarecibosPaginated", Type.EmptyTypes)).HasName("fn_obtener_contrarecibos_paginated");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerContrarecibosDetallePaginated", Type.EmptyTypes)).HasName("fn_obtener_contrarecibos_detalle_paginated");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerComprobantesPagosDetalle", Type.EmptyTypes)).HasName("fn_obtener_comprobantes_pagos_detalle");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerCajas", Type.EmptyTypes)).HasName("fn_obtener_cajas_paginated");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerFECatalog", new Type[5] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(string) })).HasName("fn_obtener_fecatalog");

            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerConciliacionViajes", Type.EmptyTypes)).HasName("fn_obtener_conciliacion_viajes");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("FnReporteCuotasNoPagadas", Type.EmptyTypes)).HasName("fn_reporte_cuotas_no_pagadas");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("FnReporteSociosDeudores", new Type[3] { typeof(int), typeof(Nullable<DateTime>), typeof(Nullable<DateTime>) })).HasName("fn_reporte_socios_deudores");

            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("FnProcesoLiquidacion", new Type[3] { typeof(int), typeof(int), typeof(Guid) })).HasName("fn_proceso_liquidacion");
            #endregion

            #region Liquidaciones
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerPaginadoLiquidaciones", Type.EmptyTypes)).HasName("fn_obtener_paginado_liquidaciones");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerLiquidacionesPorGenerar", new Type[3] { typeof(int?), typeof(int?), typeof(int?) })).HasName("fn_obtener_liquidaciones_por_generar");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerParticipacionViajes", Type.EmptyTypes)).HasName("fn_obtener_participacion_viajes");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("ObtenerPagosComprobantes", Type.EmptyTypes)).HasName("fn_obtener_pagos_comprobantes");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("BuscarLiquidaciones", Type.EmptyTypes)).HasName("fn_buscar_liquidaciones");
            #endregion

            #region Comprobantes
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("FnComprobantesConfig", new Type[1] { typeof(Guid) })).HasName("fn_comprobantes_config");
            #endregion

            #region Monitor
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("FnObtenerMonitorCancelacion", Type.EmptyTypes)).HasName("fn_obtener_monitor_cancelado");
            modelBuilder.HasDbFunction(typeof(SCTDataContext).GetMethod("FnObtenerMonitorCancelacionDetalle", new Type[1] { typeof(Guid) })).HasName("fn_obtener_monitor_cancelado");
            #endregion
        }
        #endregion

        #region Tablas del sistema
        {
            EntityTypeBuilder<User> t = modelBuilder.Entity<User>().ToTable("users");
            t.HasKey(e => e.UserId);
            t.HasIndex(e => e.Email).IsUnique();
            t.Property(e => e.Email).HasMaxLength(256).IsRequired();
            t.Property(e => e.Status).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.SuspendedOn);
            t.Property(e => e.LastLogin);
        }

        {
            EntityTypeBuilder<Pass> t = modelBuilder.Entity<Pass>().ToTable("passs");
            t.HasKey(e => e.Id);
            t.HasIndex(e => e.UserId).IsUnique();
            t.Property(e => e.UserId).IsRequired();
            t.Property(e => e.Password).HasColumnName("pass").HasMaxLength(1024)
                .IsRequired();
            t.Property(e => e.Iv).HasMaxLength(256).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.LastUpdate);
            t.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId);
        }

        {
            EntityTypeBuilder<Session> t = modelBuilder.Entity<Session>().ToTable("sessions");
            t.HasKey(e => e.Id);
            t.HasIndex(e => e.Token).IsUnique();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.FromToken).HasMaxLength(512);
            t.Property(e => e.UserId).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.ExpirateOn).IsRequired();
            t.Property(e => e.Status).IsRequired();
            t.Property(e => e.FinishedOn);
            t.Property(e => e.FinishedAs);
            t.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId);
            t.HasOne(e => e.PreviosSession).WithOne().HasPrincipalKey<Session>(e => e.Token).HasForeignKey<Session>(e => e.FromToken);
        }

        {
            EntityTypeBuilder<Route> t = modelBuilder.Entity<Route>().ToTable("routes");
            t.HasKey(e => e.RouteId);
            t.HasIndex(e => e.Path).IsUnique();
            t.Property(e => e.Path).HasMaxLength(256).IsRequired();
            t.Property(e => e.Category).HasMaxLength(64).IsRequired();
            t.Property(e => e.Action).HasMaxLength(64).IsRequired();
            t.Property(e => e.Description).HasMaxLength(512).IsRequired();
        }

        {
            EntityTypeBuilder<Rol> t = modelBuilder.Entity<Rol>().ToTable("roles");
            t.HasKey(e => e.RolId);
            t.HasIndex(e => e.Name).IsUnique();
            t.Property(e => e.Name).HasMaxLength(256).IsRequired();
            t.Property(e => e.Description).HasMaxLength(512).IsRequired();
        }

        {
            EntityTypeBuilder<Access> t = modelBuilder.Entity<Access>().ToTable("accesses");
            t.HasKey(e => e.AccessId);
            t.HasIndex(e => e.Name).IsUnique();
            t.Property(e => e.Name).HasMaxLength(256).IsRequired();
            t.Property(e => e.Description).HasMaxLength(512).IsRequired();
        }

        {
            EntityTypeBuilder<UserRoute> t = modelBuilder.Entity<UserRoute>().ToTable("routes_user");
            t.HasKey((UserRoute ur) => new { ur.RouteId, ur.UserId });
            t.HasOne(e => e.User).WithMany(e => e.UsersRoutes).HasForeignKey(e => e.UserId)
                .HasConstraintName("routes_user_user_id_foreign");
            t.HasOne(e => e.Route).WithMany(e => e.UsersRoutes).HasForeignKey(e => e.RouteId)
                .HasConstraintName("routes_user_route_id_foreign");
        }

        {
            EntityTypeBuilder<RouteRol> t = modelBuilder.Entity<RouteRol>().ToTable("routes_rol");
            t.HasKey((RouteRol ur) => new { ur.RouteId, ur.RolId });
            t.HasOne(e => e.Rol).WithMany(e => e.RoutesRoles).HasForeignKey(e => e.RolId)
                .HasConstraintName("routes_rol_rol_id_foreign");
            t.HasOne(e => e.Route).WithMany(e => e.RoutesRoles).HasForeignKey(e => e.RouteId)
                .HasConstraintName("routes_rol_route_id_foreign");
        }

        {
            EntityTypeBuilder<UserRol> t = modelBuilder.Entity<UserRol>().ToTable("roles_user");
            t.HasKey((UserRol ur) => new { ur.RolId, ur.UserId });
            t.HasOne(e => e.User).WithMany(e => e.UsersRoles).HasForeignKey(e => e.UserId)
                .HasConstraintName("roles_user_user_id_foreign");
            t.HasOne(e => e.Rol).WithMany(e => e.UsersRoles).HasForeignKey(e => e.RolId)
                .HasConstraintName("roles_user_rol_id_foreign");
        }

        {
            EntityTypeBuilder<AccessUser> t = modelBuilder.Entity<AccessUser>().ToTable("accesses_user");
            t.HasKey((AccessUser ur) => new { ur.AccessId, ur.UserId });
            t.HasOne(e => e.User).WithMany(e => e.AccessesUsers).HasForeignKey(e => e.UserId)
                .HasConstraintName("accesses_user_user_id_foreign");
            t.HasOne(e => e.Access).WithMany(e => e.AccessesUsers).HasForeignKey(e => e.AccessId)
                .HasConstraintName("accesses_user_access_id_foreign");
        }

        {
            EntityTypeBuilder<AccessRol> t = modelBuilder.Entity<AccessRol>().ToTable("accesses_rol");
            t.HasKey((AccessRol ur) => new { ur.AccessId, ur.RolId });
            t.HasOne(e => e.Rol).WithMany(e => e.AccessesRoles).HasForeignKey(e => e.RolId)
                .HasConstraintName("accesses_rol_rol_id_foreign");
            t.HasOne(e => e.Access).WithMany(e => e.AccessesRoles).HasForeignKey(e => e.AccessId)
                .HasConstraintName("accesses_rol_access_id_foreign");
        }

        {
            EntityTypeBuilder<Authorization> t = modelBuilder.Entity<Authorization>().ToTable("authorizations");
            t.HasKey(e => e.AuthorizationId);
            t.Property(e => e.AuthorizationType).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.ExpirateOn).IsRequired();
            t.Property(e => e.Status).IsRequired();

            t.Property(e => e.Token).HasMaxLength(512);
            t.HasIndex(e => e.Token, "authorizations_token_unique").IsUnique();
            t.Property(e => e.AuthorizatorId);
            t.Property(e => e.AuthorizatedOn);

            t.Property(e => e.UserToken).HasMaxLength(512);
            t.Property(e => e.RouteId);
            t.Property(e => e.Message).HasMaxLength(2048);
            t.Property(e => e.UsedOn);

            t.HasOne(e => e.Authorizator).WithMany().HasForeignKey(e => e.AuthorizatorId);
            t.HasOne(e => e.Route).WithMany().HasForeignKey(e => e.RouteId);
        }

        {
            EntityTypeBuilder<Employee> t = modelBuilder.Entity<Employee>().ToTable("employees");
            t.HasKey(e => e.EmployeeId);
            t.HasIndex(e => e.UserId).IsUnique();
            t.Property(e => e.UserId).IsRequired();
            t.Property(e => e.Firstname).HasMaxLength(256).IsRequired();
            t.Property(e => e.LastnameF).HasMaxLength(256).IsRequired();
            t.Property(e => e.LastnameM).HasMaxLength(256).IsRequired();
            t.Property(e => e.Phone).HasMaxLength(10).IsRequired();
            t.Property(e => e.Mobile).HasMaxLength(10).IsRequired();
            t.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId);
        }

        {
            EntityTypeBuilder<Setting> t = modelBuilder.Entity<Setting>().ToTable("settings");
            t.HasKey(e => e.SettingId);
            t.HasIndex(e => e.Name).IsUnique();
            t.Property(e => e.Name).HasMaxLength(64).IsRequired();
            t.Property(e => e.Data).HasColumnType("json").IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.LastUpdate);
            t.Property(e => e.TokenCreate).HasMaxLength(512).IsRequired();
            t.Property(e => e.LastTokenUpdate).HasMaxLength(512);
            t.HasOne(e => e.Creator).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.TokenCreate);
            t.HasOne(e => e.LastUpdater).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.LastTokenUpdate);
        }

        {
            EntityTypeBuilder<Logger> t = modelBuilder.Entity<Logger>().ToTable("logger");
            t.HasKey(e => e.LoggerId);
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.LoggedOn).IsRequired();
            t.Property(e => e.RouteId).IsRequired();
            t.Property(e => e.Result).HasColumnType("json").IsRequired();
            t.HasOne(e => e.Route).WithMany().HasForeignKey(e => e.RouteId);
        }

        {
            EntityTypeBuilder<Folio> t = modelBuilder.Entity<Folio>().ToTable("folios");
            t.HasKey(e => e.Serie);
            t.Property(e => e.Actual).IsRequired();
            t.Property(e => e.Siguiente).IsRequired();
            t.Property(e => e.Descripcion).HasMaxLength(512).IsRequired();
        }

        {
            EntityTypeBuilder<FolioDetalle> t = modelBuilder.Entity<FolioDetalle>().ToTable("folios_detalle");
            t.HasKey(e => new { e.Serie, e.Folio });
            t.Property(e => e.Descripcion).HasMaxLength(512).IsRequired();
            t.Property(e => e.Notas).HasMaxLength(512).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }
        #endregion

        #region Tablas para Catalogos
        {
            EntityTypeBuilder<Permiso> t = modelBuilder.Entity<Permiso>().ToTable("permisos");
            t.HasKey(e => e.PermisoId);
            t.HasIndex(e => e.Numero).IsUnique();
            t.Property(e => e.Numero).HasMaxLength(16).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.SuspendedOn);
            t.Property(e => e.TokenCreate).HasMaxLength(512).IsRequired();
            t.Property(e => e.LastTokenUpdate).HasMaxLength(512);
            t.HasOne(e => e.Creator).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.TokenCreate);
            t.HasOne(e => e.LastUpdater).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.LastTokenUpdate);
            t.Property(e => e.AuthorizationId).IsRequired();
            t.HasOne(e => e.Authorization).WithMany().HasPrincipalKey(e => e.AuthorizationId).HasForeignKey(e => e.AuthorizationId);
        }

        {
            EntityTypeBuilder<Camion> t = modelBuilder.Entity<Camion>().ToTable("camiones");
            t.HasKey(e => e.CamionId);
            t.HasIndex(e => e.Numero).IsUnique();
            t.Property(e => e.Numero).HasMaxLength(16).IsRequired();
            t.Property(e => e.Placas).HasMaxLength(16).IsRequired();
            t.Property(e => e.ClaveVehicular).HasMaxLength(16).IsRequired();
            t.Property(e => e.Modelo).HasMaxLength(4).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.SuspendedOn);
            t.Property(e => e.TokenCreate).HasMaxLength(512).IsRequired();
            t.Property(e => e.LastTokenUpdate).HasMaxLength(512);
            t.HasOne(e => e.Creator).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.TokenCreate);
            t.HasOne(e => e.LastUpdater).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.LastTokenUpdate);
        }

        {
            EntityTypeBuilder<Banco> t = modelBuilder.Entity<Banco>().ToTable("bancos");
            t.HasKey(e => e.BancoId);
            t.HasIndex(e => e.Nombre).IsUnique();
            t.Property(e => e.Nombre).HasMaxLength(256).IsRequired();
            t.Property(e => e.Cuenta).HasMaxLength(32).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.SuspendedOn);
            t.Property(e => e.TokenCreate).HasMaxLength(512).IsRequired();
            t.Property(e => e.LastTokenUpdate).HasMaxLength(512);
            t.HasOne(e => e.Creator).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.TokenCreate);
            t.HasOne(e => e.LastUpdater).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.LastTokenUpdate);
        }

        {
            EntityTypeBuilder<Socio> t = modelBuilder.Entity<Socio>().ToTable("socios");
            t.HasKey(e => e.SocioId);
            t.HasIndex(e => e.Rfc).IsUnique();
            t.HasIndex(e => e.CuentaContable).IsUnique();
            t.Property(e => e.Nombre).HasMaxLength(256).IsRequired();
            t.Property(e => e.APaterno).HasMaxLength(128).IsRequired();
            t.Property(e => e.AMaterno).HasMaxLength(128).IsRequired();
            t.Property(e => e.RazonSocial).HasMaxLength(512).IsRequired();
            t.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
            t.Property(e => e.CuentaContable).HasMaxLength(8).IsRequired();
            t.Property(e => e.Telefono).HasMaxLength(10).IsRequired();
            t.Property(e => e.Movil).HasMaxLength(10).IsRequired();
            t.Property(e => e.RegimenFiscal).HasMaxLength(4).IsRequired();
            t.Property(e => e.EMail).HasMaxLength(256).IsRequired();
            t.Property(e => e.Calle).HasMaxLength(512).IsRequired();
            t.Property(e => e.NoExterior).HasMaxLength(32).IsRequired();
            t.Property(e => e.NoInterior).HasMaxLength(32).IsRequired();
            t.Property(e => e.Cp).HasMaxLength(8).IsRequired();
            t.Property(e => e.Colonia).HasMaxLength(64).IsRequired();
            t.Property(e => e.Localidad).HasMaxLength(64).IsRequired();
            t.Property(e => e.Ciudad).HasMaxLength(64).IsRequired();
            t.Property(e => e.Estado).HasMaxLength(64).IsRequired();
            t.Property(e => e.Pais).HasMaxLength(64).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.FechaNacimiento).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.SuspendedOn);
            t.Property(e => e.TokenCreate).HasMaxLength(512).IsRequired();
            t.Property(e => e.LastTokenUpdate).HasMaxLength(512);
            t.HasOne(e => e.Creator).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.TokenCreate);
            t.HasOne(e => e.LastUpdater).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.LastTokenUpdate);
            t.HasMany(e => e.Tareas).WithOne().HasForeignKey(e => e.SocioId);
        }

        {
            EntityTypeBuilder<Cliente> t = modelBuilder.Entity<Cliente>().ToTable("clientes");
            t.HasKey(e => e.ClienteId);
            t.HasIndex(e => e.Rfc).IsUnique();
            t.HasIndex(e => e.CuentaContable).IsUnique();
            t.Property(e => e.RazonSocial).HasMaxLength(512).IsRequired();
            t.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
            t.Property(e => e.CuentaContable).HasMaxLength(8).IsRequired();
            t.Property(e => e.Telefono).HasMaxLength(10).IsRequired();
            t.Property(e => e.Movil).HasMaxLength(10).IsRequired();
            t.Property(e => e.RegimenFiscal).HasMaxLength(4).IsRequired();
            t.Property(e => e.EMail).HasMaxLength(256).IsRequired();
            t.Property(e => e.Atencion).HasMaxLength(128).IsRequired();
            t.Property(e => e.Calle).HasMaxLength(512).IsRequired();
            t.Property(e => e.NoExterior).HasMaxLength(32).IsRequired();
            t.Property(e => e.NoInterior).HasMaxLength(32).IsRequired();
            t.Property(e => e.Cp).HasMaxLength(8).IsRequired();
            t.Property(e => e.Colonia).HasMaxLength(64).IsRequired();
            t.Property(e => e.Ciudad).HasMaxLength(64).IsRequired();
            t.Property(e => e.Estado).HasMaxLength(64).IsRequired();
            t.Property(e => e.Pais).HasMaxLength(64).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.SuspendedOn);
            t.Property(e => e.LastUpdateOn);
            t.Property(e => e.TokenCreate).HasMaxLength(512).IsRequired();
            t.Property(e => e.LastTokenUpdate).HasMaxLength(512);
            t.HasOne(e => e.Creator).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.TokenCreate);
            t.HasOne(e => e.LastUpdater).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.LastTokenUpdate);
        }

        {
            EntityTypeBuilder<SocioPermiso> t = modelBuilder.Entity<SocioPermiso>().ToTable("socios_permisos");
            t.HasKey(e => new { e.SocioId, e.PermisoId });
            t.HasIndex(e => e.PermisoId).IsUnique();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.HasOne(e => e.Socio).WithMany(e => e.SociosPermisos).HasForeignKey(e => e.SocioId);
            t.HasOne(e => e.Permiso).WithMany(e => e.SociosPermisos).HasForeignKey(e => e.PermisoId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.Property(e => e.AuthorizationId).IsRequired();
            t.HasOne(e => e.Authorization).WithMany().HasPrincipalKey(e => e.AuthorizationId).HasForeignKey(e => e.AuthorizationId);
        }

        {
            EntityTypeBuilder<PermisoCamion> t = modelBuilder.Entity<PermisoCamion>().ToTable("permisos_camiones");
            t.HasKey(e => new { e.PermisoId, e.CamionId });
            t.HasIndex(e => e.PermisoId).IsUnique();
            t.HasOne(e => e.Permiso).WithMany(e => e.PermisosCamiones).HasForeignKey(e => e.PermisoId);
            t.HasOne(e => e.Camion).WithMany(e => e.PermisosCamiones).HasForeignKey(e => e.CamionId);
        }

        {
            EntityTypeBuilder<SocioPermisoEliminado> t = modelBuilder.Entity<SocioPermisoEliminado>().ToTable("socios_permisos_eliminados");
            t.HasKey(e => e.SocioPermisoEliminadoId);
            t.Property(e => e.SocioId).IsRequired();
            t.Property(e => e.PermisoId).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.RegisterAuthorizationId).IsRequired();
            t.HasOne(e => e.Socio).WithMany().HasForeignKey(e => e.SocioId);
            t.HasOne(e => e.Permiso).WithMany().HasForeignKey(e => e.PermisoId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.Property(e => e.AuthorizationId).IsRequired();
            t.HasOne(e => e.RegisterAuthorization).WithMany().HasPrincipalKey(e => e.AuthorizationId).HasForeignKey(e => e.RegisterAuthorizationId);
            t.HasOne(e => e.Authorization).WithMany().HasPrincipalKey(e => e.AuthorizationId).HasForeignKey(e => e.AuthorizationId);
        }

        {
            EntityTypeBuilder<SocioCamion> t = modelBuilder.Entity<SocioCamion>().ToTable("socios_camiones");
            t.HasKey(e => new { e.SocioId, e.CamionId });
            t.HasIndex(e => e.CamionId).IsUnique();
            t.HasOne(e => e.Socio).WithMany(e => e.SociosCamiones).HasForeignKey(e => e.SocioId).HasConstraintName("socios_camiones_socio_id_foreign");
            t.HasOne(e => e.Camion).WithMany(e => e.SociosCamiones).HasForeignKey(e => e.CamionId).HasConstraintName("socios_camiones_camion_id_foreign");
        }

        {
            EntityTypeBuilder<DimensionFecha> t = modelBuilder.Entity<DimensionFecha>().ToTable("dimension_fecha");
            t.HasKey(e => e.DimensionFechaId);
            t.Property(e => e.Fecha).IsRequired();
            t.Property(e => e.Anio).IsRequired();
            t.Property(e => e.Mes).IsRequired();
            t.Property(e => e.Dia).IsRequired();
            t.Property(e => e.Semana).IsRequired();
            t.Property(e => e.SemanaDia).IsRequired();
            t.Property(e => e.Bimestre).IsRequired();
            t.Property(e => e.Trimestre).IsRequired();
            t.Property(e => e.Cuatrimestre).IsRequired();
            t.Property(e => e.Semestre).IsRequired();
            t.Property(e => e.MesNombre).HasMaxLength(16).IsRequired();
            t.Property(e => e.DiaNombre).HasMaxLength(16).IsRequired();
        }
        #endregion

        #region Tablas para Actividades Miscelaneas
        {
            EntityTypeBuilder<Caja> t = modelBuilder.Entity<Caja>().ToTable("cajas");
            t.HasKey(e => e.CajaId);
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.Importe).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Concepto).HasMaxLength(2048).IsRequired();
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }

        {
            EntityTypeBuilder<SocioTarea> t = modelBuilder.Entity<SocioTarea>().ToTable("socios_tareas");
            t.HasKey(e => e.SocioTareaId);
            t.Property(e => e.SocioId).HasColumnName("socio_id").IsRequired();
            t.Property(e => e.TipoTarea).IsRequired();
            t.Property(e => e.Datos).IsRequired();
            t.Property(e => e.Documentos).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.FechaActualizacionId);
            t.Property(e => e.HoraActualizacion);
            t.Property(e => e.TokenActualizacion).HasMaxLength(512);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.FechaActualizacion).WithMany().HasForeignKey(e => e.FechaActualizacionId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.HasOne(e => e.SesionActualizacion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.TokenActualizacion);
        }
        #endregion

        #region Tablas para Cuotas
        {
            EntityTypeBuilder<Cuota> t = modelBuilder.Entity<Cuota>().ToTable("cuotas");
            t.HasKey(e => e.CuotaId);
            t.Property(e => e.PermisoId).IsRequired();
            t.Property(e => e.SocioId).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.Folio).IsRequired();
            t.Property(e => e.Serie).HasMaxLength(4).IsRequired();
            t.Property(e => e.Concepto).HasMaxLength(512).IsRequired();
            t.Property(e => e.TipoCuota).IsRequired();
            t.Property(e => e.Importe).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512);
            t.HasOne(e => e.Permiso).WithMany().HasForeignKey(e => e.PermisoId);
            t.HasOne(e => e.Socio).WithMany().HasForeignKey(e => e.SocioId);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }

        {
            EntityTypeBuilder<CuotaCancelada> t = modelBuilder.Entity<CuotaCancelada>().ToTable("cuotas_canceladas");
            t.HasKey(e => e.CuotaId);
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.FechaCancelacionId).IsRequired();
            t.Property(e => e.HoraCancelacion).IsRequired();
            t.Property(e => e.Motivo).HasMaxLength(2048).IsRequired();
            t.HasOne(e => e.Cuota).WithMany().HasForeignKey(e => e.CuotaId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.HasOne(e => e.FechaCancelacion).WithMany().HasForeignKey(e => e.FechaCancelacionId);
            t.Property(e => e.AuthorizationId).IsRequired();
            t.HasOne(e => e.Autorizacion).WithMany().HasPrincipalKey(e => e.AuthorizationId).HasForeignKey(e => e.AuthorizationId);
        }

        {
            EntityTypeBuilder<ReciboCuota> t = modelBuilder.Entity<ReciboCuota>().ToTable("recibos_cuotas");
            t.HasKey(e => e.ReciboCuotaId);
            t.Property(e => e.Folio).IsRequired();
            t.Property(e => e.Serie).HasMaxLength(4).IsRequired();
            t.Property(e => e.FechaPagoId).IsRequired();
            t.Property(e => e.HoraPago).IsRequired();
            t.Property(e => e.IdPago).IsRequired();
            t.Property(e => e.Importe).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Descuento).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Total).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.HasOne(e => e.FechaPago).WithMany().HasForeignKey(e => e.FechaPagoId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }

        {
            EntityTypeBuilder<CuotaPagada> t = modelBuilder.Entity<CuotaPagada>().ToTable("cuotas_pagadas");
            t.HasKey(e => e.CuotaPagadaId);
            t.Property(e => e.ReciboCuotaId).IsRequired();
            t.Property(e => e.Folio).IsRequired();
            t.Property(e => e.Serie).HasMaxLength(4).IsRequired();
            t.Property(e => e.CuotaId).IsRequired();
            t.Property(e => e.Importe).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Descuento).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Total).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.AuthorizationId);
            t.Property(e => e.CajaId);
            t.HasOne(e => e.Cuota).WithMany().HasForeignKey(e => e.CuotaId);
            t.HasOne(e => e.Caja).WithMany().HasForeignKey(e => e.CajaId);
            t.HasOne(e => e.Autorizacion).WithMany().HasPrincipalKey(e => e.AuthorizationId).HasForeignKey(e => e.AuthorizationId);
        }

        {
            EntityTypeBuilder<CuotaPagadaCancelada> t = modelBuilder.Entity<CuotaPagadaCancelada>().ToTable("cuotas_pagadas_canceladas");
            t.HasKey(e => e.CuotaPagadaId);
            t.Property(e => e.CuotaId).IsRequired();
            t.Property(e => e.FechaCancelacionId).IsRequired();
            t.Property(e => e.HoraCancelacion).IsRequired();
            t.Property(e => e.Importe).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Descuento).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Total).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.Motivo).HasMaxLength(2048).IsRequired();
            t.Property(e => e.CajaId);
            t.HasOne(e => e.CuotaPagada).WithMany().HasForeignKey(e => e.CuotaPagadaId);
            t.HasOne(e => e.Cuota).WithMany().HasForeignKey(e => e.CuotaId);
            t.HasOne(e => e.FechaCancelacion).WithMany().HasForeignKey(e => e.FechaCancelacionId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.HasOne(e => e.Caja).WithMany().HasForeignKey(e => e.CajaId);
            t.Property(e => e.DescuentoAuthorizationId);
            t.HasOne(e => e.DescuentoAutorizacion).WithMany().HasPrincipalKey(e => e.AuthorizationId).HasForeignKey(e => e.DescuentoAuthorizationId);
            t.Property(e => e.AuthorizationId).IsRequired();
            t.HasOne(e => e.Autorizacion).WithMany().HasPrincipalKey(e => e.AuthorizationId).HasForeignKey(e => e.AuthorizationId);
        }

        {
            EntityTypeBuilder<CuotaRevision> t = modelBuilder.Entity<CuotaRevision>().ToTable("cuotas_revision");
            t.HasKey(e => e.CuotaId);
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.HasOne(e => e.Cuota).WithMany().HasForeignKey(e => e.CuotaId);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }
        #endregion

        #region Tablas para viajes
        {
            EntityTypeBuilder<ContrareciboViaje> t = modelBuilder.Entity<ContrareciboViaje>().ToTable("contrarecibos_viaje");
            t.HasKey(e => e.ContrareciboViajeId);
            t.Property(e => e.Folio).IsRequired();
            t.Property(e => e.Serie).HasMaxLength(4).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.SocioId).IsRequired();
            t.Property(e => e.ClienteId).IsRequired();
            t.Property(e => e.Descripcion).HasMaxLength(1024).IsRequired();
            t.Property(e => e.Cantidad).HasPrecision(10, 4).IsRequired();
            t.Property(e => e.PrecioUnidad).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.SubTotal).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.ImpuestosRetenidos).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.ImpuestosTrasladados).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Total).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Socio).WithMany().HasForeignKey(e => e.SocioId);
            t.HasOne(e => e.Cliente).WithMany().HasForeignKey(e => e.ClienteId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.HasMany(e => e.Detalle).WithOne(e => e.ContrareciboViaje).HasForeignKey(e => e.ContrareciboViajeId);
            t.HasMany(e => e.Impuestos).WithOne(e => e.ContrareciboViaje).HasForeignKey(e => e.ContrareciboViajeId);
        }

        {
            EntityTypeBuilder<ContrareciboViajeDetalle> t = modelBuilder.Entity<ContrareciboViajeDetalle>().ToTable("contrarecibos_viaje_detalle");
            t.HasKey(e => e.ContrareciboViajeDetalleId);
            t.Property(e => e.ContrareciboViajeId).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.SocioId).IsRequired();
            t.Property(e => e.ClienteId).IsRequired();
            t.Property(e => e.CamionId).IsRequired();
            t.Property(e => e.PermisoId).IsRequired();
            t.Property(e => e.Referencia).HasMaxLength(128).IsRequired();
            t.Property(e => e.Descripcion).HasMaxLength(1024).IsRequired();
            t.Property(e => e.Cantidad).HasPrecision(10, 4).IsRequired();
            t.Property(e => e.PrecioUnidad).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.SubTotal).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.Rfc).IsRequired();
            t.Property(e => e.Placas).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Socio).WithMany().HasForeignKey(e => e.SocioId);
            t.HasOne(e => e.Cliente).WithMany().HasForeignKey(e => e.ClienteId);
            t.HasOne(e => e.Camion).WithMany().HasForeignKey(e => e.CamionId);
            t.HasOne(e => e.Permiso).WithMany().HasForeignKey(e => e.PermisoId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.HasMany(e => e.Comprobantes).WithOne().HasForeignKey(e => e.ContrareciboViajeDetalleId);
        }

        {
            EntityTypeBuilder<ContrareciboViajeImpuesto> t = modelBuilder.Entity<ContrareciboViajeImpuesto>().ToTable("contrarecibos_viaje_impuestos");
            t.HasKey(e => e.ContrareciboViajeImpuestoId);
            t.Property(e => e.ContrareciboViajeId).IsRequired();
            t.Property(e => e.TasaOCuota).HasPrecision(10, 4).IsRequired();
            t.Property(e => e.Impuesto).IsRequired();
            t.Property(e => e.TipoImpuesto).IsRequired();
        }

        {
            EntityTypeBuilder<ContrareciboViajeCancelado> t = modelBuilder.Entity<ContrareciboViajeCancelado>().ToTable("contrarecibos_viaje_cancelados");
            t.HasKey(e => e.ContrareciboViajeCanceladoId);
            t.Property(e => e.ContrareciboViajeId).IsRequired();
            t.Property(e => e.FechaCancelacionId).IsRequired();
            t.Property(e => e.HoraCancelacion).IsRequired();
            t.Property(e => e.Motivo).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.HasOne(e => e.ContrareciboViaje).WithMany().HasForeignKey(e => e.ContrareciboViajeId);
            t.HasOne(e => e.FechaCancelacion).WithMany().HasForeignKey(e => e.FechaCancelacionId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }

        {
            EntityTypeBuilder<OrdenTrabajo> t = modelBuilder.Entity<OrdenTrabajo>().ToTable("ordenes_trabajo");
            t.HasKey(e => e.OrdenTrabajoId);
            t.Property(e => e.Folio).IsRequired();
            t.Property(e => e.Serie).HasMaxLength(4).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.ClienteId).IsRequired();
            t.Property(e => e.SubTotal).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.ImpuestosRetenidos).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.ImpuestosTrasladados).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Total).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Cliente).WithMany().HasForeignKey(e => e.ClienteId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.HasMany(e => e.Detalle).WithOne(e => e.OrdenTrabajo).HasForeignKey(e => e.OrdenTrabajoId);
            t.HasMany(e => e.Impuestos).WithOne(e => e.OrdenTrabajo).HasForeignKey(e => e.OrdenTrabajoId);
        }

        {
            EntityTypeBuilder<OrdenTrabajoDetalle> t = modelBuilder.Entity<OrdenTrabajoDetalle>().ToTable("ordenes_trabajo_detalle");
            t.HasKey(e => e.OrdenTrabajoDetalleId);
            t.Property(e => e.OrdenTrabajoId).IsRequired();
            t.Property(e => e.ContrareciboViajeId).IsRequired();
            t.Property(e => e.ContrareciboViajeDetalleId).IsRequired();
            t.HasOne(e => e.ContrareciboViaje).WithMany().HasForeignKey(e => e.ContrareciboViajeId);
            t.HasOne(e => e.ContrareciboViajeDetalle).WithMany().HasForeignKey(e => e.ContrareciboViajeDetalleId);
        }

        {
            EntityTypeBuilder<OrdenTrabajoImpuesto> t = modelBuilder.Entity<OrdenTrabajoImpuesto>().ToTable("ordenes_trabajo_impuestos");
            t.HasKey(e => e.OrdenTrabajoImpuestoId);
            t.Property(e => e.OrdenTrabajoId).IsRequired();
            t.Property(e => e.PorcentajeImpuesto).HasPrecision(10, 4).IsRequired();
            t.Property(e => e.TipoImpuesto).IsRequired();
        }
        #endregion

        #region Tablas para Comprobantes
        {
            EntityTypeBuilder<FECatalog> t = modelBuilder.Entity<FECatalog>().ToTable("fe_catalogs");
            t.HasKey(e => e.FeCatalogId);
            t.Property(e => e.Type).HasMaxLength(4).IsRequired();
            t.Property(e => e.SType).HasColumnName("stype").HasMaxLength(4)
                .IsRequired();
            t.Property(e => e.Data).HasColumnType("jsonb").IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.LastUpdate);
            t.Property(e => e.TokenCreate).HasMaxLength(512).IsRequired();
            t.Property(e => e.LastTokenUpdate).HasMaxLength(512);
            t.HasOne(e => e.Creator).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.TokenCreate);
            t.HasOne(e => e.LastUpdater).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.LastTokenUpdate);
        }

        {
            EntityTypeBuilder<Comprobante> t = modelBuilder.Entity<Comprobante>().ToTable("comprobantes");
            t.HasKey(e => e.UUID);
            t.Property(e => e.Status).IsRequired();
            t.Property(e => e.Mensaje).HasMaxLength(1024).IsRequired();
            t.Property(e => e.VersionTFD).HasMaxLength(8).IsRequired();
            t.Property(e => e.Version).HasMaxLength(8).IsRequired();
            t.Property(e => e.FechaTimbrado).IsRequired();
            t.Property(e => e.SelloSAT).HasMaxLength(4096).IsRequired();
            t.Property(e => e.CertificadoSAT).HasMaxLength(64).IsRequired();
            t.Property(e => e.CadenaOriginal).HasMaxLength(int.MaxValue).IsRequired();
            t.Property(e => e.Cfdi).HasMaxLength(int.MaxValue).IsRequired();
            t.Property(e => e.CartaPorte).HasColumnType("jsonb");
            t.Property(e => e.QrCode).HasMaxLength(int.MaxValue).IsRequired();
            t.Property(e => e.Folio).HasMaxLength(16).IsRequired();
            t.Property(e => e.Serie).HasMaxLength(4).IsRequired();
            t.Property(e => e.TipoComprobante).HasMaxLength(16).IsRequired();
            t.Property(e => e.MetodoPago).HasMaxLength(16).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.Notas).HasMaxLength(4096);
            t.Property(e => e.ReceptorRfc).HasMaxLength(20);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.HasMany(e => e.Impuestos).WithOne(e => e.Comprobante).HasForeignKey(e => e.UUID);
            t.Ignore(e => e.ComprobanteCfdi);
        }

        {
            EntityTypeBuilder<ComprobanteImpuesto> t = modelBuilder.Entity<ComprobanteImpuesto>().ToTable("comprobantes_impuestos");
            t.HasKey(e => e.ComprobanteImpuestoId);
            t.Property(e => e.UUID).IsRequired();
            t.Property(e => e.TasaOCuota).HasPrecision(10, 4).IsRequired();
            t.Property(e => e.Impuesto).IsRequired();
            t.Property(e => e.TipoImpuesto).IsRequired();
        }

        {
            EntityTypeBuilder<ComprobanteCuota> t = modelBuilder.Entity<ComprobanteCuota>().ToTable("comprobantes_cuota");
            t.HasKey(e => e.ComprobanteCuotaId);
            t.Property(e => e.CuotaId).IsRequired();
            t.Property(e => e.SocioId).IsRequired();
            t.Property(e => e.PermisoId).IsRequired();
            t.Property(e => e.UUID).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.HasOne(e => e.Cuota).WithMany().HasForeignKey(e => e.CuotaId);
            t.HasOne(e => e.Socio).WithMany().HasForeignKey(e => e.SocioId);
            t.HasOne(e => e.Permiso).WithMany().HasForeignKey(e => e.PermisoId);
            t.HasOne(e => e.Comprobante).WithMany().HasForeignKey(e => e.UUID);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }

        {
            EntityTypeBuilder<ComprobanteViaje> t = modelBuilder.Entity<ComprobanteViaje>().ToTable("comprobantes_viaje");
            t.HasKey(e => e.ComprobanteViajeId);
            t.Property(e => e.UUID).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.ContrareciboViajeId).IsRequired();
            t.Property(e => e.ContrareciboViajeDetalleId).IsRequired();
            t.Property(e => e.ClienteId).IsRequired();
            t.Property(e => e.SocioId).IsRequired();
            t.Property(e => e.PermisoId).IsRequired();
            t.Property(e => e.CamionId).IsRequired();
            t.Property(e => e.Rfc).IsRequired();
            t.Property(e => e.Placas).IsRequired();
            t.HasOne(e => e.Comprobante).WithMany().HasForeignKey(e => e.UUID);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.HasOne(e => e.ContrareciboViaje).WithMany().HasForeignKey(e => e.ContrareciboViajeId);
            t.HasOne(e => e.ContrareciboViajeDetalle).WithMany(e => e.Comprobantes).HasForeignKey(e => e.ContrareciboViajeDetalleId);
            t.HasOne(e => e.Cliente).WithMany().HasForeignKey(e => e.ClienteId);
            t.HasOne(e => e.Socio).WithMany().HasForeignKey(e => e.SocioId);
            t.HasOne(e => e.Permiso).WithMany().HasForeignKey(e => e.PermisoId);
            t.HasOne(e => e.Camion).WithMany().HasForeignKey(e => e.CamionId);
        }

        {
            EntityTypeBuilder<ComprobantePago> t = modelBuilder.Entity<ComprobantePago>().ToTable("comprobantes_pago");
            t.HasKey(e => e.ComprobantePagoId);
            t.Property(e => e.UUID_Comprobante).IsRequired();
            t.Property(e => e.UUID_Pago).IsRequired();
            t.Property(e => e.SaldoAnterior).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Importe).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Descuento).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Retenciones).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Traslados).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.Total).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.SaldoNuevo).HasPrecision(10, 6).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.FechaPagoId).IsRequired();
            t.Property(e => e.Referencia).HasMaxLength(512).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.HasOne(e => e.Comprobante).WithMany().HasForeignKey(e => e.UUID_Comprobante);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.FechaPago).WithMany().HasForeignKey(e => e.FechaPagoId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }

        {
            EntityTypeBuilder<ComprobanteCancelado> t = modelBuilder.Entity<ComprobanteCancelado>().ToTable("comprobantes_cancelados");
            t.HasKey(e => e.UUID);
            t.Property(e => e.Status).IsRequired();
            t.Property(e => e.StatusUUID).HasMaxLength(2048).IsRequired();
            t.Property(e => e.MotivoCancelacion).HasMaxLength(4).IsRequired();
            t.Property(e => e.Mensaje).HasMaxLength(1024).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.FechaCancelacionId).IsRequired();
            t.Property(e => e.HoraCancelacion).IsRequired();
            t.Property(e => e.Motivo).HasMaxLength(2048).IsRequired();
            t.HasOne(e => e.Comprobante).WithMany().HasForeignKey(e => e.UUID);
            t.HasOne(e => e.FechaCancelacion).WithMany().HasForeignKey(e => e.FechaCancelacionId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.Property(e => e.AuthorizationId).IsRequired();
        }

        {
            EntityTypeBuilder<ComprobanteNotaCredito> t = modelBuilder.Entity<ComprobanteNotaCredito>().ToTable("comprobantes_nota_credito");
            t.HasKey(e => e.ComprobanteNotaCreditoId);
            t.Property(e => e.UUID_Comprobante).IsRequired();
            t.Property(e => e.UUID_NotaCredito).IsRequired();
            t.Property(e => e.NotaCreditoId).IsRequired();
            t.Property(e => e.Importe).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.FechaPagoId).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.Estatus).IsRequired();

            t.HasOne(e => e.Comprobante).WithMany().HasForeignKey(e => e.UUID_Comprobante);
            t.HasOne(e => e.ComprobanteNC).WithMany().HasForeignKey(e => e.UUID_NotaCredito);
            t.HasOne(e => e.NotaCredito).WithMany().HasForeignKey(e => e.NotaCreditoId);
            t.HasOne(e => e.FechaPago).WithMany().HasForeignKey(e => e.FechaPagoId);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }

        {
            EntityTypeBuilder<MonitorCancelacion> t = modelBuilder.Entity<MonitorCancelacion>().ToTable("monitor_cancelacion");
            t.HasKey(e => e.Uuid);
            t.Property(e => e.Folio).IsRequired();
            t.Property(e => e.RazonSocial).IsRequired();
            t.Property(e => e.Rfc).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();

            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
        }

        {
            EntityTypeBuilder<MonitorCancelacionDetalle> t = modelBuilder.Entity<MonitorCancelacionDetalle>().ToTable("monitor_cancelacion_detalle");
            t.HasKey(e => e.MonitorCancelacionDetalleId);
            t.Property(e => e.Uuid).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.Mensaje).IsRequired();
            t.Property(e => e.AcuseSat).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();

            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
        }
        #endregion

        #region Tablas para Liquidaciones
        {
            EntityTypeBuilder<Liquidacion> t = modelBuilder.Entity<Liquidacion>().ToTable("liquidaciones");
            t.HasKey(e => e.LiquidacionId);
            t.Property(e => e.Folio).HasColumnName("folio").IsRequired();
            t.Property(e => e.Serie).HasColumnName("serie").IsRequired();
            t.Property(e => e.SocioId).HasColumnName("socio_id").IsRequired();
            t.Property(e => e.FechaGeneracionId).HasColumnName("fecha_generacion_id").IsRequired();
            t.Property(e => e.FechaRegistroId).HasColumnName("fecha_registro_id").IsRequired();
            t.Property(e => e.HoraRegistro).HasColumnName("hora_registro").IsRequired();
            t.Property(e => e.Total).HasPrecision(18, 6).HasColumnName("total").IsRequired();
            t.Property(e => e.Estatus).HasColumnName("estatus").IsRequired();
            t.Property(e => e.EstaImpresa).HasColumnName("esta_impresa").IsRequired();
            t.Property(e => e.Token).HasColumnName("token").IsRequired();
            t.HasMany(e => e.Comprobantes).WithOne(e => e.Liquidacion).HasForeignKey(e => e.LiquidacionId);
            t.HasOne(e => e.Poliza);
        }

        {
            EntityTypeBuilder<LiquidacionDatos> t = modelBuilder.Entity<LiquidacionDatos>().ToTable("liquidaciones_datos");
            t.HasKey(e => e.LiquidacionDatosId);
            t.Property(e => e.LiquidacionId).HasColumnName("liquidacion_id").IsRequired();
            t.Property(e => e.RazonSocial).HasColumnName("razon_social").IsRequired();
            t.Property(e => e.Calle).HasColumnName("calle").IsRequired();
            t.Property(e => e.NoExterior).HasColumnName("no_exterior").IsRequired();
            t.Property(e => e.NoInterior).HasColumnName("no_interior").IsRequired();
            t.Property(e => e.Cp).HasColumnName("cp").IsRequired();
            t.Property(e => e.Colonia).HasColumnName("colonia").IsRequired();
            t.Property(e => e.Localidad).HasColumnName("localidad").IsRequired();
            t.Property(e => e.Ciudad).HasColumnName("ciudad").IsRequired();
            t.Property(e => e.Estado).HasColumnName("estado").IsRequired();
            t.Property(e => e.Pais).HasColumnName("pais").IsRequired();
            t.Property(e => e.Rfc).HasColumnName("rfc").IsRequired();
            t.HasOne(e => e.Liquidacion).WithOne(e => e.Datos);
        }

        { 
            EntityTypeBuilder<LiquidacionComprobante> t = modelBuilder.Entity<LiquidacionComprobante>().ToTable("liquidaciones_comprobantes");
            t.HasKey(e => e.LiquidacionComprobanteId);
            t.Property(e => e.LiquidacionId).IsRequired();
            t.Property(e => e.Uuid).IsRequired();
            t.Property(e => e.Folio).IsRequired();
            t.Property(e => e.Serie).IsRequired();
            t.Property(e => e.NoViajes).IsRequired();
            t.Property(e => e.SubTotal).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.ImpuestosRetenidos).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.ImpuestosTrasladados).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.Total).HasPrecision(18,6).IsRequired();
            t.Property(e => e.PorcentajePagado).HasPrecision(18,6).IsRequired();
            t.HasOne(e => e.Liquidacion).WithMany(e => e.Comprobantes).HasForeignKey(e => e.LiquidacionId);
        }

        {
            EntityTypeBuilder<LiquidacionDeduccion> t = modelBuilder.Entity<LiquidacionDeduccion>().ToTable("liquidaciones_deducciones");
            t.HasKey(e => e.LiquidacionDeduccionId);
            t.Property(e => e.LiquidacionComprobanteId).IsRequired();
            t.Property(e => e.LiquidacionId).IsRequired();
            t.Property(e => e.Descripcion).IsRequired();
            t.Property(e => e.Importe).HasPrecision(18, 6).IsRequired();
            t.Ignore(e => e.ComprobantePagoId);
            t.HasOne(e => e.LiquidacionComprobante).WithMany(e => e.Deducciones).HasForeignKey(e => e.LiquidacionComprobanteId);
            t.HasOne(e => e.Liquidacion).WithMany().HasForeignKey(e => e.LiquidacionId);
            t.HasMany(e => e.LiquidacionesNotaCredito).WithOne(e => e.LiquidacionDeduccion).HasForeignKey(e => e.LiquidacionDeduccionId).HasConstraintName("liquidaciones_notas_credito_liquidacion_deduccion_id");
        }

        {
            EntityTypeBuilder<LiquidacionImpuesto> t = modelBuilder.Entity<LiquidacionImpuesto>().ToTable("liquidaciones_impuestos");
            t.HasKey(e => e.LiquidacionImpuestoId);
            t.Property(e => e.LiquidacionComprobanteId).IsRequired();
            t.Property(e => e.LiquidacionId).IsRequired();
            t.Property(e => e.TasaOCuota).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.Impuesto).IsRequired();
            t.Property(e => e.TipoImpuesto).IsRequired();
            t.HasOne(e => e.LiquidacionComprobante).WithMany(e => e.Impuestos).HasForeignKey(e => e.LiquidacionComprobanteId);
            t.HasOne(e => e.Liquidacion).WithMany().HasForeignKey(e => e.LiquidacionId);
        }

        {
            EntityTypeBuilder<LiquidacionPoliza> t = modelBuilder.Entity<LiquidacionPoliza>().ToTable("liquidaciones_polizas");
            t.HasKey(e => e.LiquidacionPolizaId);
            t.Property(e => e.LiquidacionId).IsRequired();
            t.Property(e => e.Folio).IsRequired();
            t.Property(e => e.Serie).IsRequired();
            t.Property(e => e.BancoId).IsRequired();
            t.Property(e => e.Banco).IsRequired();
            t.Property(e => e.RazonSocial).IsRequired();
            t.Property(e => e.Referencia).IsRequired();
            t.Property(e => e.FechaGeneracionId).IsRequired();
            t.Property(e => e.FechaEntregaId);
            t.Property(e => e.HoraEntrega);
            t.Property(e => e.Total).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.TotalLetra).IsRequired();
            t.Property(e => e.TipoPoliza).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.EstaImpreso).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.LastUpdateOn);
            t.Property(e => e.TokenCreate).HasMaxLength(512).IsRequired();
            t.Property(e => e.LastTokenUpdate).HasMaxLength(512);
            t.HasOne(e => e.Creator).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.TokenCreate);
            t.HasOne(e => e.LastUpdater).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.LastTokenUpdate);
            t.HasOne(e => e.Liquidacion);
        }

        {
            EntityTypeBuilder<LiquidacionPagada> t = modelBuilder.Entity<LiquidacionPagada>().ToTable("liquidaciones_pagadas");
            t.HasKey(e => e.LiquidacionPagadaId);
            t.Property(e => e.LiquidacionComprobanteId).IsRequired();
            t.Property(e => e.LiquidacionId).IsRequired();
            t.Property(e => e.LiquidacionPolizaId).IsRequired();
            t.Property(e => e.FechaPagoId).IsRequired();
            t.Property(e => e.HoraPago).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.LastUpdateOn);
            t.Property(e => e.TokenCreate).HasMaxLength(512).IsRequired();
            t.Property(e => e.LastTokenUpdate).HasMaxLength(512);
            t.HasOne(e => e.Creator).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.TokenCreate);
            t.HasOne(e => e.LastUpdater).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.LastTokenUpdate);
            t.HasOne(e => e.Liquidacion).WithMany().HasForeignKey(e => e.LiquidacionId);
            t.HasOne(e => e.LiquidacionComprobante);
            t.HasOne(e => e.Poliza);
        }

        {
            EntityTypeBuilder<ComprobanteLiquidacion> t = modelBuilder.Entity<ComprobanteLiquidacion>().ToTable("comprobantes_liquidacion");
            t.HasKey(e => e.ComprobanteLiquidacionId);
            t.Property(e => e.LiquidacionId).IsRequired();
            t.Property(e => e.UUID).IsRequired();
            t.Property(e => e.UUID_Liquidacion);
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.HasOne(e => e.Liquidacion).WithMany().HasForeignKey(e => e.LiquidacionId);
            t.HasOne(e => e.Comprobante).WithMany().HasForeignKey(e => e.UUID);
            t.HasOne(e => e.CFDI_Liquidacion).WithMany().HasForeignKey(e => e.UUID_Liquidacion);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }

        {
            EntityTypeBuilder<LiquidacionCancelada> t = modelBuilder.Entity<LiquidacionCancelada>().ToTable("liquidaciones_canceladas");
            t.HasKey(e => e.LiquidacionCanceladaId);
            t.Property(e => e.LiquidacionId).IsRequired();
            t.Property(e => e.FechaCancelacionId).IsRequired();
            t.Property(e => e.HoraCancelacion).IsRequired();
            t.Property(e => e.Motivo).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.HasOne(e => e.Liquidacion).WithMany().HasForeignKey(e => e.LiquidacionId);
            t.HasOne(e => e.FechaCancelacion).WithMany().HasForeignKey(e => e.FechaCancelacionId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
        }

        {
            EntityTypeBuilder<LiquidacionComprobanteDetalle> t = modelBuilder.Entity<LiquidacionComprobanteDetalle>().ToTable("liquidaciones_comprobantes_detalle");
            t.HasKey(e => e.LiquidacionComprobanteDetalleId);
            t.Property(e => e.LiquidacionId).IsRequired();
            t.Property(e => e.LiquidacionComprobanteId).IsRequired();
            t.Property(e => e.ContrareciboViajeDetalleId).IsRequired();
            t.Property(e => e.ComprobantePagoId).IsRequired();
            t.Property(e => e.SubTotal).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.ImpuestosRetenidos).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.ImpuestosTrasladados).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.Total).HasPrecision(18, 6).IsRequired();
            t.HasOne(e => e.Liquidacion).WithMany().HasForeignKey(e => e.LiquidacionId);
            t.HasOne(e => e.LiquidacionComprobante).WithMany(e => e.Detalle).HasForeignKey(e => e.LiquidacionComprobanteId);
            t.HasOne(e => e.ContrareciboViajeDetalle).WithMany().HasForeignKey(e => e.ContrareciboViajeDetalleId);
        }
        #endregion

        #region Tablas para Notas de Credito 
        {
            EntityTypeBuilder<NotaCredito> t = modelBuilder.Entity<NotaCredito>().ToTable("notas_credito");
            t.HasKey(e => e.NotaCreditoId);
            t.Property(e => e.Folio).IsRequired();
            t.Property(e => e.Serie).IsRequired();
            t.Property(e => e.SubTotal).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.Total).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.Retenciones).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.Traslados).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.FechaGeneracionId).IsRequired();
            t.Property(e => e.HoraGeneracion).HasColumnName("hora_generacion").IsRequired();
            t.Property(e => e.ClienteId).IsRequired();
            t.Property(e => e.Token).HasMaxLength(512).IsRequired();
            t.Property(e => e.FechaRegistroId).IsRequired();
            t.Property(e => e.HoraRegistro).IsRequired();
            t.Property(e => e.TokenModificacion).HasMaxLength(512);
            t.Property(e => e.FechaModificacionId);
            t.Property(e => e.HoraModificacion);
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId);
            t.HasOne(e => e.FechaGeneracion).WithMany().HasForeignKey(e => e.FechaGeneracionId);
            t.HasOne(e => e.Cliente).WithMany().HasForeignKey(e => e.ClienteId);
            t.HasOne(e => e.Sesion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token);
            t.HasOne(e => e.SesionModificacion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.TokenModificacion);
            t.HasMany(e => e.Detalle).WithOne(e => e.NotaCredito).HasForeignKey(e => e.NotaCreditoId);

        }

        {
            EntityTypeBuilder<NotaCreditoDetalle> t = modelBuilder.Entity<NotaCreditoDetalle>().ToTable("notas_credito_detalle");
            t.HasKey(e => e.NotaCreditoDetalleId);
            t.Property(e => e.NotaCreditoId).IsRequired().HasColumnName("nota_credito_id");
            t.Property(e => e.Importe).HasPrecision(18, 6).IsRequired();
            t.Property(e => e.Descripcion).IsRequired();
            t.Property(e => e.Estatus).IsRequired();
            t.Property(e => e.TokenModificacion).HasMaxLength(512);
            t.Property(e => e.FechaModificacionId);
            t.Property(e => e.HoraModificacion);
            t.HasOne(e => e.SesionModificacion).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.TokenModificacion);
        }

        {
            EntityTypeBuilder<RelacionViajesNotasCredito> t = modelBuilder.Entity<RelacionViajesNotasCredito>().ToTable("relacion_viajes_notas_credito");
            t.HasKey(e => e.RelacionViajeNotaCreditoId);
            t.Property(e => e.NotaCreditoId).IsRequired().HasColumnName("nota_credito_id");
            t.Property(e => e.Uuid).IsRequired().HasColumnName("uuid");
            t.Property(e => e.ContrareciboViajeId).IsRequired().HasColumnName("contrarecibo_viaje_id");
            t.Property(e => e.ContrareciboViajeDetalleId).IsRequired().HasColumnName("contrarecibo_viaje_detalle_id");
            t.Property(e => e.SocioId).IsRequired().HasColumnName("socio_id");
            t.Property(e => e.Importe).HasPrecision(18, 6).IsRequired().HasColumnName("importe");
            t.Property(e => e.PorAplicar).HasPrecision(18, 6).IsRequired().HasColumnName("por_aplicar");
            t.Property(e => e.Aplicado).HasPrecision(18, 6).IsRequired().HasColumnName("aplicado");
            t.Property(e => e.Token).HasMaxLength(512).IsRequired().HasColumnName("token");
            t.Property(e => e.FechaRegistroId).IsRequired().HasColumnName("fecha_registro_id");
            t.Property(e => e.HoraRegistro).IsRequired().HasColumnName("hora_registro");

            t.HasOne(e => e.NotaCredito).WithMany().HasForeignKey(e => e.NotaCreditoId).HasConstraintName("relacion_viajes_notas_credito_nota_credito_id");
            t.HasOne(e => e.Comprobante).WithMany().HasPrincipalKey(e=>e.UUID).HasForeignKey(e => e.Uuid).HasConstraintName("relacion_viajes_notas_credito_uuid");
            t.HasOne(e => e.Viaje).WithMany().HasForeignKey(e => e.ContrareciboViajeId).HasConstraintName("relacion_viajes_notas_credito_contrarecibo_viaje_id");
            t.HasOne(e => e.Detalle).WithMany().HasForeignKey(e => e.ContrareciboViajeDetalleId).HasConstraintName("relacion_viajes_notas_credito_contrarecibo_viaje_detalle_id");
            t.HasOne(e => e.Socio).WithMany().HasForeignKey(e => e.SocioId).HasConstraintName("relacion_viajes_notas_credito_socio_id");
            t.HasOne(e => e.CreadoPor).WithMany().HasPrincipalKey(e => e.Token).HasForeignKey(e => e.Token).HasConstraintName("relacion_viajes_notas_credito_token");
            t.HasOne(e => e.FechaRegistro).WithMany().HasForeignKey(e => e.FechaRegistroId).HasConstraintName("relacion_viajes_notas_credito_fecha_registro_id");
        }

        {
            EntityTypeBuilder<LiquidacionNotaCredito> t = modelBuilder.Entity<LiquidacionNotaCredito>().ToTable("liquidaciones_notas_credito");
            t.HasKey(e => e.LiquidacionNotaCreditoId);
            t.Property(e => e.LiquidacionNotaCreditoId).HasColumnName("liquidacion_nota_credito_id").IsRequired();
            t.Property(e => e.LiquidacionId).HasColumnName("liquidacion_id").IsRequired();
            t.Property(e => e.LiquidacionComprobanteId).HasColumnName("liquidacion_comprobante_id").IsRequired();
            t.Property(e => e.LiquidacionDeduccionId).HasColumnName("liquidacion_deduccion_id").IsRequired();
            t.Property(e => e.ContrareciboViajeDetalleId).HasColumnName("contrarecibo_viaje_detalle_id").IsRequired();
            t.Property(e => e.RelacionViajeNotaCreditoId).HasColumnName("relacion_viaje_nota_credito_id").IsRequired();
            t.Property(e => e.Importe).HasColumnName("importe").IsRequired();
            t.Property(e => e.Estatus).HasColumnName("estatus").IsRequired();
            t.HasOne(e => e.Liquidacion).WithMany().HasForeignKey(e => e.LiquidacionId).HasConstraintName("liquidaciones_notas_credito_liquidacion_id");
            t.HasOne(e => e.LiquidacionComprobante).WithMany().HasForeignKey(e => e.LiquidacionComprobanteId).HasConstraintName("liquidaciones_notas_credito_liquidacion_comprobante_id");
            t.HasOne(e => e.ContrareciboViajeDetalle).WithMany().HasForeignKey(e => e.ContrareciboViajeDetalleId).HasConstraintName("liquidaciones_notas_credito_contrarecibo_viaje_detalle_id");
            t.HasOne(e => e.RelacionViajesNotaCredito).WithMany().HasForeignKey(e => e.RelacionViajeNotaCreditoId).HasConstraintName("liquidaciones_notas_credito_relacion_viaje_nota_credito_id");
        }
        #endregion

        #region Tablas para el Importador de Cuotas de Alianza (Deprecado)
        {
            var t = modelBuilder.Entity<ImportadorCuota>().ToTable("importador_cuotas");
            t.HasKey(e => e.ImportadorCuotaId);
            t.Property(e => e.AlianzaCuotaId).HasColumnName("alianza_cuota_id").IsRequired();
            t.Property(e => e.AlianzaSocioId).HasColumnName("alianza_socio_id").IsRequired();
            t.Property(e => e.CuotaId).HasColumnName("cuota_id").IsRequired();
            t.HasOne(e => e.Cuota).WithMany().HasPrincipalKey(e => e.CuotaId).HasForeignKey(e => e.CuotaId);

            t.Property(e => e.CreatedOn).IsRequired();
            t.Property(e => e.TokenCreate).HasMaxLength(512).IsRequired();
            t.HasOne(e => e.Creator).WithMany().HasPrincipalKey(e => e.Token)
                .HasForeignKey(e => e.TokenCreate);
        }
        #endregion
    }

    public bool CanExecute()
    {
        ConnectionState[] states = new ConnectionState[2]
        {
            ConnectionState.Executing,
            ConnectionState.Fetching
        };
        DbConnection conn = Database.GetDbConnection();
        while (states.Contains(conn.State))
        {
        }
        return true;
    }
}
