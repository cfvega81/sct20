import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { GridOption } from "aurelia-slickgrid";
import { PageBase } from "components/page-base";
import * as $ from 'jquery';
import { PermisoServices } from "services/permiso-services";

@inject(EventAggregator, DialogController, PermisoServices)
export class Permiso extends PageBase {
    title: string = 'Buscar concesiones';
    okLabel: string = 'Seleccionar';
    gridOptions: GridOption;
    columnDefinitions;
    dataset = [];
    modelo: any;
    selected: any;

    constructor(ea: EventAggregator, private dc: DialogController, private permisoSvc: PermisoServices) {
        super(ea, true);
        this.defineGrid();
        this.modelo = {};
    }

    defineGrid() {
        this.columnDefinitions = [
            { id: 'numero', name: 'Número', field: 'numero', sortable: true, minWidth: 100 },
            { id: 'razonSocial', name: 'Razón social', field: 'razonSocial', sortable: true, minWidth: 100 },
            { id: 'camion', name: 'Camión', field: 'numeroCamion', sortable: true, minWidth: 100 }
        ];
        this.gridOptions = {
            datasetIdPropertyName: "permisoId",
            enableAutoResize: true,
            autoResize: {
                container: "#permiso-slick-grid-container",
                bottomPadding: 150,
            },
            enableCellNavigation: true,
            enableRowSelection: true,
            multiSelect: false
        };
    }

    async buscar() {
        const response = await this.permisoSvc.find(this.modelo);
        if (response.status) {
            this.dataset = response.data;
            this.notify('success', response.message);
        }
    }

    onSelected(e, args) {
        this.selected = this.dataset[args.changedSelectedRows[0]];
    }

    attached(): void {
        super.attached();
    }

    activate(model: any) {

    }

    deactivate(): void {
        super.deactivate();
    }
}

