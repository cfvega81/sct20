export class Contable {
   cobrarAdministrativa: boolean;
   administrativa: number;
   cobrarManejoCuenta: boolean;
   manejoCuenta: number;
   cobrarNuevoIngreso: boolean;
   nuevoIngreso: number;
   ordinaria: number;
   diaOrdinaria: number;
   aplicarCuotaCastigo: boolean;
   castigo: number;
   diaCastigo: number;
   aplicarDescuentoProntoPago: boolean;
   descuentoProntoPago: number;
   diaProntoPago: number;
   serieCuota: string;
   serieViaje: string;
   serieViajeMigracion: string;
   serieNormal: string;
   serieOrdinaria: string;
   serieCastigo: string;
   serieExtraordinaria: string;
   seriePagoViaje: string;
   serieNotaCredito: string;
   serieLiquidacion: string;
   importe: number;
   importeMXN: number;
   versionComprobante: string;
   versionCartaPorte: string;

   constructor(m: any) {
      this.cobrarAdministrativa = m.cobrarAdministrativa || false;
      this.administrativa = this.toFloat(m.administrativa);

      this.cobrarManejoCuenta = m.cobrarManejoCuenta || false;
      this.manejoCuenta = this.toFloat(m.manejoCuenta);

      this.cobrarNuevoIngreso = m.cobrarNuevoIngreso || false;
      this.nuevoIngreso = this.toFloat(m.nuevoIngreso);

      this.ordinaria = this.toFloat(m.ordinaria);
      this.diaOrdinaria = this.toInt(m.diaOrdinaria);

      this.aplicarCuotaCastigo = m.aplicarCuotaCastigo || false;
      this.castigo = this.toFloat(m.castigo);
      this.diaCastigo = this.toInt(m.diaCastigo);

      this.aplicarDescuentoProntoPago = m.aplicarDescuentoProntoPago || false;
      this.descuentoProntoPago = this.toFloat(m.descuentoProntoPago);
      this.diaProntoPago = this.toInt(m.diaProntoPago);

      this.serieViaje = m.serieViaje;
      this.serieViajeMigracion = m.serieViajeMigracion;
      this.serieCuota = m.serieCuota;
      this.serieNormal = m.serieNormal;
      this.serieOrdinaria = m.serieOrdinaria;
      this.serieCastigo = m.serieCastigo;
      this.serieExtraordinaria = m.serieExtraordinaria;
      this.seriePagoViaje = m.seriePagoViaje;
      this.serieNotaCredito = m.serieNotaCredito;
      this.serieLiquidacion = m.serieLiquidacion;
      this.importe = this.toInt(m.importe);
      this.importeMXN = this.toInt(m.importeMXN);

      this.versionComprobante = m.versionComprobante;
      this.versionCartaPorte = m.versionCartaPorte;
   }

   toFloat(v: any) {
      const value = parseFloat(v);
      return isNaN(value) ? 0 : value;
   }

   toInt(v: any) {
      const value = parseInt(v);
      return isNaN(value) ? 0 : value;
   }
}
