import { bindable, bindingMode, PLATFORM, useView } from "aurelia-framework";

@useView(PLATFORM.moduleName('./select-template-llave-valor.html'))
export class SelectMotivoCancelacionCfdi {
    @bindable({ defaultBindingBehavior: bindingMode.toView }) titleSelect: string;
    @bindable({ defaultBindingBehavior: bindingMode.toView }) selectMessage: string;
    @bindable({ defaultBindingBehavior: bindingMode.twoWay }) selected: string;
    items: { llave: string, valor: string }[] = [
        { llave: '01', valor: 'Comprobante emitido con errores con relación' },
        { llave: '02', valor: 'Comprobante emitido con errores sin relación' },
        { llave: '03', valor: 'No se llevó a cabo la operación' },
        { llave: '04', valor: 'Operación nominativa relacionada en una factura global' },
    ];
}
