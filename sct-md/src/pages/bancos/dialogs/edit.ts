import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { ToUpper } from "components/html-events";
import { PageBase } from "components/page-base";
import { BancoServices } from "services/banco-services";

@autoinject
export class Edit extends PageBase {
    title: string = 'Editar banco...';
    okLabel: string = 'Actualizar banco';
    cancelLabel: string = 'Cerrar';
    model: any;
    errors: any;
    CaseEvent: Function = ToUpper;

    constructor(ea: EventAggregator, private dc: DialogController, private bancoSvc: BancoServices) {
        super(ea, true);
    }

    async activate(params, routeConfig, navigationInstruction) {
        this.wait(true, "Obteniendo información", "Espere mientras se obtiene la información del registro seleccionado.");
        const response = await this.bancoSvc.get(params);
        if (response.status) {
            this.model = response.data;
        }
        this.wait(false);
    }

    attached(): void {
        super.attached();
    }

    deactivate(): void {
        super.deactivate();
    }

    async ok() {
        this.wait(true, "Actualizando banco", "Espere mientras se actualiza los datos del registro.");
        try {
            const res = await this.bancoSvc.update(this.model);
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

