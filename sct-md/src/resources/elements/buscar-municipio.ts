import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { bindable, bindingMode, inject, observable, PLATFORM, useView } from "aurelia-framework";
import { Municipios } from "pages/search/municipios";

@useView(PLATFORM.moduleName('./input-group-search-template.html'))
@inject(EventAggregator, DialogService)
export class BuscarMunicipio {
    placeholder: string = "Seleccionar municipio...";
    ariaLabel: string = "Busqueda y seleccion de municipio";
    value: string;
    @bindable id: string;
    @bindable({ bindingModeBehavior: bindingMode.twoWay })
    @observable
    selected: any;
    @bindable version: string;
    @bindable estado: string;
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
            viewModel: Municipios,
            model: { version: this.version, estado: this.estado },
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