import { bindable, bindingMode, PLATFORM, useView } from "aurelia-framework";

@useView(PLATFORM.moduleName("./select-template.html"))
export class SelectCartaPorte {
   @bindable({ defaultBindingBehavior: bindingMode.toView })
   titleSelect: string;
   @bindable({ defaultBindingBehavior: bindingMode.toView })
   selectMessage: string;
   @bindable({ defaultBindingBehavior: bindingMode.twoWay }) selected: string;
   items: string[] = ["1.0", "2.0", "3.0", "3.1"];
}
