import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { PageBase } from "components/page-base";

@inject(EventAggregator, DialogController)
export class LoadFile extends PageBase {
    info: any;
    fileSelected: string;
    files = null;

    constructor(ea: EventAggregator, private dc: DialogController) {
        super(ea, true);
    }

    activate(params, routeConfig, navigationInstruction) {
        this.info = params;
    }
}