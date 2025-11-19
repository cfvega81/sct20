import { DialogService } from "aurelia-dialog";
import { autoinject, PLATFORM } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { WaitComponent } from "components/wait-component";
import { Asociacion } from "./asociacion";
import { Visor } from "./visor";
PLATFORM.moduleName("./asociacion");
PLATFORM.moduleName("./visor");

@autoinject
export class VisorCuotasComponent {

    constructor(private ds: DialogService, private wc: WaitComponent, private nc: NotifyComponent) {

    }

    async execute(selected: any): Promise<any> {
        return new Promise<any>(async (resolve, reject) => {
            try {
                const page = await this.ds.open({
                    viewModel: Visor,
                    model: selected,
                    lock: true
                }).whenClosed();
                if (!page.wasCancelled) {
                    const page2 = await this.ds.open({
                        viewModel: Asociacion,
                        model: {
                            socio: selected,
                            cuotas: page.output,
                        },
                        lock: true
                    }).whenClosed();
                    resolve(page2.output);
                    return;
                }
                resolve(false);
            }
            catch (ex) {
                this.nc.error(ex);
                reject(ex);
            } finally {
            }
        });
    }
}