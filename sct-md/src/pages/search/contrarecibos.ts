import { DialogController, DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject, PLATFORM } from "aurelia-framework";
import { Formatters } from "aurelia-slickgrid";
import { PageBase } from "components/page-base";
import { BuscarContrareciboRequest, BuscarContrareciboResponse } from "models/viajes";
import { ViajeServices } from "services/viaje-services";
import { Socios } from './socios';
PLATFORM.moduleName('./socios');

@inject(EventAggregator, DialogController, DialogService, ViajeServices)
export class Contrarecibos extends PageBase {
    title: string = 'Buscar contrarecibos de viaje';
    okLabel: string = 'Seleccionar';

    gridOptions: any;
    columnDefinitions: any;
    dataset: any;
    selecteds: number[] = [];

    socio: { id: number, rfc: string, razonSocial: string } = null;
    request: BuscarContrareciboRequest;

    constructor(ea: EventAggregator, private dc: DialogController, private ds: DialogService, private viajeSvc: ViajeServices) {
        super(ea, true);
        this.defineGrid();
    }

    activate(model: BuscarContrareciboRequest) {
        if (model) {
            this.request = model;
        } else {
            this.request = new BuscarContrareciboRequest();
        }
    }

    defineGrid() {
        this.columnDefinitions = [
            { id: 'cliente_razon_social', name: 'Cliente', field: 'clienteRazonSocial', sortable: true, minWidth: 100 },
            { id: 'cliente_rfc', name: 'Rfc cliente', field: 'clienteRfc', sortable: true, minWidth: 125, maxWidth: 125, formatter: Formatters.mask, params: { mask: 'AAA-000000-AAA' } },
            { id: 'socio_razon_social', name: 'Socio', field: 'socioRazonSocial', sortable: true, minWidth: 100 },
            { id: 'socio_rfc', name: 'Rfc socio', field: 'socioRfc', sortable: true, minWidth: 140, maxWidth: 140, formatter: Formatters.mask, params: { mask: 'AAAA-000000-AAA' } },
            { id: 'folio', name: 'Folio', field: 'folio', sortable: true, minWidth: 75, maxWidth: 75 },
            { id: 'boleta', name: 'Boleta', field: 'boleta', sortable: true, minWidth: 75, maxWidth: 75 },
            { id: 'pedido', name: 'Pedido', field: 'pedido', sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'camion_numero', name: 'Camion', field: 'camionNumero', sortable: true, minWidth: 75, maxWidth: 75 },
            { id: 'fecha', name: 'Fecha', field: 'fecha', sortable: true, minWidth: 100, maxWidth: 100, formatter: Formatters.dateIso }
        ];
        this.gridOptions = {
            enableAutoResize: true,
            autoResize: {
                container: '#contrarecibo-slick-grid-container',
                bottomPadding: 150
            },
            enableCellNavigation: true,
            enableRowSelection: true,
            multiSelect: true
        };
    }

    async buscar() {
        if (this.socio) {
            this.request.socioId = this.socio.id;
        }
        const response = await this.viajeSvc.buscar(this.request);
        if (!response.status) {
            this.notify('alert', response.message);
            return;
        }
        this.dataset = response.data.map((e: BuscarContrareciboResponse) => {
            e.id = e.contrareciboViajeDetalleId;
            return e;
        });
    }

    async buscarSocio() {
        this.socio = null;
        const res = await this.ds.open({ viewModel: Socios, model: {}, lock: false }).whenClosed();
        if (res.wasCancelled) {
            return;
        }
        this.socio = {
            id: res.output.socio.socioId
            , rfc: res.output.socio.rfc
            , razonSocial: res.output.socio.razonSocial
        };
    }

    onSelected(event: any, args: any) {
        this.selecteds = args.rows;
    }

    ok() {
        const items: BuscarContrareciboResponse[] = [];
        for (let ndx = 0; ndx < this.selecteds.length; ndx++) {
            const index = this.selecteds[ndx];
            items.push(this.dataset[index]);
        }
        this.dc.ok(items);
    }
}

