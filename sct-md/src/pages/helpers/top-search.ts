import { inject } from 'aurelia-dependency-injection';
import { EventAggregator } from "aurelia-event-aggregator";

@inject(EventAggregator)
export class TopSearch {
   isEnabled = false;
   onSearch: Function;
   text = "";
   ctx: any;
   placeholder: string;

   constructor(private ea: EventAggregator) {
      this.ea.subscribe('top-search', (options) => {
         this.isEnabled = true;
         this.onSearch = options.onSearch;
         this.ctx = options.context;
         this.placeholder = options.placeholder;
      });
      this.ea.subscribe('top-search-destroy', (options) => {
         this.isEnabled = false;
         this.onSearch = null;
         this.ctx = null;
         this.text = null;
         this.placeholder = null;
      });
   }

   onKeypress($event) {
      if ($event.keyCode === 13) {
         if (this.canSearch) this.buscar();
         return false;
      }
      return true;
   }

   buscar() {
      this.onSearch.call(this.ctx, this.text);
      this.text = null;
   }

   get canSearch(): boolean {
      return this.isEnabled && this.text != undefined && this.text.length > 0;
   }
}