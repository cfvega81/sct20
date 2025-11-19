import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { GenerarComprobanteModel, TipoComprobanteViajeEnum } from "models/comprobantes";

@inject(EventAggregator)
export class SeleccionTipoFacturaViaje implements IStepFlow<GenerarComprobanteModel> {
    name: string = "seleccionTipoFacturaViaje";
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
        return this.model.tipoViaje == TipoComprobanteViajeEnum.Contrarecibos ||
            this.model.tipoViaje == TipoComprobanteViajeEnum.OrdenesTrabajo;
    }

    init(model: GenerarComprobanteModel) {
        this.model = model;
        this.model.tipoViaje = null;
    }

    audienciaContrarecibos() {
        this.model.tipoViaje = TipoComprobanteViajeEnum.Contrarecibos;
        var rq = new MoveAction<GenerarComprobanteModel>();
        rq.from = this.name;
        rq.model = this.model;
        rq.to = "seleccionContrarecibosViaje";
        this.ea.publish(FlowConstants.MOVE2, rq);
    }

    audienciaOrdenesTrabajo() {
        this.model.tipoViaje = TipoComprobanteViajeEnum.OrdenesTrabajo;
        var rq = new MoveAction<GenerarComprobanteModel>();
        rq.from = this.name;
        rq.model = this.model;
        rq.to = "none";
        this.ea.publish(FlowConstants.MOVE2, rq);
    }
}