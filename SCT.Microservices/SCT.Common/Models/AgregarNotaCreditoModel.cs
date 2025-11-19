using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SCT.Common.Models;

public class AgregarNotaCreditoModel
{
    [JsonPropertyName("uuid")] public string UUID { get; set; }
    public int ClienteId {get;set;}
    public decimal SubTotal {get;set;}
    public decimal Retenciones { get; set; }
    public decimal Traslados { get; set; }
    public decimal Total { get; set; }
    public bool CalcularImpuestos { get; set; }
    public bool ExcluirRetenciones { get; set; }
    public DateTime FechaGeneracion {get;set;}
    public DateTime HoraGeneracion {get;set;}
    public AgregarNotaCreditoDetalleModel[] Detalle {get;set;}

    [JsonIgnore] public List<ImpuestoModel> ListaRetenciones { get; set; }
    [JsonIgnore] public List<ImpuestoModel> ListaTraslados { get; set; }
}

public class AgregarNotaCreditoDetalleModel
{
    public string Descripcion { get; set; }
    public decimal Importe {get;set;}
    [JsonIgnore] public List<ImpuestoModel> ListaRetenciones { get; set; }
    [JsonIgnore] public List<ImpuestoModel> ListaTraslados { get; set; }

}
