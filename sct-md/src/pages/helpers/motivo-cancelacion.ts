import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { MotivoCancelacionOption } from "components/motivo-cancelacion-component";
import { PageBase } from "components/page-base";
import { MotivoCancelacionModel } from "models/comprobantes";

@inject(EventAggregator, DialogController)
export class MotivoCancelacion extends PageBase {
    title: string = 'Motivo de Cancelación';
    okLabel: string = 'Aceptar';
    cancelLabel: string = 'Cerrar';
    options: MotivoCancelacionOption;
    info: MotivoCancelacionModel;

    constructor(ea: EventAggregator, private dc: DialogController) {
        super(ea, true);
    }

    activate(params, routeConfig, navigationInstruction) {
        this.options = params;
        this.info = new MotivoCancelacionModel();
    }

    get puedeAceptar(): boolean {
        return this.info.motivo != null && this.info.motivo.length > 10;
    }
}

