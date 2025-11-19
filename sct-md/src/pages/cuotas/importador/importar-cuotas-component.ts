import { DialogService } from "aurelia-dialog";
import { autoinject, PLATFORM } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { WaitComponent } from "components/wait-component";
import { Index } from "./index";
PLATFORM.moduleName('./index');

@autoinject
export class ImportarCuotasComponent {

    constructor(private ds: DialogService, private wc: WaitComponent, private nc: NotifyComponent) {

    }

    async execute(): Promise<any> {
        return new Promise<any>(async (resolve, reject) => {
            try {
                const page = await this.ds.open({
                    viewModel: Index,
                    model: {},
                    lock: true
                }).whenClosed();
                resolve(true);
            }
            catch (ex) {
                this.nc.error(ex);
                reject(ex);
            } finally {
            }
        });
    }
}