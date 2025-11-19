import { DialogService } from "aurelia-dialog";
import { autoinject, PLATFORM } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { TipoPoliza } from "models/liquidaciones";
import { GenerateCheck } from "pages/liquidaciones/dialogs/generate-check";
import { GenerateTransfer } from "../dialogs/generate-transfer";

@autoinject
export class GenerateComponent {

    constructor(private dg: DialogService, private pay: GenerateCheck, private notify: NotifyComponent) {

    }

    async execute(modelo: any, type: TipoPoliza) {
        try {
            switch (type) {
                case TipoPoliza.Cheque:
                    const pageC = await this.dg.open({ viewModel: GenerateCheck, model: modelo, lock: true }).whenClosed();
                    break;
                case TipoPoliza.Transferencia:
                    const pageT = await this.dg.open({ viewModel: GenerateTransfer, model: modelo, lock: true }).whenClosed();
                    break;
                default:
                    break;
            }
        }
        catch (error) {
            this.notify.error(error);
        }
    }
}
