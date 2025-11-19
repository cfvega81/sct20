import { inject } from 'aurelia-dependency-injection';
import { EventAggregator } from 'aurelia-event-aggregator';
const AWN = new (require("awesome-notifications")).default();

@inject(EventAggregator)
export class Notifier {

   /*
   --async
   --confirmation
   --popup
   --async block
   tip
   info
   success
   warning
   alert

    */
   constructor(private ea: EventAggregator) {
      ea.subscribe('notify', (not: Notificacion) => {
         AWN[not.type](not.message);
      });
      ea.subscribe('confirm', (not: Confirmation) => {
         AWN['confirm'](not.message, not.onOk, not.onCancel, { labels: { confirm: not.confirmLabel } });
      });
   }
}

export class Notificacion {
   type: string;
   message: string;
}

export class Confirmation {
   onOk: Function | boolean = false;
   onCancel: Function | boolean = false;
   confirmLabel: string;
   message: string;
}
