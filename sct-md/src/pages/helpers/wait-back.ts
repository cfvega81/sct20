import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';

@inject(EventAggregator)
export class WaitBack 
{
    isVisible: boolean;
    title: string;
    comment: string;

    constructor(private ea: EventAggregator) {
        this.ea.subscribe("wait", (w) => {

            if (typeof(w) === 'boolean') {
                this.isVisible = w;
            } else {
                this.isVisible = w.isVisible;
                this.title = w.title;
                this.comment = w.comment;
            }
        });
    }
}