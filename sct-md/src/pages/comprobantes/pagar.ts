import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { BaseFlow, FlowConstants, MoveAction } from "components/flow";
import { PagarComprobanteModel } from "models/comprobantes";
import { ClienteServices } from "services/cliente-services";
import { ComprobantesServices } from "services/comprobantes-service";
import { Router } from "aurelia-router";

@inject(EventAggregator, ClienteServices, ComprobantesServices, Router)
export class Pagar extends PageBase {
    flow: BaseFlow<PagarComprobanteModel>;
    model: PagarComprobanteModel;
    steps: { name: string, title: string, icon: string, isBrand?: boolean }[] = [
        { name: "type", title: "Objetivo", icon: "map-signs" },
        { name: "dimm", title: "Dimensión", icon: "cloudsmith", isBrand: true },
        { name: "sele", title: "Selección", icon: "question-circle" },
        { name: "edit", title: "Datos", icon: "edit" },
        { name: "very", title: "Verificación", icon: "tasks" },
        { name: "ennd", title: "Terminar", icon: "flag-checkered" },
    ];

    constructor(ea: EventAggregator, private clienteSvc: ClienteServices, private comprobanteSvc: ComprobantesServices, private router: Router) {
        super(ea, false);
        this.model = new PagarComprobanteModel();
    }

    initFlow() {
        this.flow = new BaseFlow<PagarComprobanteModel>(this);
        this.flow.currentStep = 'home';
        this.flow.steps = ['home', 'seleccion-comprobantes', 'registro-pagos', 'distribucion-pagos', 'validar', 'fin', 'none'];
        this.flow.relSteps = {
            'home': 'type',
            'seleccion-comprobantes': 'sele',
            'registro-pagos': 'edit',
            'distribucion-pagos': 'edit',
            'validar': 'very',
            'fin': 'ennd'
        };
    }

    async activate(params, routeConfig, navigationInstruction) {
        if (params.id) {
            const res = await this.clienteSvc.get(params.id);
            if (!res.status) {
                this.notify('alert', res.message);
                return;
            }
            var self = this;
            setTimeout(() => {
                self.flow.pasos[0].model.cliente = res.data;
                self.next();
            }, 250);
        }
        this.initFlow();
    }

    next() {
        var rq = new MoveAction<PagarComprobanteModel>();
        rq.from = "home";
        rq.model = this.model;
        rq.to = "seleccion-comprobantes";
        this.ea.publish(FlowConstants.MOVE2, rq);
    }

    attached(): void {
        super.attached();
        this.setBreadcrumbs({ steps: this.steps, currentStep: 'type' });
    }

    detached() {
        this.flow.dispose();
        this.clearBreadcrumbs();
    }

    async guardar(modelo: PagarComprobanteModel) {
        this.wait(true, "Pagando comprobantes", "Espere mientras se pagan los comprobantes.");
        try {
            let res = await this.comprobanteSvc.pagar(modelo);
            if (!res.status)
                this.notify('alert', res.message);
            else {
                this.notify('success', res.message);
                this.router.navigateToRoute("facturas");
            }
        } catch (error) {
            this.alert(error);
        }
        this.wait(false);
    }
}