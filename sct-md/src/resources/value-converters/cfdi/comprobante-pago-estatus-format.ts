export class ComprobantePagoEstatusFormatValueConverter {
   toView(value) {
      return cpefto[value];
   }
   fromView(value) {
      return cpeffrom[value];
   }
}
const cpefto = {
   1: 'Pagado',
   2: 'Comprobante cancelado',
   3: 'Pago cancelado',
   4: 'Comprobante en proceso de cancelación',
   5: 'Sin pagos registrados'
};
const cpeffrom = {
   'Pagado': 1,
   'Comprobante cancelado': 2,
   'Pago cancelado': 3,
   'Comprobante en proceso de cancelación': 4,
   'Sin pagos registrados': 5
};
