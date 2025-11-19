import { DialogService } from "aurelia-dialog";
import { autoinject, PLATFORM } from "aurelia-framework";
import { NotifyComponent } from 'components/notify-component';
import { CodigoAdd } from "./codigo-add";
PLATFORM.moduleName("./codigo-add");

@autoinject
export class CodigoAddService {
   constructor(private ds: DialogService, private noty: NotifyComponent) {
      
   }

   async execute(): Promise<number> {
      try {
         const res = await this.ds.open({
            viewModel: CodigoAdd,
            model: {},
            lock: true
         }).whenClosed();

         if (res.output && res.output > 0)
         {
            return res.output;
         }
      } catch (ex) {
         this.noty.error(ex);
      }
      return null;
   }
}
