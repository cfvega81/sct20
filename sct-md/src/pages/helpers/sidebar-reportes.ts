import { inject } from "aurelia-dependency-injection";
import { EventAggregator } from "aurelia-event-aggregator";
import { PLATFORM, useView } from "aurelia-framework";
import { Group, SidebarBase } from "components/sidebar-base";

@useView(PLATFORM.moduleName("./sidebar.html"))
@inject(EventAggregator)
export class SidebarReportes extends SidebarBase {
   constructor(ea: EventAggregator) {
      super(ea);
   }

   init() {
      this.back = {
         title: "Atrás",
         icon: "fa-reply",
         route: "dashboard",
      };

      const group = new Group();
      group.title = "Reportes";
      group.menus.push({
         title: "Relación de cuotas pendiente de pago",
         icon: "fa-bars",
         route: "reports-pending-fees-relation",
      });
      group.menus.push({
         title: "Ingreso por manejo de cuenta",
         icon: "fas fa-file-invoice-dollar",
         route: "reports-incoming-handled-account",
      });

      this.groups.push(group);
   }

   attached() {
      super.attached();
   }
}
