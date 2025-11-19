export class TipoDocumentoFormatValueConverter {
   toView(value) {
      return tddfTo[value];
   }
   fromView(value) {
      return tddfFrom[value];
   }
}

const tddfTo = {
   1: 'Cuota',
   2: 'Viaje',
}

const tddfFrom = {
   'Cuota': 1,
   'Viaje': 2,
}

