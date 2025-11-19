import { DialogController, DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject, observable } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { SocioServices } from "services/socio-services";
import { CurrencyHandler, ToUpper } from "components/html-events";
import Enumerable from "linq";
import { EditarContraReciboViajeDetalleRequest, EditModel, ViajeReferencia } from "models/viajes";
import { Calculadora, SaldoModel } from "components/calculadora";
import { ValidateModelBase } from "components/validate-model";

@inject(EventAggregator, DialogController, DialogService, SocioServices, Element)
export class Edit extends PageBase {
    title = 'Editar contrarecibo de viaje';
    okLabel = 'Actualizar';
    cancelLabel = 'Cerrar';
    trucks = [];
    modelo: EditarContraReciboViajeDetalleRequest;
    errors: any;

    @observable camion: any;
    cantidad: CurrencyHandler;
    descriptions = [];
    socioId: number;
    referencias: ViajeReferencia[];
    calculadora: Calculadora;

    CaseEvent = ToUpper;

    constructor(ea: EventAggregator, private dc: DialogController, private ds: DialogService, private socioSvc: SocioServices, private container: Element) {
        super(ea, true);
        this.modelo = new EditarContraReciboViajeDetalleRequest();
        this.cantidad = new CurrencyHandler(this, value => {
            this.modelo.saldo.cantidad = value;
            this.modelo.saldo = this.calculadora.calcularImpuestos(this.modelo.saldo, "viajes");
        }, 18, 6);
    }

    camionChanged(nv, ov) {
        if (this.modelo.camionId !== nv.camionId) {
            this.modelo.camionId = nv.camionId;
            this.modelo.numeroCamion = nv.numero;
            this.modelo.placasCamion = nv.placas;
        }
    }

    async activate(model: EditModel) {
        this.descriptions = model.descriptions;
        this.socioId = model.socioId;
        this.referencias = model.referencias;
        this.calculadora = model.calculadora;
        this.modelo = model.detalle;
        this.modelo.saldo = this.calculadora.calcularImpuestos(this.modelo.saldo, "viajes");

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
        this.camion = Enumerable.from(this.trucks).where(e => e.camionId === this.modelo.camionId).firstOrDefault();
    }

    ok() {
        const existeReferencia = Enumerable.from(this.referencias).where(e => e.id !== this.modelo.contrareciboDetalleId && e.referencia.trim() === this.modelo.referencia.trim()).any();
        if (existeReferencia) {
            this.notify('warning', 'Ya existe un registro agregado con la referencia especificada.');
            return;
        }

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

    get canEdit(): boolean {
        return this.camion != null && this.camion.camionId > 0 && this.modelo.saldo.precioUnidad > 0 && this.modelo.saldo.cantidad > 0 && this.validDescription;
    }

    get validDescription(): boolean {
        return this.modelo.descripcion != null && this.modelo.descripcion != undefined && this.modelo.descripcion.trim().length > 0;
    }
}

class ValidateViajeModel extends ValidateModelBase {
    constructor() {
        super();
    }

    static validate(model: EditarContraReciboViajeDetalleRequest): any {
        let errors: any = { fail: false };
        this.validateProperty(model, 'camionId', errors, 'Debe seleccionar el camión 🚚', () => true);
        this.validateProperty(model, 'referencia', errors, 'Debe especificar la referencia 🚚', () => true);
        this.validateProperty(model, 'saldo.cantidad', errors, 'Debe especificar la cantidad 1️⃣', () => model.saldo.cantidad > 0);
        this.validateProperty(model, 'descripcion', errors, 'Debe especificar la descripciónd el viaje', () => true);
        return errors;
    }
}