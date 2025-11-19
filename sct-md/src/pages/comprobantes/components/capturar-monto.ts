import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { CurrencyHandler } from "components/html-events";
import { PageBase } from "components/page-base";
import { RegistrarDistribucionModel, RegistroPagoModel } from "models/comprobantes";

@inject(EventAggregator, DialogController)
export class CapturarMonto extends PageBase {
    title: string = 'Captura de monto a registrar';
    okLabel: string = 'Aceptar';
    cancelLabel: string = 'Cerrar';
    cantidad: number;
    cantidad2: number;
    ucantidad: CurrencyHandler;
    ucantidad2: CurrencyHandler;
    pago: RegistroPagoModel
    comprobante: any;

    constructor(ea: EventAggregator, private dc: DialogController) {
        super(ea, true);
        const self = this;
        this.ucantidad = new CurrencyHandler(this, async value => {
            this.cantidad = value;
        }, 18, 2, '$0,0.');
        this.ucantidad2 = new CurrencyHandler(this, async value => {
            this.cantidad2 = value;
        }, 18, 2, '$0,0.');
    }

    activate(params, routeConfig, navigationInstruction) {
        this.pago = params.pago;
        this.comprobante = params.comprobante;
    }

    pagarSaldo() {
        const cantidad = this.comprobante.saldo > this.pago.pendiente ? this.pago.pendiente : this.comprobante.saldo;
        this.cantidad2 = this.cantidad = cantidad;
    }

    pagarPendiente() {
        const cantidad = this.pago.pendiente > this.comprobante.saldo ? this.comprobante.saldo : this.pago.pendiente;
        this.cantidad2 = this.cantidad = cantidad;
    }

    ok() {
        if (!this.cantidad || !(this.cantidad > 0)) {
            this.notify('warning', 'Debe especificar el monto a distribuir.');
            return;
        }

        if (this.cantidad !== this.cantidad2) {
            this.notify('warning', 'Los montos no coinciden.');
            return;
        }

        if (this.pago.pendiente < this.cantidad) {
            this.notify('warning', 'La cantidad no puede ser mayor que el pendiente por distribuir.');
            return;
        }

        if (this.comprobante.saldo < this.cantidad) {
            this.notify('warning', 'La cantidad no puede ser mayor que el saldo del comprobante.');
            return;
        }

        var distribucion = new RegistrarDistribucionModel();
        distribucion.cantidad = this.cantidad;
        distribucion.porcentaje = this.cantidad / this.pago.cantidad;
        distribucion.folio = this.comprobante.folio;
        distribucion.uuid = this.comprobante.uuid;
        distribucion.formaDePago = this.pago.formaDePago.code;
        distribucion.referencia = this.pago.referencia;
        distribucion.fechaPago = this.pago.fechaPago;
        distribucion.selected = false;
        this.dc.ok(distribucion);
    }
}

