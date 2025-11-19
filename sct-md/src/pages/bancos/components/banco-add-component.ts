import { DialogService } from "aurelia-dialog";
import { autoinject } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { Add } from "../dialogs/add";

@autoinject
export class BancoAddComponent {
    constructor(private dg: DialogService, private notify: NotifyComponent) {

    }

    execute(): Promise<any> {
        var self = this;
        return new Promise(async (resolve, reject) => {
            try {
                await self.dg.open({ viewModel: Add, model: {}, lock: true }).whenClosed();
                resolve(null);
            } catch (error) {
                self.notify.error(error);
                reject(error);
            }
        });
    }
}