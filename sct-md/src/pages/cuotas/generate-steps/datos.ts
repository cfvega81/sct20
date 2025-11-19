import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { CurrencyHandler } from "components/html-events";
import { CuotaPeriodo, GenerarCuotaModel } from "models/cuotas";
import moment from "moment";

@inject(EventAggregator)
export class Datos implements IStepFlow<GenerarCuotaModel> {
   name = "datos";
   errorMessage: string;
   model: GenerarCuotaModel;
   subs: Subscription;
   importe: CurrencyHandler;

   constructor(private ea: EventAggregator) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarCuotaModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
      this.importe = new CurrencyHandler(this, async value => {
         this.model.importe = value;
      }, 18, 2, '$0,0.');
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      if (this.model.tipo == null) {
         this.errorMessage = "No ha especificado tipo de cuota.";
         return false;
      }

      if (this.model.periodo == null) {
         this.errorMessage = "No ha especificado el tipo de fecha.";
         return false;
      }

      if (this.model.fechaInicial == null) {
         this.errorMessage = "No ha especificado la fecha inicial de aplicación de la cuota.";
         return false;
      }

      if (this.model.periodo == CuotaPeriodo.Rango_Fechas && this.model.fechaFinal == null) {
         this.errorMessage = "No ha especificado la fecha final de aplicación de la cuota.";
         return false;
      }

      if (this.model.periodo == CuotaPeriodo.Rango_Fechas) {
         const fini = moment(this.model.fechaInicial);
         const ffin = moment(this.model.fechaFinal);

         if (ffin.isSame(fini) || ffin.isBefore(fini)) {
            this.errorMessage = "La fecha final debe ser mayor que la fecha inicial.";
            return false;
         }
      }

      if (this.model.concepto == null) {
         this.errorMessage = "No ha especificado concepto de la cuota.";
         return false;
      }

      if (this.model.importe == null || this.model.importe == 0) {
         this.errorMessage = "No ha especificado el importe de la cuota.";
         return false;
      }

      return true;
   }

   init(model: GenerarCuotaModel) {
      this.model = model;
      this.model.tipo = null;
   }

   next() {
      const rq = new MoveAction<GenerarCuotaModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "verificar";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
