import { inject } from 'aurelia-dependency-injection';
import { EventAggregator } from 'aurelia-event-aggregator';

@inject(EventAggregator)
export class FloatControl {
   showCancel: boolean;
   isActive: boolean;
   textCancel: string;
   textOk: string;
   style: string;
   callbackOk: Function;
   callbackCancel: Function;
   callbackCanExecute: Function;
   context: any;

   constructor(private ea: EventAggregator) {
      this.ea.subscribe("float-action", (fc: FloatControlOptions) => {
         if (!fc)
            fc = new FloatControlOptions();
         this.showCancel = fc.showCancel || false;
         this.isActive = fc.isActive || true;
         this.textCancel = fc.textCancel || "Cancelar";
         this.textOk = fc.textOk || "Ok";
         this.callbackOk = fc.ok || new Function();
         this.callbackCancel = fc.cancel || new Function();
         this.callbackCanExecute = fc.canExecute || new Function();
         this.style = `btn-${fc.style || 'success'}`;
         this.context = fc.context
      });
      this.ea.subscribe("float-action-destroy", () => {
         this.showCancel = false;
         this.isActive = false;
         this.textCancel = "Cancelar";
         this.textOk = "Ok";
         this.callbackOk = new Function();
         this.callbackCancel = new Function();
         this.callbackCanExecute = new Function();
         this.context = null;
      });
   }

   ok() {
      this.callbackOk.apply(this.context);
   }

   cancel() {
      this.callbackCancel.apply(this.context);
   }

   get canExecute(): boolean {
      return this.callbackCanExecute.call(this.context);
   }
}

export class FloatControlOptions {
   showCancel?: boolean = false;
   isActive?: boolean = true;
   textCancel?: string = "Cancelar";
   textOk: string = "Ok";
   ok: Function = new Function();
   cancel?: Function = new Function();
   canExecute: Function = new Function();
   style?: string;
   context: any;
}