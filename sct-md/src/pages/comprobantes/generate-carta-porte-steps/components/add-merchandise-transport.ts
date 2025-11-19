import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { CurrencyHandler } from "components/html-events";
import { PageBase } from "components/page-base";
import { DatoCartaPorteMercanciaTransportada } from "models/comprobantes";

@inject(EventAggregator, DialogController)
export class AddMerchandiseTransport extends PageBase {
    title = 'Agregar transporte de mercancia';
    okLabel = 'Aceptar';
    cancelLabel = 'Cerrar';
    model: DatoCartaPorteMercanciaTransportada;
    destinos: string[] = [];
    origenes: string[] = [];
    errors: any = {};
    cantidad: CurrencyHandler;
    vCantidad: number;

    constructor(ea: EventAggregator, private dc: DialogController) {
        super(ea, true);
    }

    activate(params, routeConfig, navigationInstruction) {
        this.model = params.model;
        this.destinos = params.destinos;
        this.origenes = params.origenes;
        if (this.origenes.length == 1) {
         this.model.origen = this.origenes[0];
        }
        if (this.destinos.length == 1) {
         this.model.destino = this.destinos[0];
        }
        this.vCantidad = this.model.cantidad ?? 0;
        this.cantidad = new CurrencyHandler(this, (v, i) => {
            this.model.cantidad = v;
        }, 11, 6, "0,0.");
    }

    ok() {
        if (this.validate()) {
            this.dc.ok(this.model);
        }
    }

    validate(): boolean {
        this.errors = {};
        let isValid = true;
        if (!this.model.cantidad || this.model.cantidad <= 0) {
            this.errors.cantidad = "Debe especificar la cantidad transportada.";
            isValid = false;
        }
        if (!this.model.origen || this.model.origen == '') {
            this.errors.origen = "Debe seleccionar el origen.";
            isValid = false;
        }
        if (!this.model.destino || this.model.destino == '') {
            this.errors.destino = "Debe seleccionar el destino.";
            isValid = false;
        }
        return isValid;
    }
}

