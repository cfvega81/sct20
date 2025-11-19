using SCT.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SCT.Common.Models
{
    public class ImpuestoModel
    {
        public string Impuesto { get; set; }
        public string TipoImpuesto { get; set; }
        public decimal Importe { get; set; }
        public decimal Base { get; set; }
        public decimal TasaOCuota { get; set; }

        /// <summary>
        /// Calcula los impuestos correspondientes para un pago.
        /// </summary>
        /// <param name="total">El total del comprobante con todos e impuestos.</param>
        /// <param name="importe">El importe del comprobante antes de impuestos.</param>
        public void CalcularParaPago(decimal total, decimal importe)
        {
            Base = (Base * importe) / total;
            Importe = Base * TasaOCuota;
        }

        /// <summary>
        /// Calcula los impuestos que se generan a partir de un importe.
        /// </summary>
        public void CalcularParaComprobante()
        {
            Importe = Base * TasaOCuota;
        }
    }

    public class PagoModel
    {
        public PagoModel()
        {
            Impuestos = new List<ImpuestoModel>();
        }

        public System.Guid UUID { get; set; }
        public decimal ImportePagado { get; set; }
        public decimal Importe { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal SaldoNuevo { get; set; }
        public int Parcialidad { get; set; }
        public DimensionFecha FechaPago { get; set; }
        public List<ImpuestoModel> Impuestos { get; set; }
        public string Referencia { get; set; }

        public decimal Retenciones => Impuestos.Where(e => e.TipoImpuesto == Constants.TipoImpuesto.RETENCION).Sum(e => e.Importe);
        public decimal Traslados => Impuestos.Where(e => e.TipoImpuesto == Constants.TipoImpuesto.TRASLADO).Sum(e => e.Importe);
    }
}
