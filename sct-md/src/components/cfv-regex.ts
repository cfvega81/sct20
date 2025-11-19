export class CfvRegex {
    static rfc = /[A-Z&Ñ]{3,4}[0-9]{2}(0[1-9]|1[012])(0[1-9]|[12][0-9]|3[01])[A-Z0-9]{2}[0-9A]/;
    static carta_porte_ubicacion_tipo = /(Origen|Destino)/;
    static carta_porte_ubicacion_tipo_code = /(OR|DE)/;
    static carta_porte_mercancia_autotransporte_anio_modelo = /(19[0-9]{2}|20[0-9]{2})/;
}