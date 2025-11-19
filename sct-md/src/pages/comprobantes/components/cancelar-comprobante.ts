import { autoinject } from "aurelia-framework";
import { NotifyComponent } from "../../../components/notify-component";
import { WaitComponent } from "../../../components/wait-component";
import { ComprobantesServices } from "../../../services/comprobantes-service";

@autoinject
export class CancelarComprobante {
   constructor(
      private readonly service: ComprobantesServices,
      private readonly notify: NotifyComponent,
      private readonly wait: WaitComponent
   ) {}

   async execute(model: any): Promise<any> {
      return new Promise((resolve, reject) => {
         this.notify.confirm(
            `Estas a punto de reintentar la cancelación del comprobante ${model.folio}`,
            "¿Deseas continuar?",
            async () => {
               try {
                  this.wait.on(
                     "Reintentar cancelación de comprobante",
                     "Espere mientras se reintenta la cancelación del comprobante."
                  );

                  const res = await this.service.retryCancel(model.uuid);

                  if (!res.status) {
                     this.notify.warning(res.message);
                  } else {
                     this.notify.success(res.message);
                  }
                  resolve(res);
               } catch (error) {
                  this.notify.error(error);
                  reject(error);
               } finally {
                  this.wait.off();
               }
            }, () => true
         );
      });
   }
}
