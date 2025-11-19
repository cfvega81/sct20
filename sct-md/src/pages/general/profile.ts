import { EmployeeServices } from 'services/employee-services';
import { AuthServices } from 'services/auth-services';
import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { ChangePassword } from "pages/auth/change-password";
import { DialogService } from "aurelia-dialog";
import { PageBase } from 'components/page-base';
import { FloatControlOptions } from 'pages/helpers/float-control';
const textHelp = require("helps/profile.md").default;

@inject(DialogService, EventAggregator, EmployeeServices, AuthServices)
export class Profile extends PageBase {
    info: any;

    constructor(private dialogService: DialogService, ea: EventAggregator, private employeeSVC: EmployeeServices, private authSvc: AuthServices) {
        super(ea);
        (async _ => {
            await this.init();
        })();

    }

    async init() {
        this.wait(true, "Obteniendo información", "Espere mientras se obtiene su perfil.")
        var data = await this.employeeSVC.current()
        this.info = data.data;
        this.wait(false);
    }

    activate() {
        var fo = new FloatControlOptions();
        fo.canExecute = this.canSave;
        fo.showCancel = false;
        fo.isActive = true;
        fo.ok = this.ok;
        fo.textOk = "Actualizar";
        fo.context = this;
        this.setActions(fo)
        this.setHelp(textHelp);
    }

    deactivate() {
        this.clearActions();
        this.clearHelp();
    }

    canSave(): boolean {
        return true;
    }

    async ok() {
        this.clearErrors();
        this.wait(true, "Actualizando...", "Espere mientras se actualiza su perfil.")
        var res = await this.employeeSVC.update(this.info);
        this.wait(false);
        if (res.status) {
            this.ea.publish('notify', {
                type: 'success',
                message: 'Perfil actualizado.'
            });
        } else {
            this.setErrors(res);
        }
    }

    async changePassword() {
        let passwordInfo = {
            info: {},
            errors: null
        };

        while (true) {
            var dialog_result = await this.dialogService.open({ viewModel: ChangePassword, model: passwordInfo, lock: true }).whenClosed();
            if (dialog_result.wasCancelled) {
                break;
            }

            this.wait(true, "Actualizando...", "Espere mientras se actualiza su contraseña.")
            passwordInfo.errors = null;
            var response = await this.authSvc.changePassword(passwordInfo.info);
            this.wait(false)

            if (response.status) {
                this.notify('success', 'Contraseña actualizada.');
                break;
            } else if (response.data && response.data.errors) {
                passwordInfo.errors = response.data.errors;
            } else {
                this.notify('warning', response.message);
                break;
            }
        }
    }

    onError(error) {
        this.ea.publish('notify', {
            type: 'error',
            message: error.statusText
        });
    }
}
