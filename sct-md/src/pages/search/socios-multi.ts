import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { SocioServices } from "services/socio-services";

@inject(EventAggregator, SocioServices, DialogController)
export class SociosMulti extends PageBase {
    title = "Busqueda de socios";
    okLabel = "Seleccionar";
    gridOptions;
    columnDefinitions;
    dataset = [];
    modelo: any;
    selecteds: any[];

    constructor(ea: EventAggregator, private socioSvc: SocioServices, private dc: DialogController) {
        super(ea, true);
        this.defineGrid();
        this.modelo = {};
    }

    defineGrid() {
        this.columnDefinitions = [
            { id: 'razonSocial', name: 'RazonSocial', field: 'razonSocial', sortable: true, minWidth: 100 },
            { id: 'rfc', name: 'R.F.C', field: 'rfc', sortable: true, minWidth: 100 }
        ];
        this.gridOptions = {
            enableAutoResize: true,
            autoResize: {
                container: "#socio-slick-grid-container",
                bottomPadding: 150,
            },
            enableCellNavigation: true,
            enableRowSelection: true,
            multiSelect: true
        };
    }

    async buscar() {
        const response = await this.socioSvc.find(this.modelo);
        if (response.status) {
            this.dataset = response.data.map(e => {
                return {
                    razonSocial: e.razonSocial,
                    rfc: e.rfc,
                    id: e.socioId,
                    socio: e
                }
            });
        }
    }

    onSelected(e, args) {
        this.selecteds = [];
        args.rows.forEach(row => {
            this.selecteds.push(this.dataset[row]);
        });
    }

    attached(): void {
        super.attached();
    }

    deactivate(): void {
        super.deactivate();
    }
}
