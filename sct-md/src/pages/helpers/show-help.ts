import { inject } from 'aurelia-dependency-injection';
import { EventAggregator } from "aurelia-event-aggregator";
const html = require('pages/layout/help-window.html').default;

@inject(EventAggregator)
export class ShowHelp {
   showHelp: boolean;
   textHelp: string;

   constructor(private ea: EventAggregator) {
      this.showHelp = false;
      this.ea.subscribe('show-help', async options => {
         this.showHelp = true;
         this.textHelp = options.textHelp;
      });
      this.ea.subscribe('destroy-help', options => {
         this.showHelp = false;
         this.textHelp = null;
      });
   }

   openHelp() {
      let winmd = window.open("", "_blank", "width=640,height=480");
      winmd.document.open();
      winmd.document.write(html.replace("{help}", this.textHelp));
      winmd.document.close();
   }
}
