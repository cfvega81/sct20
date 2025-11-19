using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SCT.Common.Entities;

namespace SCT.Common.Models;

public class PagarComprobanteModel
{
    public Cliente Cliente { get; set; }
    public string Notas { get; set; }
    public RegistroPagoModel[] Pagos {get;set;}
    public RegistrarDistribucionModel[] Distribuciones { get; set; }
}

public class RegistrarDistribucionModel
{
    public RegistroPagoModel Pago { get; set; }
    public string Uuid { get; set; }
    public DateTime FechaPago { get; set; }
    public string FormaDePago { get; set; }
    public string Referencia { get; set; }
    public decimal Cantidad { get; set; }
    public decimal Porcentaje { get; set; }
    public decimal CantidadAntesImpuestos { get; set; }
    public List<ImpuestoModel> Impuestos { get; set; }
}

public class RegistroPagoModel
{
    public FormaDePago FormaDePago { get; set; }
    public decimal Cantidad { get; set; }
    public string Referencia { get; set; }
    public decimal Pendiente { get; set; }
}

public class FormaDePago
{
    public string Code { get; set; }
    public string Name { get; set; }
    public bool Banked { get; set; }
}

public class PagarComprobanteResponse
{

}
