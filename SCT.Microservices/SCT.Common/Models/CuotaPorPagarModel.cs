using System;

namespace SCT.Common.Models;

public class PagarCuotaRequest
{
    public CuotaPorPagarModel[] Cuotas { get; set; }
    public bool Facturable { get; set; }
    public DatosComprobante DatosComprobante { get; set; }
}

public class CuotaPorPagarModel
{
    #region Campos para realizar pagos
    public int CuotaId { get; set; }
	public decimal Importe { get; set; }
	public decimal PorPagar { get; set; }
	public decimal Descuento { get; set; }
	public int SocioId { get; set; }
    #endregion

    #region Campos para mostrar en la vista
    public string Folio { get; set; }
	public string Numero { get; set; }
    public string Concepto { get; set; }
	public DateTime Fecha { get; set; }
	public decimal Pagado { get; set; }
	public int FechaId { get; set; }
	public int PermisoId { get; set; }
    #endregion
}
