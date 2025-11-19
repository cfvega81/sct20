import { DialogService } from "aurelia-dialog";
import { inject, PLATFORM } from "aurelia-framework";
import { Authorizate } from "pages/auth/authorizate";
import { AuthServices } from "services/auth-services";
import { NotifyComponent } from "./notify-component";
import { WaitComponent } from "./wait-component";
PLATFORM.moduleName("./notify-component");
PLATFORM.moduleName("./wait-component");

@inject(AuthServices, NotifyComponent, WaitComponent, DialogService)
export class AuthorizationComponent {
    constructor(private authSvc: AuthServices, private notify: NotifyComponent, private wait: WaitComponent, private ds: DialogService) {

    }

    async requestAuthorize(url: string, message: string, callback: Function) {
        const response = await this.authSvc.requestAuthorize({ url, message });
        if (!response.status) {
            this.notify.warning(response.message);
            return;
        }
        callback(response.data);
    }

    async requestAuthorizeAsync(url: string, message: string): Promise<any> {
        return new Promise<any>(async (res, rej) => {
            try {
                const response = await this.authSvc.requestAuthorize({ url, message });
                if (!response.status) {
                    this.notify.warning(response.message);
                    return;
                }
                res(response.data);
            }
            catch (ex) {
                rej(ex);
            }
        });
    }


    async authorize(url: string, callback: Function) {
        const page = await this.ds.open({ viewModel: Authorizate, model: { url }, lock: true }).whenClosed();
        if (page.wasCancelled) {
            this.notify.info('Autorización cancelada por usuario.');
            return;
        }
        callback(page.output);
    }
}