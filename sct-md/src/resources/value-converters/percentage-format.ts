import numeral from 'numeral';

export class PercentageFormatValueConverter {
    toView(value, format = '0.00%') {
        return numeral(value).format(format);
    }

    fromView(value) {
        return numeral(value);
    }
}

