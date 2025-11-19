import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import * as environment from '../../../config/environment.json';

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
