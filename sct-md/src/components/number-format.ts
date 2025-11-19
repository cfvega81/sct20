export class NumberFormat {
    static Execute(number: any, symbol?: any, decimals?: any, dec_point?: any, thousands_sep?: any) {
        number = (number + '').replace(',', '').replace(' ', '');
        var n = !isFinite(+number) ? 0 : +number,
            prec = !isFinite(+decimals) ? 0 : Math.abs(decimals),
            sym = (typeof symbol === 'undefined') ? '' : symbol,
            sep = (typeof thousands_sep === 'undefined') ? ',' : thousands_sep,
            dec = (typeof dec_point === 'undefined') ? '.' : dec_point,
            toFixedFix = function (n1, prec1) {
                var k = Math.pow(10, prec1);
                return '' + Math.round(n1 * k) / k;
            };
        // Fix for IE parseFloat(0.55).toFixed(0) = 0;
        let s = (prec ? toFixedFix(n, prec) : '' + Math.round(n)).split('.');
        if (s[0].length > 3) {
            s[0] = s[0].replace(/\B(?=(?:\d{3})+(?!\d))/g, sep);
        }
        if ((s[1] || '').length < prec) {
            s[1] = s[1] || '';
            s[1] += new Array(prec - s[1].length + 1).join('0');
        }
        return sym + ' ' + s.join(dec);
    }
}
