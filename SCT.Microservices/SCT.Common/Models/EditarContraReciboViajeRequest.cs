namespace SCT.Common.Models;

public class EditarContraReciboViajeRequest
{
    public class EditarContraReciboViajeRequest_Detalle
    {
        public int ContrareciboDetalleId { get; set; }
        public int CamionId { get; set; }
        public string NumeroCamion { get; set; }
        public string PlacasCamion { get; set; }
        public int PermisoId { get; set; }
        public string NumeroPermiso { get; set; }
        public string Referencia { get; set; }
        public string Descripcion { get; set; }
        public EditarContraReciboViajeRequest_Saldo Saldo { get; set; }
        public Estatus Estatus { get; set; }
        public bool EstaSucio { get; set; }
    }
    public class EditarContraReciboViajeRequest_Saldo
    {
        public decimal Cantidad { get; set; }
        public decimal PrecioUnidad { get; set; }
        public decimal SubTotal { get; set; }
        public decimal ImpuestosRetenidos { get; set; }
        public decimal ImpuestosTrasladados { get; set; }
        public decimal Total { get; set; }
        public EditarContraReciboViajeRequest_Impuesto[] Retenciones { get; set; }
        public EditarContraReciboViajeRequest_Impuesto[] Traslados { get; set; }

    }
    public class EditarContraReciboViajeRequest_Impuesto
    {
        public decimal TasaOCuota { get; set; }
        public string TipoImpuesto { get; set; }
        public string Impuesto { get; set; }
    }

    public int ContrareciboId { get; set; }
    public int SocioId { get; set; }
    public int ClienteId { get; set; }
    public int Folio { get; set; }
    public string Serie { get; set; }
    public string ClienteRFC { get; set; }
    public string SocioRFC { get; set; }
    public string Descripcion { get; set; }
    public EditarContraReciboViajeRequest_Saldo Saldo { get; set; }
    public EditarContraReciboViajeRequest_Detalle[] Detalle { get; set; }
}
