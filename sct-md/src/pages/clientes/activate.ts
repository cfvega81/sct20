import { inject } from 'aurelia-dependency-injection';
import { DialogController } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { PageBase } from 'components/page-base';
import { ClienteServices } from 'services/cliente-services';

@inject(DialogController, EventAggregator, ClienteServices)
export class Activate extends PageBase {
   info: any;

   constructor(private dc: DialogController, ea: EventAggregator, private clienteSvc: ClienteServices) {
      super(ea, true);
   }

   async activate(data) {
      await this.get(data);
   }

   async get(id) {
      try {
         const res = await this.clienteSvc.get(id);
         if (!res.status) {
            this.notify('warning', res.message);
            return;
         }
         this.info = res.data;
      }
      catch (ex) {
         this.notify('alert', ex);
      }
   }

   async ok() {
      try {
         const res = await this.clienteSvc.activate(this.info.clienteId);
         if (!res.status) {
            this.notify('warning', res.message);
            if (res.data && res.data.errors) {
               this.errors = res.data.errors;
            }
            return;
         }
         this.notify('success', res.message);
         this.dc.ok();
      }
      catch (ex) {
         this.notify('alert', ex);
      }
   }
}
