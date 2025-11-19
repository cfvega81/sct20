import { DialogService } from "aurelia-dialog";
import { autoinject } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { Activate } from "../dialogs/activate";

@autoinject
export class BancoActivateComponent {
    constructor(private dg: DialogService, private notify: NotifyComponent) {

    }

    async execute(id: number) {
        try {
            await this.dg.open({ viewModel: Activate, model: id, lock: true }).whenClosed();
        } catch (error) {
            this.notify.error(error);
        }
    }
}