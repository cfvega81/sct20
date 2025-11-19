import { inject } from "aurelia-framework";
import Enumerable from "linq";
import numeral from "numeral";
import { SettingsServices } from "services/settings-services";

@inject(SettingsServices)
export class Calculadora {
    versionComprobante: string;
    cuotas: any;
    viajes: any;

    constructor(private settings: SettingsServices) {
        (async _ => {
            await this.obtenerImpuestos();
        })();
    }

    async obtenerImpuestos() {
        const settingsContable = await this.settings.get('contable');
        const contable = settingsContable.data.data.rootElement;
        this.versionComprobante = contable.versionComprobante.replace('.', '_');
        const settingsCuotas = await this.settings.get(`cuota_${this.versionComprobante}`);
        const settingsViajes = await this.settings.get(`viaje_${this.versionComprobante}`);
        this.cuotas = settingsCuotas.data.data.rootElement;
        this.viajes = settingsViajes.data.data.rootElement;
    }

    calcularImpuestos(saldo: SaldoModel, tipo: string): SaldoModel {
        saldo.retenciones = [];
        saldo.traslados = [];
        saldo.subTotal = numeral(saldo.cantidad).multiply(saldo.precioUnidad).value();
        if (saldo.calcularRetencion) {
            saldo.impuestosRetenidos = Enumerable.from(this[tipo].Retenciones).select((ret: any) => {
                var st = numeral(saldo.subTotal);
                saldo.retenciones.push({
                    impuesto: ret.Impuesto,
                    tasaOCuota: ret.TasaOCuota,
                    tipoImpuesto: "R"
                });
                return st.multiply(ret.TasaOCuota).value();
            }).sum();
        } else {
            saldo.impuestosRetenidos = 0;
        }
        saldo.impuestosTrasladados = Enumerable.from(this[tipo].Traslados).select((tra: any) => {
            var st = numeral(saldo.subTotal);
            saldo.traslados.push({
                impuesto: tra.Impuesto,
                tasaOCuota: tra.TasaOCuota,
                tipoImpuesto: "T"
            });
            return st.multiply(tra.TasaOCuota).value();
        }).sum();
        saldo.total = numeral(saldo.subTotal).add(saldo.impuestosTrasladados).subtract(saldo.impuestosRetenidos).value();
        return saldo;
    }

    restar(numero1: number, numero2: number): number {
        var n = numeral(numero1);
        n = n.subtract(numero2);
        return n.value();
    }

    sumar(numero1: number, numero2: number): number {
        var n = numeral(numero1);
        n = n.add(numero2);
        return n.value();
    }
}

export class SaldoModel {
    cantidad: number;
    precioUnidad: number;
    subTotal: number;
    impuestosRetenidos: number;
    impuestosTrasladados: number;
    total: number;
    calcularRetencion?: boolean;
    retenciones: ImpuestoModel[];
    traslados: ImpuestoModel[];
}

export class ImpuestoModel {
    tasaOCuota: number;
    tipoImpuesto: string;
    impuesto: string;
}