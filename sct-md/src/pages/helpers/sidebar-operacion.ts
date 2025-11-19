import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { Group, SidebarBase } from 'components/sidebar-base';
import { PLATFORM, useView } from 'aurelia-framework';

@useView(PLATFORM.moduleName('./sidebar.html'))
@inject(EventAggregator)
export class SidebarOperacion extends SidebarBase {

   constructor(ea: EventAggregator) {
      super(ea);
   }

   init() {
      this.back = {
         title: "Atrás",
         icon: "fa-reply",
         route: "dashboard"
      };

      const group = new Group();
      group.title = "Operación"
      group.menus.push({
         title: "Cuotas",
         icon: "fa-receipt",
         route: "cuotas"
      });
      group.menus.push({
         title: "Viajes",
         icon: "fa-route",
         route: "viajes"
      });
      group.menus.push({
         title: "Facturación",
         icon: "fa-file-invoice-dollar",
         route: "facturas"
      });
      group.menus.push({
         title: "Liquidaciones",
         icon: "fa-hand-holding-usd",
         route: "liquidaciones"
      });

      const group2 = new Group();
      group2.title = "Administración";
      group2.menus.push({
         title: "Caja",
         icon: "fa-cash-register",
         route: "cajas"
      });
      this.groups.push(group);
      this.groups.push(group2);
   }

   attached() {
      super.attached();
   }
}
