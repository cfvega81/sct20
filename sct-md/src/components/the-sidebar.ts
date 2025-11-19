import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { Sb2 } from './sb-admin-2';
import { PLATFORM } from 'aurelia-framework';
PLATFORM.moduleName("./sb-admin-2");


@inject(EventAggregator)
export class TheSidebar {

    constructor(private ea: EventAggregator) {
        this.ea.subscribe('the-sidebar', Sb2.init);
    }
}
