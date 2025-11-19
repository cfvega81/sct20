import { bindable, bindingMode, inject, observable, PLATFORM, useView } from "aurelia-framework";
import Enumerable from "linq";
import { FeServices } from "services/fe-services";

@useView(PLATFORM.moduleName('./select-template-llave-valor.html'))
@inject(FeServices)
export class SelectCfdiRegimenFiscal {
    @bindable({ defaultBindingBehavior: bindingMode.toView }) titleSelect: string;
    @bindable({ defaultBindingBehavior: bindingMode.toView }) selectMessage: string;
    @bindable({ defaultBindingBehavior: bindingMode.twoWay }) selected: string;
    items: { llave: string, valor: string }[] = [];
    @bindable({ defaultBindingBehavior: bindingMode.fromView })
    @observable predicate: string;
    @bindable({ defaultBindingBehavior: bindingMode.fromView }) disabled: boolean;

    constructor(private feSvc: FeServices) {

    }

    async predicateChanged() {
        this.items = [];
        if (this.predicate) {
            const res = await this.feSvc.obtenerTodos("cfdi", this.predicate, "ref");
            var q = Enumerable.from(res);
            if (!q.any()) {
                this.selectMessage = `No se encontraron registros de regimen fiscal para la version ${this.predicate}`;
            }
            this.items = q
                .select((e: any) => {
                    var item = e.data.rootElement;
                    return { llave: item.code, valor: `${item.code} - ${item.name}` };
                })
                .toArray();
        }
    }

}
