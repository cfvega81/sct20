import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { PageBase } from "components/page-base";

@inject(EventAggregator, DialogController)
export class Confirmacion extends PageBase
{    
    title: string;
    message: string;

    constructor(ea: EventAggregator, private dc: DialogController) 
    {
        super(ea, true);
    }

    activate(model: ConfirmacionModel) {
        this.title = model.title;
        this.message = model.message;
    }
}

export class ConfirmacionModel
{
    title: string;
    message: string;
}