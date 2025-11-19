import * as momentLoad from "moment";
const moment = momentLoad.default;
const _FORMAT = "YYYY-MM-DD"

export class DateFormatValueConverter {
   toView(value, format = _FORMAT) {
      if (!value || value == 'Invalid Date')
         return '';
      return moment(value).format(format);
   }

   fromView(value, format = _FORMAT) {
      return moment(value, format).toDate();
   }
}
