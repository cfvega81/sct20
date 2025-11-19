export class ComprobanteEstatusFormatValueConverter {
   toView(value) {
      return cefto[value];
   }
   fromView(value) {
      return ceffrom[value];
   }
}

const cefto = {
   0: 'Cancelada',
   1: 'Generada',
   2: 'Sustituida',
   3: 'En proceso de cancelación',
};

const ceffrom = {
   'Cancelada': 0,
   'Generada': 1,
   'Sustituida': 2,
   'En proceso de cancelación': 3,
};
