import { DialogController } from 'aurelia-dialog';
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { PageBase } from "../../../../components/page-base";

@autoinject
export class CodigoAdd extends PageBase
{
   info: { codigo: number | null };

   constructor(ea: EventAggregator, public dc: DialogController) {
      super(ea, true);
   }

   activate(model: any) {
      this.info = {
         codigo: null
      };
   }
}
