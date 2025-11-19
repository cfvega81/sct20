import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { Group, SidebarBase } from 'components/sidebar-base';
import { PLATFORM, useView } from 'aurelia-framework';
import { Router } from 'aurelia-router';

@useView(PLATFORM.moduleName('./sidebar-back.html'))
@inject(EventAggregator, Router)
export class SidebarOperacion extends SidebarBase {

   constructor(ea: EventAggregator, private router: Router) {
      super(ea);
   }

   init() {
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

   goBack() {
      this.router.history.navigateBack();
   }

   attached() {
      super.attached();
   }
}
