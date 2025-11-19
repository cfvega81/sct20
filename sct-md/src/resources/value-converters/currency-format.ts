import numeral from 'numeral';

export class CurrencyFormatValueConverter {
   toView(value, format = '($0,0.00)') {
      return numeral(value).format(format);
   }

   fromView(value) {
      return numeral(value);
   }
}

