import { inject } from "aurelia-dependency-injection";
import { DialogController, DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { PageBase } from "components/page-base";
import { CambioRFC, ChangeRfc } from "pages/helpers/changeRfc";
import { ChangeCurp } from "../helpers/changeCurp";

@inject(DialogController, EventAggregator, DialogService)
export class Edit extends PageBase {
   info: any;
   errors: any;
   constructor(
      private dc: DialogController,
      ea: EventAggregator,
      private ds: DialogService
   ) {
      super(ea, true);
   }
   activate(data) {
      const self = this;
      setTimeout(() => {
         self.info = data.info;
         self.errors = data.errors;
      }, 500);
   }

   async changeRfc() {
      try {
         const model = {
            socioId: this.info.socioId,
            rfc: this.info.rfc,
            tipo: CambioRFC.Socio,
         };
         const win = await this.ds
            .open({ viewModel: ChangeRfc, model, lock: true })
            .whenClosed();
         if (win.wasCancelled) {
            return;
         }
         this.dc.cancel();
      } catch (ex) {
         this.notify("alert", ex);
      }
   }

   async changeCurp() {
      try {
         const model = {
            socioId: this.info.socioId,
            curp: this.info.curp,
         };
         const win = await this.ds
            .open({ viewModel: ChangeCurp, model, lock: true })
            .whenClosed();
         if (win.wasCancelled) {
            return;
         }
         this.dc.cancel();
      } catch (ex) {
         this.notify("alert", ex);
      }
   }
}
