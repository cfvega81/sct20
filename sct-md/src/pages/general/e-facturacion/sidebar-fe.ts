import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
const environment = require('../../../../config/environment.json');

@inject(EventAggregator)
export class SidebarFe {
    title: string;

    constructor(private ea: EventAggregator) {
        this.title = environment.appTitle;
    }

    attached() {
        this.ea.publish('the-sidebar');
    }
}
