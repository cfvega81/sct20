import { DialogService } from "aurelia-dialog";
import { PLATFORM, autoinject } from "aurelia-framework";
import { AgregarNotaCreditoDetalleModel } from "models/comprobantes";
import { AgregarNotaCreditoDetalle } from "./agregar-nota-credito-detalle";
PLATFORM.moduleName("./agregar-nota-credito-detalle");

@autoinject
export class AgregarNotaCreditoDetalleService {
   constructor(private readonly ds: DialogService) {}

   async execute(): Promise<AgregarNotaCreditoDetalleModel> {
      const response = await this.ds
         .open({
            viewModel: AgregarNotaCreditoDetalle,
            lock: true,
         })
         .whenClosed();

      return response.output;
   }
}
