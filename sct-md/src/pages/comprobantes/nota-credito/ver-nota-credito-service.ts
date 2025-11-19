/* eslint-disable @typescript-eslint/no-explicit-any */
import { DialogService } from "aurelia-dialog";
import { PLATFORM, autoinject } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { WaitComponent } from "components/wait-component";
import { VerNotaCredito } from "./ver-nota-credito";
PLATFORM.moduleName("./ver-nota-credito");

@autoinject
export class VerNotaCreditoService {
   constructor(
      private readonly ds: DialogService,
      private readonly wc: WaitComponent,
      private readonly nc: NotifyComponent
   ) {}

   async execute(selected: any): Promise<any> {
      const pageResponse = await this.ds
         .open({
            viewModel: VerNotaCredito,
            model: selected,
            lock: true,
         })
         .whenClosed();

      return pageResponse.output;
   }
}
