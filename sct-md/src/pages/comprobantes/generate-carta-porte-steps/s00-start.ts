import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { GenerarCartaPorteModel } from "models/comprobantes";

@inject(EventAggregator)
export class S00Start implements IStepFlow<GenerarCartaPorteModel> {
    title = "Generación de Comprobante de Ingreso con Carta Porte";
    name = "start";
    errorMessage = "";
    model: GenerarCartaPorteModel;
    subs: Subscription;

    constructor(private ea: EventAggregator) {
        this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
        const rq = new RegisterAction<GenerarCartaPorteModel>();
        rq.flow = this;
        ea.publish(FlowConstants.REGISTER, rq);
    }

    init(model: GenerarCartaPorteModel) {
        this.model = new GenerarCartaPorteModel();
    }

    detached() {
        this.subs.dispose();
    }

    validate(): boolean {
        return true;
    }

    next() {
        const rq = new MoveAction<GenerarCartaPorteModel>();
        rq.ver = '2';
        rq.from = this.name;
        rq.model = this.model;
        rq.to = "s01-selection-customer";
        this.ea.publish(FlowConstants.MOVE2, rq);
    }
}
