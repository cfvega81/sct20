import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { Router } from 'aurelia-router';
import { ClienteServices } from "services/cliente-services";
import { Formatters } from "aurelia-slickgrid";
import { ViajeServices } from "services/viaje-services";
import { ObtenerOrdenTrabajoResponse } from "models/viajes";

@inject(EventAggregator, Router, ClienteServices, ViajeServices)
export class ViewsOdts extends PageBase {
    title: string = "Ver ordenes de trabajo para ";
    cliente: { id: number, razonSocial: string, rfc: string };

    columnDefinitions: any;
    gridOptions: any;
    dataset: ObtenerOrdenTrabajoResponse[] = [];
    dataview: any;
    selected: any = null;

    constructor(ea: EventAggregator, private router: Router, private clienteSvc: ClienteServices, private viajeSvc: ViajeServices) {
        super(ea, false);
        this.defineGrid();
    }

    attached(): void {
        super.attached();
    }

    defineGrid() {
        const self = this;
        this.columnDefinitions = [
            { id: 'folio', name: 'Folio', field: 'folio', sortable: true, minWidth: 100 },
            { id: 'serie', name: 'Serie', field: 'serie', sortable: true, minWidth: 100 },
            { id: 'fecha', name: 'Fecha', field: 'fecha', sortable: true, minWidth: 100, formatter: Formatters.dateIso },
            { id: 'sub-total', name: 'Sub-Total', field: 'subTotal', sortable: true, minWidth: 100, formatter: Formatters.decimal, params: { minDecimal: 2, maxDecimal: 2 } },
            { id: 'impuestos-trasladados', name: 'Imp. Trasladados', field: 'impuestosTrasladados', sortable: true, minWidth: 100, formatter: Formatters.decimal, params: { minDecimal: 2, maxDecimal: 2 } },
            { id: 'impuestos-retenidos', name: 'Imp. Retenidos', field: 'impuestosRetenidos', sortable: true, minWidth: 100, formatter: Formatters.decimal, params: { minDecimal: 2, maxDecimal: 2 } },
            { id: 'total', name: 'Total', field: 'total', sortable: true, minWidth: 100, formatter: Formatters.decimal, params: { minDecimal: 2, maxDecimal: 2 } },
        ];
        this.gridOptions = {
            enableAutoResize: true,
            autoResize: {
                container: '#views-odts-slick-grid-container',
                bottomPadding: 150
            },
            enableCellNavigation: true,
            enableRowSelection: true,
            multiSelect: false
        };
    }

    async activate(params, routeConfig, navigationInstruction) {
        if (!params.id) {
            this.router.navigateToRoute('viajes');
        }
        await this.obtenerCliente(params.id);
        await this.obtenerOdts();
    }

    async obtenerCliente(id: number) {
        const res = await this.clienteSvc.get(id);
        if (!res.status) {
            this.notify('alert', res.message);
            this.router.navigateToRoute('viajes');
            return;
        }
        this.cliente = {
            id: res.data.clienteId,
            razonSocial: res.data.razonSocial,
            rfc: res.data.rfc
        };
    }

    async obtenerOdts() {
        const res = await this.viajeSvc.obtenerOdts(this.cliente.id);
        if (!res.status) {
            this.notify('alert', res.message);
            this.router.navigateToRoute('viajes');
            return;
        }
        this.dataset = res.data;
    }

    async verOdt() {
        this.router.navigateToRoute('views-odt', { id: this.selected.id });
    }

    async editOdt() {
        this.notify('warning', 'Opción no habilitada');
    }

    onSelected(event: any, args: any) {
        this.selected = this.dataset[args.changedSelectedRows[0]];
    }
}