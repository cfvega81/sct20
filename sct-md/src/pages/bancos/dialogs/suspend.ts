import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { BancoServices } from "services/banco-services";

@autoinject
export class Suspend extends PageBase {
    title: string = 'Suspender banco...';
    okLabel: string = 'Suspender banco';
    cancelLabel: string = 'Cerrar';
    model: any;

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

    async ok() {
        this.wait(true, "Suspendiendo banco", "Espere mientras se suspende el banco.");
        try {
            const res = await this.bancoSvc.suspend(this.model.bancoId);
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

