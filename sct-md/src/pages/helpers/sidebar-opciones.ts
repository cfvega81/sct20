import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { SidebarBase, Group } from 'components/sidebar-base';
import { PLATFORM, useView } from 'aurelia-framework';

@useView(PLATFORM.moduleName('./sidebar.html'))
@inject(EventAggregator)
export class Sidebar extends SidebarBase {

    constructor(ea: EventAggregator) {
        super(ea);
    }

    init() {
        this.back = {
            title: "Tableros",
            icon: "fa-tachometer-alt",
            route: "dashboard"
        };

        const group = new Group();
        group.title = "Opciones"
        group.menus.push({
            title: "Catalogos",
            icon: "fa-database",
            route: "catalogs"
        });
        group.menus.push({
            title: "Operación",
            icon: "fa-project-diagram",
            route: "operation"
        });
        group.menus.push({
            title: "Reportes",
            icon: "fa-chart-bar",
            route: "reports"
        });
        this.groups.push(group);
    }

    attached() {
        super.attached();
    }
}

