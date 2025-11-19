import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { PageBase } from "components/page-base";

@autoinject
export class Generales extends PageBase {
   catSelected = "";
   verSelected = null;

   constructor(ea: EventAggregator) {
      super(ea);
   }
}
