import { inject } from 'aurelia-dependency-injection';
import { DialogController } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { PageBase } from 'components/page-base';
import { AuthServices } from 'services/auth-services';

@inject(DialogController, AuthServices, EventAggregator)
export class Authorizate extends PageBase {
   info: any;
   errors = [];
   constructor(private dc: DialogController, private svc: AuthServices, ea: EventAggregator) {
      super(ea, true);
   }

   activate(data) {
      this.info = data;
   }

   async ok() {
      this.errors = [];
      let res = await this.svc.authorize(this.info);
      if (res.status) {
         this.dc.ok(res.token);
      } else {
         if (res.data && res.data.errors) {
            this.errors = res.data.errors;
         }
         this.notify('warning', res.message);
      }
   }
}
