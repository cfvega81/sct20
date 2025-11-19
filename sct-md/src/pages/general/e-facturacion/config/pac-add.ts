import { DialogController, DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { PageBase } from 'components/page-base';
import { SetPassword } from 'pages/auth/set-password';

@inject(EventAggregator, DialogController, DialogService)
export class PacAdd extends PageBase {
   info: any;

   constructor(ea: EventAggregator, private dc: DialogController, private ds: DialogService) {
      super(ea, true);
   }

   activate(data: any) {
      this.info = data;
   }

   ok() {
      this.dc.ok(this.info);
   }

   async establecerContrasena() {
      const res = await this.ds.open({ viewModel: SetPassword, model: { info: {}, errors: [] }, lock: true }).whenClosed();
      if (!res.wasCancelled) {
         if (res.output.newPass == res.output.valPass) {
            this.info.pass = res.output.newPass;
         }
      }
   }
}
