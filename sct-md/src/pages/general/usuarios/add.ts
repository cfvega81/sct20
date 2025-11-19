import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { EmployeeServices } from 'services/employee-services';
import { Router } from 'aurelia-router';
import { PageBase } from 'components/page-base';
const textHelp = require("../../../helps/users-add.md").default;

@inject(Router, EventAggregator, EmployeeServices)
export class Index extends PageBase {
    info: any;

    constructor(private router: Router, ea: EventAggregator, private emplSvc: EmployeeServices) {
        super(ea);
        this.info = {};
    }

    wait(state: boolean, title?: string, comment?: string) {
        this.ea.publish("wait", {
            isVisible: state, title, comment
        });
    }

    activate() {
        this.ea.publish("float-action", {
            showCancel: false,
            isActive: true,
            textOk: "Registrar",
            context: this,
            ok: this.ok,
            canExecute: this.canSave
        });
        this.ea.publish("show-help", { textHelp: textHelp });
    }

    deactivate() {
        this.ea.publish("float-action-destroy", {});
        this.ea.publish("destroy-help");
    }

    canSave(): boolean {
        return true;
    }

    async ok() {
        this.clearErrors();

        this.wait(true, "Registrando...", "Espere mientras se registra al nuevo empleado.");
        var data = await this.emplSvc.register(this.info);
        this.wait(false);

        if (data.status) {
            this.ea.publish('notify', {
                type: 'success',
                message: 'Empleado registrado.'
            });
            this.info = null;
            this.router.navigateToRoute('usuarios');
        } else {
            this.setErrors(data);
        }
    }

}
