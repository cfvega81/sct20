const environment = require('../../../../config/environment.json');
import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';

@inject(EventAggregator)
export class Sidebar {
    title: string;

    constructor(private ea: EventAggregator) {
        this.title = environment.appTitle;
    }

    attached() {
        this.ea.publish('the-sidebar');
    }
}
