import { bindable, bindingMode, PLATFORM, useView } from "aurelia-framework";

@useView(PLATFORM.moduleName('./select-template.html'))
export class SelectCfdi {
    @bindable({ defaultBindingBehavior: bindingMode.toView }) titleSelect: string;
    @bindable({ defaultBindingBehavior: bindingMode.toView }) selectMessage: string;
    @bindable({ defaultBindingBehavior: bindingMode.twoWay }) selected: string;
    items: string[] = ['3.3', '4.0'];
}