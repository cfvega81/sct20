import { inject, bindable } from 'aurelia-framework';
import { ToUpper, ToLower, ToNothing } from "components/html-events";

@inject(Element)
export class InputECustomElement {
   CaseEvent: (e: KeyboardEvent) => void;

   @bindable id: string;
   @bindable propName: string;
   @bindable group: string;
   @bindable valueGroup: string;
   @bindable model: any;
   @bindable modelError: any;
   @bindable label: string;
   @bindable type: string;
   @bindable maxlength: number;
   @bindable format: string;
   @bindable isReadOnly: boolean;
   @bindable caseInsensitive = false;

   constructor(private element: Element) {
   }

   attached() {
      let tcase = "";
      this.id = this.id || this.propName;

      switch (this.type) {
         case "date":
            this.format = 'YYYY-MM-DD';
            break;
         case "email":
         case "password":
         default:
            break;
      }

      switch (this.type) {
         case "email":
            tcase = "lowercase";
            this.CaseEvent = ToLower;
            break;
         case "date":
         case "password":
            tcase = "";
            this.CaseEvent = ToNothing;
            break;
         default:
            tcase = "uppercase";
            this.CaseEvent = ToUpper;
            break;
      }

      if (this.caseInsensitive) {
         tcase = "";
         this.CaseEvent = ToNothing;
      }

      const inputElement = this.element.querySelector("input") as HTMLInputElement;
      inputElement.style.textTransform = tcase;
   }
}
