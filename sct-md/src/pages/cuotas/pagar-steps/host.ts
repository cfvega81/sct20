import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { BaseFlow } from "components/flow";
import { PageBase } from "components/page-base";
import { PagarCuotaRequest } from "models/cuotas";

@inject(EventAggregator, DialogController)
export class Host extends PageBase {
    title: string = 'Comprobante fiscal digital';
    okLabel: string = 'Aceptar';
    cancelLabel: string = 'Cerrar';
    flow: BaseFlow<PagarCuotaRequest>;
    model: PagarCuotaRequest;
    bcSteps = [
        { name: "edit", title: "Datos", icon: "edit" },
        { name: "very", title: "Verificación", icon: "tasks" },
        { name: "ennd", title: "Terminar", icon: "flag-checkered" },
    ];

    constructor(ea: EventAggregator, private dc: DialogController) {
        super(ea, true);
    }

    activate(params, routeConfig, navigationInstruction) {
        this.initFlow();
    }

    initFlow() {
        this.flow = new BaseFlow<PagarCuotaRequest>(this);
        this.flow.currentStep = 'datos-cfdi';
        this.flow.steps = ['datos-cfdi', 'verificar', 'finalizar'];
        this.flow.relSteps = {
            "datos-cfdi": "edit",
            "verificar": "very",
            "finalizar": "ennd"
        };
    }

    async ok(model: PagarCuotaRequest) {
        this.dc.ok(model.datosComprobante);
    }

    attached(): void {
        super.attached();
        this.setBreadcrumbs({ steps: this.bcSteps, currentStep: 'edit' });
    }

    detached() {
        this.flow.dispose();
        this.clearBreadcrumbs();
    }
}

