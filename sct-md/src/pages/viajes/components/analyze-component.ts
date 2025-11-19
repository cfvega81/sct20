import { DialogService } from "aurelia-dialog";
import { autoinject, PLATFORM } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { WaitComponent } from "components/wait-component";
import { Analyze } from "./analyze";
PLATFORM.moduleName('./analyze');

@autoinject
export class AnalyzeComponent {
    constructor(private ds: DialogService, private wc: WaitComponent, private nc: NotifyComponent) {

    }

    async execute(contrareciboViajeId: number): Promise<boolean> {
        return new Promise<boolean>(async (resolve, reject) => {
            try {
                const page = await this.ds.open({ viewModel: Analyze, model: { contrareciboViajeId }, lock: true }).whenClosed();
                resolve(true);
            } catch (ex) {
                this.nc.error(ex);
                reject(ex);
            }
        });
    }
}