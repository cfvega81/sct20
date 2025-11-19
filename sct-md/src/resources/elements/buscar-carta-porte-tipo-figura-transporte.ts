import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { bindable, bindingMode, inject, observable, PLATFORM, useView } from "aurelia-framework";
import { CartaPorteTiposFiguraTransporte } from "pages/search/carta-porte-tipos-figura-transporte";

@useView(PLATFORM.moduleName('./input-group-search-template.html'))
@inject(EventAggregator, DialogService)
export class BuscarCartaPorteTipoFiguraTransporte {
    placeholder: string = "Seleccionar tipo figura de transporte (Carta porte)...";
    ariaLabel: string = "Busqueda y seleccion de tipo de figura de transporte (Carta porte)";
    value: string;
    @bindable id: string;
    @bindable({ bindingModeBehavior: bindingMode.twoWay })
    @observable selected: any;
    @bindable version: string;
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
            viewModel: CartaPorteTiposFiguraTransporte,
            model: { version: this.version },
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