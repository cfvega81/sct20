import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { Group, SidebarBase } from 'components/sidebar-base';
import { PLATFORM, useView } from 'aurelia-framework';


@useView(PLATFORM.moduleName('./sidebar.html'))
@inject(EventAggregator)
export class SidebarCatalogos extends SidebarBase {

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
      group.title = "Catálogos"
      group.menus.push({
         title: "Concesiones",
         icon: "fa-id-card",
         route: "concesiones"
      });
      group.menus.push({
         title: "Camiones",
         icon: "fa-truck",
         route: "camiones"
      });
      group.menus.push({
         title: "Bancos",
         icon: "fa-university",
         route: "bancos"
      });
      group.menus.push({
         title: "Socios",
         icon: "fa-handshake",
         route: "socios"
      });
      group.menus.push({
         title: "Clientes",
         icon: "fa-user-friends",
         route: "clientes"
      });
      this.groups.push(group);
   }

   attached() {
      super.attached();
   }
}
