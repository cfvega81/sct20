import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Authorizate } from "pages/auth/authorizate";
import { SetPassword } from "pages/auth/set-password";
import { PageBase } from "components/page-base";
import { SettingsServices } from "services/settings-services";
import { Config, Configuration } from "components/config";
import { SetToken } from "pages/auth/set-token";

@inject(EventAggregator, DialogService, SettingsServices, Config)
export class Email extends PageBase {
    readonly tipo: string = "email_config";
    readonly cfg: Configuration;
    modelo: EmailModel;

    constructor(ea: EventAggregator, private ds: DialogService, private settingSvc: SettingsServices, config: Config) {
        super(ea, false);
        this.cfg = config.get();
    }

    get puedeGuardar(): boolean {
        return
    }

    async attached() {
        this.wait(true, "Obteniendo información", "Espere mientras se obtiene la configuración del correo electrónico.")
        var data = await this.settingSvc.get(this.tipo);
        if (data.status) {
            this.modelo = data.data.data.rootElement as EmailModel;
        }
        this.wait(false);
    }

    async guardar() {
        this.modelo.SetPass = false;
        await this.save();
    }

    async setPassword() {
        const res = await this.ds.open({ viewModel: SetPassword, model: { info: {}, errors: [] }, lock: true }).whenClosed();
        if (res.wasCancelled) {
            return;
        }
        this.modelo.SetPass = true;
        this.modelo.Pass = res.output.newPass;
        await this.save();
    }

    async setToken() {
        const res = await this.ds.open({ viewModel: SetToken, model: { info: {}, errors: [] }, lock: true }).whenClosed();
        if (res.wasCancelled) {
            return;
        }
        this.modelo.SetToken = true;
        this.modelo.Token = res.output.newPass;
        await this.save();
    }

    async save() {
        const windows = await this.ds.open({
            viewModel: Authorizate, model: {
                url: this.cfg.apis.settings.updateEmail
            }, lock: true
        }).whenClosed();
        if (!windows.wasCancelled) {
            const response = await this.settingSvc.updateEmail(this.tipo, this.modelo, windows.output);
            if (response.status) {
                this.notify('success', 'Configuración almacenada con éxito.');
            } else {
                this.notify('alert', response.message);
            }
        }
    }
}

class EmailModel {
    Server: string;
    Port: number;
    Auth: boolean;
    User: string;
    Pass: string;
    Token: string;
    IsGmail: string;
    SetPass: boolean;
    SetToken: boolean;
}