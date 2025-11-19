export class TipoComprobanteFormatValueConverter {
   toView(value) {
      return tcfTo[value];
   }
   fromView(value) {
      return tcfFrom[value];
   }
}
const tcfTo = {
   'I': 'Ingreso',
   'E': 'Egreso',
   'P': 'Pago',
};
const tcfFrom = {
   'Ingreso': 'I',
   'Egreso': 'E',
   'Pago': 'P',
};
