import { ToUpper } from 'components/html-events';
import { DialogController } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-framework';
import { PageBase } from "components/page-base";

@inject(EventAggregator, DialogController)
export class Motivos extends PageBase {
   title: "";
   motivo: string;
   CaseEvent: Function;

   constructor(ea: EventAggregator, private dc: DialogController) {
      super(ea, true);
      this.CaseEvent = ToUpper;
   }

   activate(data) {
      this.title = data.title;
   }

   ok() {
      this.dc.ok(this.motivo);
   }

   get canOk(): boolean {
      return this.motivo && this.motivo.length > 20;
   }
}
