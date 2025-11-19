import { DialogService } from "aurelia-dialog";
import { autoinject } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { Suspend } from "../dialogs/suspend";

@autoinject
export class BancoSuspendComponent {
    constructor(private dg: DialogService, private notify: NotifyComponent) {

    }

    async execute(id: number) {
        try {
            await this.dg.open({ viewModel: Suspend, model: id, lock: true }).whenClosed();
        } catch (error) {
            this.notify.error(error);
        }
    }
}