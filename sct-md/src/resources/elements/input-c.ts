import { inject } from "aurelia-dependency-injection";
import { bindable, BindingEngine, Disposable } from 'aurelia-framework';
import numeral from 'numeral';

@inject(Element, BindingEngine)
export class InputC {
   @bindable propName: string;
   @bindable model: any;
   @bindable modelError: any;
   @bindable label: string;
   @bindable isReadOnly: boolean;
   @bindable decimals: number;
   @bindable tabIndex: number;
   @bindable onValueChanged: (v: number) => void;
   element: HTMLInputElement;
   isDecimal: boolean;
   formatDecimals: string;
   format: string;
   maxLength: number;
   suscription: Disposable;

   constructor(private container: Element, private be: BindingEngine) {
      this.isDecimal = false;
      this.decimals = this.decimals || 2;
      this.maxLength = 15;
      this.formatDecimals = '0'.repeat(this.decimals);
      this.format = "-0,0." + this.formatDecimals;
   }

   attached() {
      this.element = this.container.querySelector("input") as HTMLInputElement;
      this.element.addEventListener("keydown", this.onKeyDown);
      this.element.value = numeral(this.model[this.propName]).format(this.format);
      this.suscription = this.be.propertyObserver(this.model, this.propName).subscribe(this.propChanged.bind(this));
   }

   propChanged(newValue, oldValue) {
      const text = numeral(newValue).format(this.format);
      this.element.value = text;
      if (this.onValueChanged) {
         this.onValueChanged(newValue);
      }
   }

   detached() {
      if (this.suscription) {
         this.suscription.dispose();
      }
   }

   onKeyDown(event: KeyboardEvent): boolean {
      if (!event.key.match("[0-9]") && !(event.key == "Tab")) {
         event.preventDefault();
      }
      return true;
   }

   onKeyUp(event: KeyboardEvent): any {
      if (event.keyCode === 9) {
         return event;
      }
      if (event.keyCode === 8) {
         const value = `${this.element.value || ""}`.replace(".", "").replace(/,/gi, "");
         const value2 = value.substr(0, value.length - 1);
         const valueent = value2.substr(0, value2.length - this.decimals);
         const valuedec = value2.substr(value2.length - this.decimals, this.decimals);
         const value3 = `${valueent}.${valuedec}`;
         const text = numeral(value3).format(this.format);
         this.element.value = text;
      } else if (event.key === "Delete") {
         this.element.value = "0.00";
      }
      this.model[this.propName] = numeral(this.element.value).value();
      return event.NONE;
   }

   onKeyPress(event: KeyboardEvent): any {
      const value = `${this.element.value || ""}${event.key}`.replace(".", "").replace(",", "");
      const value2 = value.padStart(this.maxLength, '0');
      const valueent = value2.substr(0, value2.length - this.decimals);
      const valuedec = value2.substr(value2.length - this.decimals, this.decimals);
      const value3 = `${valueent}.${valuedec}`;
      const text = numeral(value3).format(this.format);
      this.element.value = text;
      return event.NONE;
   }
}
