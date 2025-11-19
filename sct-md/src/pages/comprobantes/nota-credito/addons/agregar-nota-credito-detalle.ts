import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { CurrencyHandler } from "components/html-events";
import { PageBase } from "components/page-base";
import { AgregarNotaCreditoDetalleModel } from "models/comprobantes";

@autoinject
export class AgregarNotaCreditoDetalle extends PageBase {
   info: AgregarNotaCreditoDetalleModel;
   importe: CurrencyHandler;
   errors: { description?: string; importe?: string } = {};

   constructor(ea: EventAggregator, private readonly dc: DialogController) {
      super(ea, true);
      this.info = new AgregarNotaCreditoDetalleModel();
      this.importe = new CurrencyHandler(
         this,
         (value) => {
            this.info.importe = value;
         },
         18,
         4
      );
   }

   ok() {
      if (!this.isValid()) {
         this.dc.close(true, this.info);
      }
   }

   isValid(): boolean {
      this.errors = {};
      let valid = true;
      if (this.info.descripcion) {
         this.errors.description = "La descripción es obligatoria.";
         valid = false;
      }
      if (this.info.importe) {
         this.errors.importe = "El importe es obligatorio.";
         valid = false;
      }
      return valid;
   }

   get canAdd(): boolean {
      return this.info.descripcion && this.info.importe > 0;
   }
}
