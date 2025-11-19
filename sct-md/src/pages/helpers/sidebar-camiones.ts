import { inject } from "aurelia-dependency-injection";
import { EventAggregator } from "aurelia-event-aggregator";
import { PLATFORM, useView } from "aurelia-framework";
import { Group, SidebarBase } from "components/sidebar-base";

@useView(PLATFORM.moduleName('./sidebar.html'))
@inject(EventAggregator)
export class SidebarCamiones extends SidebarBase {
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
        group.title = "Camiones"
        group.menus.push({
            title: "Listado",
            icon: "fa-table",
            route: "camiones"
        });
        group.menus.push({
            title: "Agregar",
            icon: "fa-plus",
            route: "camiones-add"
        });
        this.groups.push(group);
    }

    attached(): void {
        super.attached();
    }
}