using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;
using System;
using SCT.Alianza.Models;
using SCT.Alianza.Contracts;

namespace SCT.Alianza.Persistent
{
    public class AlianzaContext : DbContext, IAlianzaContext
    {
        private readonly ILogger<AlianzaContext> logger;

        public AlianzaContext(ILogger<AlianzaContext> logger)
        {
            this.logger = logger;
        }

        public AlianzaContext(DbContextOptions<AlianzaContext> options, ILogger<AlianzaContext> logger) : base(options)
        {
            this.logger = logger;
        }

        public IQueryable<ObtenerPagoCuotasModel> ObtenerPagoCuotas() => FromExpression(() => ObtenerPagoCuotas());
        public IQueryable<ReporteCuotaNoPagada> FnReporteCuotasNoPagadas() => FromExpression(() => FnReporteCuotasNoPagadas());

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            {
                var x = modelBuilder.Entity<ObtenerPagoCuotasModel>();
                x.HasNoKey();
                x.Property(e => e.SocioId).HasColumnName("socio_id");
                x.Property(e => e.CuotaDetalleId).HasColumnName("cuota_detalle_id");
                x.Property(e => e.RazonSocial).HasColumnName("razon_social");
                x.Property(e => e.Concepto).HasColumnName("concepto");
                x.Property(e => e.Cantidad).HasColumnName("cantidad");
                x.Property(e => e.FechaCobro).HasColumnName("fecha_cobro");
                modelBuilder.HasDbFunction(typeof(AlianzaContext).GetMethod("ObtenerPagoCuotas", Type.EmptyTypes)).HasName("fn_obtener_pago_cuotas");
            }

            {
                var x = modelBuilder.Entity<ReporteCuotaNoPagada>();
                x.HasNoKey();
                x.Property(e => e.AlianzaCuotaId).HasColumnName("alianza_cuota_id");
                x.Property(e => e.AlianzaCuotaId).HasColumnName("alianza_cuota_id");
                x.Property(e => e.AlianzaSocioId).HasColumnName("alianza_socio_id");
                x.Property(e => e.Anio).HasColumnName("anio");
                x.Property(e => e.Camion).HasColumnName("camion");
                x.Property(e => e.Importe).HasColumnName("importe");
                x.Property(e => e.Mes).HasColumnName("mes");
                x.Property(e => e.Fecha).HasColumnName("fecha");
                x.Property(e => e.Socio).HasColumnName("socio");
                x.Property(e => e.TipoCuota).HasColumnName("tipo_cuota");
                modelBuilder.HasDbFunction(typeof(AlianzaContext).GetMethod("FnReporteCuotasNoPagadas", Type.EmptyTypes)).HasName("fn_reporte_cuotas_no_pagadas");
            }

            base.OnModelCreating(modelBuilder);
        }
    }
}
