import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { GenerarCartaPorteModel } from "models/comprobantes";

@inject(EventAggregator)
export class S01SelectionCustomer implements IStepFlow<GenerarCartaPorteModel> {
    title = "Selección de cliente";
    name = "s01-selection-customer";
    errorMessage = "No ha seleccionado al cliente que se le va facturar.";
    model: GenerarCartaPorteModel;
    subs: Subscription;
    cliente: any;

    constructor(private ea: EventAggregator) {
        this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
        const rq = new RegisterAction<GenerarCartaPorteModel>();
        rq.flow = this;
        ea.publish(FlowConstants.REGISTER, rq);
    }

    init(model: GenerarCartaPorteModel) {
        this.model = model;
    }

    validate(): boolean {
        this.model.clienteId = undefined;
        this.model.cliente = undefined;
        if (this.cliente != null) {
            this.model.clienteId = this.cliente.clienteId;
            this.model.cliente = `${this.cliente.razonSocial} (${this.cliente.rfc})`;
        }
        return this.model.clienteId > 0;
    }

    next() {
        const rq = new MoveAction<GenerarCartaPorteModel>();
        rq.ver = '2';
        rq.from = this.name;
        rq.model = this.model;
        rq.to = "s01-selection-d-cardinality";
        this.ea.publish(FlowConstants.MOVE2, rq);
    }

    detached() {
        this.subs.dispose();
    }
}
