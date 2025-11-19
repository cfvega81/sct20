import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "../../../components/flow";
import { GenerarCartaPorteModel, TipoCardinalidadCartaPorte, TipoGeneracionCartaPorte } from "../../../models/comprobantes";

@autoinject
export class S01SelectionType implements IStepFlow<GenerarCartaPorteModel>
{
   title = "Tipo de generación de Carta Porte";
   name = "s01-selection-type";
   errorMessage: "No ha seleccionado el tipo de generación de carta porte.";
   model: GenerarCartaPorteModel;
   subs: Subscription;

   constructor(private ea: EventAggregator)
   {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarCartaPorteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   validate(): boolean {
      return this.model.tipoGeneracion == TipoGeneracionCartaPorte.ConViaje || 
             this.model.tipoGeneracion == TipoGeneracionCartaPorte.SinViaje;
   }

   init(model: GenerarCartaPorteModel, parameters?: { [key: string]: any; }) {
      this.model = model;
      this.model.tipoGeneracion = null;
   }

   conViaje() {
      this.model.tipoGeneracion = TipoGeneracionCartaPorte.ConViaje;
      const rq = new MoveAction<GenerarCartaPorteModel>();
      rq.ver = '2';
      rq.from = this.name;
      rq.model = this.model;
      rq.to = this.model.cardinalidad === TipoCardinalidadCartaPorte.Simple ? "s02-selection-travel" : "s02-selection-travels";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   sinViaje() {
      this.model.tipoGeneracion = TipoGeneracionCartaPorte.SinViaje;
      const rq = new MoveAction<GenerarCartaPorteModel>();
      rq.ver = '2';
      rq.from = this.name;
      rq.model = this.model;
      rq.to = this.model.cardinalidad === TipoCardinalidadCartaPorte.Simple ? "s02-data-travel" : "s02-data-travels";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   detached() {
      this.subs.dispose();
   }
}
