import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { bindable, bindingMode, inject, observable, PLATFORM, useView } from "aurelia-framework";
import { Estados } from "pages/search/estados";

@useView(PLATFORM.moduleName('./input-group-search-template.html'))
@inject(EventAggregator, DialogService)
export class BuscarEstado {
    placeholder: string = "Seleccionar estado...";
    ariaLabel: string = "Busqueda y seleccion de estado";
    value: string;
    @bindable id: string;
    @bindable({ bindingModeBehavior: bindingMode.twoWay })
    @observable
    selected: any;
    @bindable version: string;
    @bindable pais: string;
    @bindable error: string;

    constructor(private ea: EventAggregator, private ds: DialogService) {

    }

    selectedChanged() {
        if (this.selected == null) {
            this.value = null;
        } else {
            this.value = this.selected.name;
        }
    }

    async buscar() {
        const res = await this.ds.open({
            viewModel: Estados,
            model: { version: this.version, pais: this.pais },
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