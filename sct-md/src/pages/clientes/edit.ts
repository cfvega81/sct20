import { inject } from 'aurelia-dependency-injection';
import { DialogController, DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { PageBase } from 'components/page-base';
import { CambioRFC, ChangeRfc } from 'pages/helpers/changeRfc';
import { ClienteServices } from 'services/cliente-services';
import { Utilities } from '../../components/utilities';

@inject(DialogController, EventAggregator, ClienteServices, DialogService)
export class Edit extends PageBase {
   info: any;
   errors: any = [];

   constructor(private dc: DialogController, ea: EventAggregator, private clienteSvc: ClienteServices, private ds: DialogService) {
      super(ea, true);
   }

   async activate(data) {
      const self = this;
      this.wait(true, 'Espere por favor', 'Espere mientras se recupera la información del cliente.');
      setTimeout(async () => {
         await this.get(data);
         this.wait(false);
      }, 500);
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

   get canSave(): boolean {
      return true;
   }

   async changeRfc() {
      try {
         const model = {
            clienteId: this.info.clienteId,
            rfc: this.info.rfc,
            tipo: CambioRFC.Cliente
         };
         const win = await this.ds.open({ viewModel: ChangeRfc, model, lock: true }).whenClosed();
         if (win.wasCancelled) {
            return;
         }
         await this.get(this.info.clienteId);

      } catch (ex) {
         this.notify('alert', ex);
      }
   }

   async save() {
      try {
         const data = Utilities.normalizeObject(this.info, 'eMail', 'tokenCreate', 'lastTokenUpdate');
         const res = await this.clienteSvc.update(data);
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
