export class MetodoPagoFormatValueConverter {
   toView(value) {
      return mpfTo[value];
   }
   fromView(value) {
      return mpfFrom[value];
   }
}
const mpfTo = {
   'PUE': 'Pago en una sola exhibición',
   'PPD': 'Pago en parcialidades o diferido',
};
const mpfFrom = {
   'Pago en una sola exhibición': 'PUE',
   'Pago en parcialidades o diferido': 'PPD',
};
