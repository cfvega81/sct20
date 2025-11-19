import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { bindable, bindingMode, inject, observable, PLATFORM, useView } from "aurelia-framework";
import { CartaPorteConfiguracionAutotransporte } from "pages/search/carta-porte-configuracion-autotransporte";

@useView(PLATFORM.moduleName('./input-group-search-template.html'))
@inject(EventAggregator, DialogService)
export class BuscarCartaPorteConfiguracionAutotransporte {
    placeholder: string = "Seleccionar configuración de autotransporte (Carta porte)...";
    ariaLabel: string = "Busqueda y seleccion de configuración de autotransporte (Carta porte)";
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
            viewModel: CartaPorteConfiguracionAutotransporte,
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