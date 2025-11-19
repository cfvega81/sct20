import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { BancoServices } from "services/banco-services";
import { RegistrarBancoModel } from "types";
import { ToUpper } from 'components/html-events'

@autoinject
export class Add extends PageBase {
    title: string = 'Agregar banco...';
    okLabel: string = 'Registrar banco';
    cancelLabel: string = 'Cerrar';
    model: RegistrarBancoModel;
    CaseEvent: Function = ToUpper;

    constructor(ea: EventAggregator, private dc: DialogController, private bancoSvc: BancoServices) {
        super(ea, true);
    }

    activate(params, routeConfig, navigationInstruction) {
        this.model = { nombre: null, cuenta: null };
    }

    attached(): void {
        super.attached();
    }

    deactivate(): void {
        super.deactivate();
    }

    async ok() {
        this.wait(true, "Registrando banco", "Espere mientras se registra el banco");
        try {
            const res = await this.bancoSvc.register(this.model);
            if (!res.status) {
                this.warning(res.message);
                if (res.data.errors) {
                    this.errors = res.data.errors;
                }
                return;
            }
            this.success(res.message);
            this.dc.ok();
        } catch (error) {
            this.alert(error);
        } finally {
            this.wait(false);
        }
    }
}

