import { inject } from 'aurelia-dependency-injection';
import { DialogController } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { PageBase } from 'components/page-base';

@inject(DialogController, EventAggregator)
export class Activate extends PageBase {
   info: any;

   constructor(private dc: DialogController, ea: EventAggregator) {
      super(ea, true);
   }

   activate(data) {
      this.info = data;
   }
}
