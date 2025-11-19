const environment = require('../../config/environment.json');
import { EventAggregator } from 'aurelia-event-aggregator';

export abstract class SidebarBase {
    title: string;
    back: Menu;
    groups: Group[] = [];

    constructor(private ea: EventAggregator) {
        this.title = environment.appTitle;
        this.init();
    }

    attached() {
        this.ea.publish('the-sidebar');
    }

    abstract init();
}

export class Group {
    title: string;
    menus: Menu[] = [];
}

class Menu {
    route: string;
    icon: string;
    title: string;
}