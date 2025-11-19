import { DialogService } from "aurelia-dialog";
import { autoinject } from "aurelia-framework";
import { NotifyComponent } from "../../../components/notify-component";
import { RelacionarViajeCartaporte } from "../relacionar-viaje-cartaporte";

@autoinject
export class RelacionarViajeCartaporteService 
{
   constructor(
      private readonly ds: DialogService, 
      private readonly notify: NotifyComponent
   ){
   }

   async execute(selected: any) {
      try {
         const page = await this.ds.open({
            model: selected,
            lock: true,
            viewModel: RelacionarViajeCartaporte,
         }).whenClosed();
      }
      catch(ex) {
         this.notify.error(ex);
      }
   }
}