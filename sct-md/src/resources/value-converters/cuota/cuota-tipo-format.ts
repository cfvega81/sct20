export class CuotaTipoFormatValueConverter {
   toView(value) {
      return dicCTFTo[value];
   }

   fromView(value) {
      return dicCTFFrom[value];
   }
}
const dicCTFTo = {
   1: 'Ordinaria',
   2: 'Castigo',
   3: 'Manejo de cuenta',
   4: 'Nuevo ingreso',
   5: 'Extraordinaria',
};
const dicCTFFrom = {
   'Ordinaria': 1,
   'Castigo': 2,
   'Manejo de cuenta': 3,
   'Nuevo ingreso': 4,
   'Extraordinaria': 5,
};
