import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { AureliaGridInstance, OnSelectedRowsChangedEventArgs, SlickEventData } from "aurelia-slickgrid";
import { PageBase } from "components/page-base";
import Enumerable from "linq";
import { CuotasAlianzaGrid } from "models/cuotas";
import { ImportadorServices } from "services/importador-services";

@autoinject
export class Visor extends PageBase {
    title: string = 'Visor de cuotas por pagar Alianza';
    okLabel: string = 'Aceptar';
    cancelLabel: string = 'Cerrar';
    grid: CuotasAlianzaGrid;
    selecteds: any[] = [];

    onSelectedRowsChanged: (e: SlickEventData, data: OnSelectedRowsChangedEventArgs) => void;

    model: any;

    constructor(ea: EventAggregator, private dc: DialogController, private importador: ImportadorServices) {
        super(ea, true);
        this.grid = new CuotasAlianzaGrid("grid-cuotas-socio-deudor-container");
    }

    async activate(params, routeConfig, navigationInstruction) {
        this.model = params;
    }

    aureliaGridReady(aureliaGrid: AureliaGridInstance) {
        const self = this;
        this.grid.aureliaGrid = aureliaGrid;
        this.onSelectedRowsChanged = (e: SlickEventData, data: OnSelectedRowsChangedEventArgs) => {
            self.selecteds = [];
            data.rows.forEach(index => {
                self.selecteds.push(self.grid.aureliaGrid.slickGrid.getDataItem(index));
            });
        };
        this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.subscribe(this.onSelectedRowsChanged)
    }

    ok() {
        if (this.selecteds.length == 0) {
            this.notify('warning', 'No ha seleccionado ninguna cuota');
            return;
        }

        this.dc.ok(this.selecteds);
    }

}

