import { DialogService } from "aurelia-dialog";
import { autoinject } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { Edit } from "../dialogs/edit";

@autoinject
export class BancoEditComponent {
    constructor(private dg: DialogService, private notify: NotifyComponent) {

    }

    async execute(id: number) {
        try {
            await this.dg.open({ viewModel: Edit, model: id, lock: true }).whenClosed();
        } catch (error) {
            this.notify.error(error);
        }
    }
}