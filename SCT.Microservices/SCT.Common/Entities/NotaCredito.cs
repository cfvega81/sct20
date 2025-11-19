using SCT.Common.Models;
using System;
using System.Collections.Generic;

namespace SCT.Common.Entities;

public class NotaCredito
{
    public int NotaCreditoId {get;set;}
    public string Folio {get;set;}
    public string Serie {get;set;}
    public decimal SubTotal {get;set;}
    public decimal Retenciones { get; set; }
    public decimal Traslados { get; set; }
    public decimal Total { get; set; }
    public Estatus Estatus {get;set;}
    public int FechaGeneracionId {get;set;}
    public TimeSpan HoraGeneracion {get;set;}
    public int ClienteId {get;set;}
    public string Token {get;set;}
    public int FechaRegistroId {get;set;}
    public TimeSpan HoraRegistro {get;set;}
    public string TokenModificacion {get;set;}
    public int? FechaModificacionId {get;set;}
    public TimeSpan? HoraModificacion { get; set; }

    public virtual IEnumerable<NotaCreditoDetalle> Detalle { get; set; }

    public DimensionFecha FechaGeneracion { get; set; }
    public Cliente Cliente { get; set; }
    public Session Sesion { get; set; }
    public DimensionFecha FechaRegistro { get; set; }
    public Session SesionModificacion { get; set; }
    public DimensionFecha FechaModificacion { get; set; }
}
