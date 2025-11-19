import numeral from 'numeral';

export class stringToNumberValueConverter {
   toView(value) {
      if (value == null)
         return value;

      return `${value}`;
   }

   fromView(value) {
      value = value.replace(/[a-z\W]+/gi, '');
      return numeral(value).value();
   }
}
