import { DialogService } from "aurelia-dialog";
import { autoinject, bindable, bindingMode } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { WaitComponent } from "components/wait-component";
import { NotasCredito } from "pages/search/notas-credito";
import { ComprobantesServices } from "services/comprobantes-service";

@autoinject
export class CfvSearchCreditNotes {
   folioNC = "";
   @bindable({ defaultBindingMode: bindingMode.twoWay }) info;

   constructor(
      private readonly ds: DialogService,
      private readonly cfdiSvc: ComprobantesServices,
      private readonly wait: WaitComponent,
      private readonly notify: NotifyComponent
   ) {}

   async search(evt) {
      if (evt.keyCode === 13) {
         try {
            this.wait.on(
               "Buscando notas de crédito",
               "Espere mientras se realiza la busqueda de las notas de crédito"
            );
            const response = await this.cfdiSvc.buscarNC({
               folioNC: this.folioNC,
            });
            if (response.status && response.data.length) {
               this.info = response.data[0];
               this.folioNC = this.info.folio;
               return;
            }
            this.notify.error(response.message);
         } finally {
            this.wait.off();
         }
      }
      return evt;
   }

   async openSearch() {
      const pageResult = await this.ds
         .open({
            viewModel: NotasCredito,
            lock: true,
         })
         .whenClosed();

      if (!pageResult.wasCancelled) {
         this.info = pageResult.output;
         this.folioNC = pageResult.output.folio;
      }
   }
}
