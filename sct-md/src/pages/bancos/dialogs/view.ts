import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { PageBase } from "components/page-base";

@inject(EventAggregator, DialogController)
export class View extends PageBase {
    title: string = '';
    okLabel: string = 'Aceptar';
    cancelLabel: string = 'Cerrar';
    constructor(ea: EventAggregator, private dc: DialogController) {
        super(ea, true);
    }
}

