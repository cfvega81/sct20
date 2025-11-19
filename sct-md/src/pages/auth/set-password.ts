import { DialogController } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-framework';
import { PageBase } from 'components/page-base';

@inject(EventAggregator, DialogController)
export class SetPassword extends PageBase {
   model: any;
   errors: any;

   constructor(ea: EventAggregator, private controller: DialogController) {
      super(ea, true);
   }

   activate(model) {
      this.model = model.info;
      this.errors = model.errors;
   }

   ok() {
      if (this.isEmpty(this.model.newPass) || this.isEmpty(this.model.valPass)) {
         this.notify('warning', 'Debe especificar tanto la contraseña como su confirmación');
         return;
      }

      if (this.model.newPass !== this.model.valPass) {
         this.notify('warning', 'Las contraseñas no coinciden.');
         return;
      }

      this.controller.ok(this.model);
   }
}
