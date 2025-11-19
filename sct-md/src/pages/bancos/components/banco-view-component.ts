import { DialogService } from "aurelia-dialog";
import { NotifyComponent } from "components/notify-component";
import { View } from "../dialogs/view";

export class BancoViewComponent {
    constructor(private dg: DialogService, private notify: NotifyComponent) {

    }

    async execute(id: number) {
        try {
            await this.dg.open({ viewModel: View, model: id, lock: true })
        } catch (error) {
            this.notify.error(error);
        }
    }
}