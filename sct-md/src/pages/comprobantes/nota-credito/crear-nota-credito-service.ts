/* eslint-disable @typescript-eslint/no-explicit-any */
import { DialogService } from "aurelia-dialog";
import { PLATFORM, autoinject } from "aurelia-framework";
import { CrearNotaCredito } from "./crear-nota-credito";
PLATFORM.moduleName("./crear-nota-credito");

@autoinject
export class CrearNotaCreditoService {
   constructor(private readonly ds: DialogService) {}

   async execute(selected: any): Promise<any> {
      const pageResponse = await this.ds
         .open({
            viewModel: CrearNotaCredito,
            model: selected,
            lock: true,
         })
         .whenClosed();

      return pageResponse.output;
   }
}
