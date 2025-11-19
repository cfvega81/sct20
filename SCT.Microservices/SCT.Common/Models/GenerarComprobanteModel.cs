using SCT.Common.Entities;
using System.Collections.Generic;

namespace SCT.Common.Models;

public class GenerarComprobanteModel
{
    public TipoDocumento? Tipo { get; set; }
    public TipoFacturacionViaje? TipoViaje { get; set; }
    public Cardinalidad? Cardinalidad { get; set; }
    public ModoFacturacion? Modo { get; set; }
    public DatosComprobante DatosComprobante { get; set; }
    public bool AgregarInformacionBoleta { get; set; }
    public int[] IdsParaTimbrar { get; set; }
    public List<PagoModel> Pagos { get; set; }
    public Liquidacion Liquidacion { get; set; }
}
