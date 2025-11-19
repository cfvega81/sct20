import { DialogController, DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Calculadora, SaldoModel } from "components/calculadora";
import { CurrencyHandler, ToUpper } from "components/html-events";
import { PageBase } from "components/page-base";
import { ValidateModelBase } from "components/validate-model";
import Enumerable from "linq";
import { RegistrarContraReciboViajeDetalleRequest } from "models/viajes";
import { SocioServices } from "services/socio-services";

@inject(EventAggregator, DialogController, DialogService, SocioServices, Element)
export class Add extends PageBase {
    title = 'Agregar contrarecibo de viaje';
    okLabel = 'Agregar';
    cancelLabel = 'Cerrar';
    trucks = [];
    modelo: RegistrarContraReciboViajeDetalleRequest;
    errors: any;
    camion: any;
    cantidad: CurrencyHandler;
    descriptions = [];
    socioId: number;
    referencias: string[];
    calculadora: Calculadora;

    CaseEvent = ToUpper;

    constructor(ea: EventAggregator, private dc: DialogController, private ds: DialogService, private socioSvc: SocioServices, private container: Element) {
        super(ea, true);
        this.modelo = new RegistrarContraReciboViajeDetalleRequest();
        this.cantidad = new CurrencyHandler(this, value => {
            this.modelo.saldo.cantidad = value;
            this.modelo.saldo = this.calculadora.calcularImpuestos(this.modelo.saldo, "viajes");
        }, 18, 6);
    }

    async activate(model: AddModel) {
        this.descriptions = model.descriptions;
        this.socioId = model.socioId;
        this.referencias = model.referencias;
        this.modelo.saldo = model.saldo;
        this.calculadora = model.calculadora;
        await this.getTrucks();
    }

    attached() {
        super.attached();
    }

    async getTrucks() {
        this.trucks = [];
        const res = await this.socioSvc.getTrucks(this.socioId);
        if (!res.status) {
            this.notify('warning', res.message);
            return;
        }

        if (!res.data.length) {
            this.notify('warning', 'Este socio no tiene camiones asignados 🔥');
            return;
        }

        this.trucks = res.data;
    }

    ok() {
        const existeReferencia = Enumerable.from(this.referencias).where(e => e == this.modelo.referencia).any();
        if (existeReferencia) {
            this.notify('warning', 'Ya existe un registro agregado con la referencia especificada.');
            return;
        }

        this.modelo.camionId = this.camion.camionId;
        this.modelo.numeroCamion = this.camion.numero;
        this.modelo.placasCamion = this.camion.placas;
        this.modelo.id = this.modelo.referencia;
        this.errors = ValidateViajeModel.validate(this.modelo);
        if (this.errors.fail) {
            return;
        }
        const descriptions = this.descriptions;
        const self = this;
        const b = Enumerable.from(descriptions).where(function (x) {
            return x === self.modelo.descripcion
        }).any();
        if (!b) {
            this.descriptions.push(this.modelo.descripcion);
        }
        this.dc.ok({ detalle: this.modelo, descriptions });
    }

    get canAdd(): boolean {
        return this.camion != null && this.camion.camionId > 0 && this.modelo.saldo.precioUnidad > 0 && this.modelo.saldo.cantidad > 0 && this.validDescription;
    }

    get validDescription(): boolean {
        return this.modelo.descripcion != null && this.modelo.descripcion != undefined && this.modelo.descripcion.trim().length > 0;
    }
}

export class AddModel {
    descriptions: string[];
    socioId: number;
    precioUnitario: number;
    calculadora: Calculadora;
    saldo: SaldoModel;
    referencias: string[];
}

class ValidateViajeModel extends ValidateModelBase {
    constructor() {
        super();
    }

    static validate(model: RegistrarContraReciboViajeDetalleRequest): any {
        const errors: any = { fail: false };
        this.validateProperty(model, 'camionId', errors, 'Debe seleccionar el camión 🚚', () => true);
        this.validateProperty(model, 'referencia', errors, 'Debe especificar la referencia 🚚', () => true);
        this.validateProperty(model, 'saldo.cantidad', errors, 'Debe especificar la cantidad 1️⃣', () => model.saldo.cantidad > 0);
        this.validateProperty(model, 'descripcion', errors, 'Debe especificar la descripciónd el viaje', () => true);
        return errors;
    }
}
