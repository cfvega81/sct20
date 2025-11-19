import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import {
   bindable,
   bindingMode,
   inject,
   observable,
   PLATFORM,
   useView,
} from "aurelia-framework";
import { Socios } from "pages/search/socios";

@useView(PLATFORM.moduleName("./input-group-search-template.html"))
@inject(EventAggregator, DialogService)
export class BuscarSocio {
   placeholder = "Seleccionar socio...";
   ariaLabel = "Busqueda y seleccion de socio";
   value: string;
   @bindable id: string;
   @bindable({ bindingModeBehavior: bindingMode.twoWay })
   @observable
   selected: any;
   @bindable disabled = false;

   constructor(private ea: EventAggregator, private ds: DialogService) {}

   selectedChanged() {
      if (this.selected == null) {
         this.value = null;
      } else {
         this.value = this.selected.razonSocial;
      }
   }

   async buscar() {
      const res = await this.ds
         .open({
            viewModel: Socios,
            model: {},
            lock: false,
         })
         .whenClosed();

      if (res.wasCancelled) {
         return;
      }

      this.selected = res.output;
   }

   limpiar() {
      this.selected = null;
      this.value = null;
   }
}
