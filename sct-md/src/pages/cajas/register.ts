import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { CurrencyHandler } from "components/html-events";
import { PageBase } from "components/page-base";
import { Caja, TipoMovimientoCaja } from "models/cuotas";
import { CajaServices } from "services/caja-services";

@inject(EventAggregator, DialogController, CajaServices)
export class Register extends PageBase {
    title: string = 'Registro de movimiento de caja';
    okLabel: string = 'Registrar movimiento';
    cancelLabel: string = 'Salir';
    cimporte: CurrencyHandler;
    info: Caja;

    constructor(ea: EventAggregator, private dc: DialogController, private cajaSvc: CajaServices) {
        super(ea, true);
        const self = this;
        this.cimporte = new CurrencyHandler(this, async value => {
            self.info.importe = value;
        }, 18, 2, '$0,0.');
    }

    activate(params, routeConfig, navigationInstruction) {
        this.init();
    }

    init() {
        this.info = new Caja();
        this.info.tipo = TipoMovimientoCaja.Entrada;
    }

    get canOk(): boolean {
        return (this.info !== null && this.info !== undefined)
            && ((this.info.concepto !== undefined && this.info.concepto !== null && this.info.concepto.length > 10)
                && this.info.importe > 0
                && (this.info.tipo !== null && this.info.tipo !== undefined));
    }

    async ok() {
        try {
            this.wait(true, 'Registrando movimiento', 'Espere mientras se registra el movimiento de caja');

            const saldoActual = await this.cajaSvc.obtenerSaldo();

            if (!saldoActual.status) {
                this.warning(saldoActual.message);
                return;
            }

            if (this.info.tipo === TipoMovimientoCaja.Salida && (saldoActual.data - this.info.importe) < 0) {
                this.warning('No se puede registrar el movimiento ya que la caja no cuenta con suficiente saldo.');
                return;
            }

            const res = await this.cajaSvc.register(this.info);
            this.notify(res.status ? 'success' : 'warning', res.message);
            if (res.status) {
                this.init();
            }
        }
        catch (ex) {
            this.notify('alert', ex);
        }
        finally {
            this.wait(false);
        }
    }
}

