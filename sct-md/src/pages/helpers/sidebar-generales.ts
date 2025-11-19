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
            route: "settings"
        };

        const group = new Group();
    }

    attached(): void {
        super.attached();
    }
}
