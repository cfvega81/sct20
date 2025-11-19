import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { GenerarComprobanteModel, ModoComprobanteEnum } from "models/comprobantes";

@inject(EventAggregator)
export class SeleccionModoFacturacionViaje implements IStepFlow<GenerarComprobanteModel> {
    name: string = "seleccionModoFacturacionViaje";
    errorMessage: string;
    model: GenerarComprobanteModel;
    subs: Subscription;

    constructor(private ea: EventAggregator) {
        this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
        var rq = new RegisterAction<GenerarComprobanteModel>();
        rq.flow = this;
        ea.publish(FlowConstants.REGISTER, rq);
    }

    detached() {
        this.subs.dispose();
    }

    validate(): boolean {
        return this.model.modo == ModoComprobanteEnum.ComprobanteIndividual ||
            this.model.modo == ModoComprobanteEnum.ComprobanteUnico;
    }

    init(model: GenerarComprobanteModel) {
        this.model = model;
        this.model.modo = null;
    }

    modoIndividual() {
        this.model.modo = ModoComprobanteEnum.ComprobanteIndividual;
        var rq = new MoveAction<GenerarComprobanteModel>();
        rq.from = this.name;
        rq.model = this.model;
        rq.to = "datos";
        this.ea.publish(FlowConstants.MOVE2, rq);
    }

    modoUnico() {
        this.model.modo = ModoComprobanteEnum.ComprobanteUnico;
        var rq = new MoveAction<GenerarComprobanteModel>();
        rq.from = this.name;
        rq.model = this.model;
        rq.to = "datos";
        this.ea.publish(FlowConstants.MOVE2, rq);
    }
}