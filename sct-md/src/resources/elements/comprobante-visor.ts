import { DialogService } from "aurelia-dialog";
import { autoinject, bindable } from "aurelia-framework";
import { Ver } from "pages/comprobantes/ver";

@autoinject
export class ComprobanteVisor {
    @bindable model: any;

    constructor(private ds: DialogService) {

    }

    async open() {
        const win = await this.ds.open({
            viewModel: Ver,
            model: this.model.uuid,
            lock: true
        }).whenClosed();
    }
}