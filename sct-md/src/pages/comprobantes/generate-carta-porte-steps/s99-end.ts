import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FinishAction, FlowConstants, IStepFlow, RegisterAction } from "components/flow";
import { GenerarCartaPorteModel } from "models/comprobantes";

@inject(EventAggregator)
export class S99End implements IStepFlow<GenerarCartaPorteModel> {
    title = "Aceptar la generación del Comprobante de Ingreso con Carta Porte";
    name = "end";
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
        this.model = model;
    }

    detached() {
        this.subs.dispose();
    }

    validate(): boolean {
        return true;
    }

    next() {
        const fa = new FinishAction<GenerarCartaPorteModel>();
        fa.model = this.model;
        fa.action = "generar";
        this.ea.publish(FlowConstants.FINISH, fa);
    }
}
