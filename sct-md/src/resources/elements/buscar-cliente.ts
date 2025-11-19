import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { bindable, bindingMode, inject, observable, PLATFORM, useView } from "aurelia-framework";
import { Clientes } from "pages/search/clientes";

@useView(PLATFORM.moduleName('./input-group-search-template.html'))
@inject(EventAggregator, DialogService)
export class BuscarCliente {
    placeholder = "Seleccionar cliente...";
    ariaLabel = "Busqueda y seleccion de cliente";
    value: string;
    @bindable id: string;
    @bindable({ bindingModeBehavior: bindingMode.twoWay })
    @observable
    selected: any;

    constructor(private ea: EventAggregator, private ds: DialogService) {

    }

    selectedChanged() {
        if (this.selected == null) {
            this.value = null;
        } else {
            this.value = this.selected.razonSocial;
        }
    }

    async buscar() {
        const res = await this.ds.open({
            viewModel: Clientes,
            model: {},
            lock: false
        }).whenClosed();

        if (res.wasCancelled) {
            return;
        }

        this.selected = res.output;
    }

    limpiar() {
        this.selected = null;
        this.value = null;
    }
}
