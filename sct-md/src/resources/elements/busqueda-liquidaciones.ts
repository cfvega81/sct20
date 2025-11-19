import { autoinject, bindable, bindingMode } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { WaitComponent } from "components/wait-component";
import { BusquedaLiquidacionesModel } from "models/liquidaciones";
import { LiquidacionesServices } from "services/liquidaciones-services";

@autoinject
export class BusquedaLiquidaciones {
   model: BusquedaLiquidacionesModel;
   @bindable({ defaultBindingMode: bindingMode.twoWay }) items: any[];

   constructor(
      private liquidacionesSvc: LiquidacionesServices,
      private wait: WaitComponent,
      private notify: NotifyComponent
   ) {
      this.model = {};
   }

   async execute() {
      try {
         this.wait.on(
            "Busqueda de liquidaciones",
            "Espere mientras se buscan las liquidaciones"
         );

         if (this.model.socio) {
            this.model.socio.socioId = this.model.socio.id;
         }

         var response = await this.liquidacionesSvc.search(this.model);
         if (response.status) {
            this.notify.success(
               `Se terminó la busqueda con ${response.data.length} resultados.`
            );
            this.items = response.data;
            return;
         }
         this.notify.warning(response.message);
      } catch (error) {
         this.notify.error(error);
      } finally {
         this.wait.off();
      }
   }
}
