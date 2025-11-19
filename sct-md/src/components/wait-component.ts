import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";

@inject(EventAggregator)
export class WaitComponent {
    constructor(private ea: EventAggregator) { }

    on(title?: string, comment?: string) {
        this.ea.publish("wait", {
            isVisible: true, title, comment
        });
    }

    off() {
        this.ea.publish("wait", false);
    }
}