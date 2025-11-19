import { bindable, bindingMode } from 'aurelia-framework';

export class InputSECustomElement {
   @bindable propName = "";
   @bindable({ defaultBindingMode: bindingMode.twoWay }) model;
   @bindable({ defaultBindingMode: bindingMode.twoWay }) modelError;
   @bindable label = "";
   @bindable maxlength = 9999;
   @bindable symbol = "";
   @bindable({ defaultBindingMode: bindingMode.twoWay }) isReadOnly = false;
   @bindable isAppend = false;
   @bindable type = "";

   constructor() {

   }

   attached() {

   }

   activate(params, routeConfig, navigationInstruction) {

   }
}