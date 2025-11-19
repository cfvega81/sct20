import { DialogService } from "aurelia-dialog";
import { autoinject, bindable } from "aurelia-framework";
import { ViewsDetails } from "pages/viajes/views-details";

@autoinject
export class ContrareciboViajeVisor {
    @bindable model: any;
    @bindable showReference: boolean = false;

    constructor(private ds: DialogService) {

    }

    async open() {
        const win = await this.ds.open({
            viewModel: ViewsDetails,
            model: this.model,
            lock: true
        }).whenClosed();
    }
}