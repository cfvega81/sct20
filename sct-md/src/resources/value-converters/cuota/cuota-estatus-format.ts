export class CuotaEstatusFormatValueConverter {
   toView(value) {
      return dicCEFTo[value];
   }

   fromView(value) {
      return dicCEFFrom[value];
   }
};

const dicCEFTo = {
   0: 'Cancelada',
   1: 'Generada',
   2: 'Pagada',
};

const dicCEFFrom = {
   'Cancelada': 0,
   'Generada': 1,
   'Pagada': 2,
};
