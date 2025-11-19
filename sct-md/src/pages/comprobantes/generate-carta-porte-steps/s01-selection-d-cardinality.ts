import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "../../../components/flow";
import { GenerarCartaPorteModel, TipoCardinalidadCartaPorte, TipoGeneracionCartaPorte } from "../../../models/comprobantes";

@autoinject
export class S01SelectionDCardinality implements IStepFlow<GenerarCartaPorteModel>
{
   title = "Cardinalidad de Carta Porte";
   name = "s01-selection-d-cardinality";
   errorMessage: "No ha seleccionado el tipo de cardinalidad.";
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
      return this.model.cardinalidad == TipoCardinalidadCartaPorte.Multiple || 
             this.model.cardinalidad == TipoCardinalidadCartaPorte.Simple;
   }

   init(model: GenerarCartaPorteModel, parameters?: { [key: string]: any; }) {
      this.model = model;
      this.model.cardinalidad = null;
   }

   simple() {
      if (this.model.cardinalidad != TipoCardinalidadCartaPorte.Simple) {
         this.model.viajes = [];
      }
      this.model.cardinalidad = TipoCardinalidadCartaPorte.Simple;
      const rq = new MoveAction<GenerarCartaPorteModel>();
      rq.ver = '2';
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "s01-selection-type";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   multiple() {
      if (this.model.cardinalidad != TipoCardinalidadCartaPorte.Multiple) {
         this.model.viajes = [];
      }
      this.model.cardinalidad = TipoCardinalidadCartaPorte.Multiple;
      const rq = new MoveAction<GenerarCartaPorteModel>();
      rq.ver = '2';
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "s01-selection-type";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   detached() {
      this.subs.dispose();
   }
}
