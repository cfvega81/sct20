import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { Router } from 'aurelia-router';
import { ClienteServices } from "services/cliente-services";
import { ViajeServices } from "services/viaje-services";
import { Formatters } from "@slickgrid-universal/common";

@inject(EventAggregator, Router, ClienteServices, ViajeServices)
export class ViewsOdt extends PageBase {
    title: string = "Ver orden de trabajo para ";
    cliente: { id: number, razonSocial: string, rfc: string };

    columnDefinitions: any;
    gridOptions: any;
    entity: any;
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
            { id: 'contrareciboViaje_folio', name: 'Folio', field: 'contrareciboViaje.folio', sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'contrareciboViaje_serie', name: 'Serie', field: 'contrareciboViaje.serie', sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'contrareciboViaje_socio', name: 'Socio', field: 'contrareciboViaje.socio.razonSocial', sortable: true, minWidth: 100 },
            { id: 'contrareciboViajeDetalle_boleta', name: 'Boleta', field: 'contrareciboViajeDetalle.boleta', sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'contrareciboViajeDetalle_pedido', name: 'Pedido', field: 'contrareciboViajeDetalle.pedido', sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'contrareciboViajeDetalle_camion', name: 'Camion', field: 'contrareciboViajeDetalle.camion.numero', sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'contrareciboViajeDetalle_permiso', name: 'Permiso', field: 'contrareciboViajeDetalle.permiso.numero', sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'contrareciboViajeDetalle_cantidad', name: 'Cantidad', field: 'contrareciboViajeDetalle.cantidad', sortable: true, minWidth: 100, maxWidth: 100, formatter: Formatters.decimal, params: { minDecimal: 4, maxDecimal: 4 } },
            { id: 'contrareciboViajeDetalle_precioUnidad', name: 'Precio x Unidad', field: 'contrareciboViajeDetalle.precioUnidad', sortable: true, minWidth: 100, maxWidth: 100, formatter: Formatters.decimal, params: { minDecimal: 2, maxDecimal: 2 } },
            { id: 'contrareciboViajeDetalle_importe', name: 'Importe', field: 'contrareciboViajeDetalle.importe', sortable: true, minWidth: 100, maxWidth: 100, formatter: Formatters.decimal, params: { minDecimal: 2, maxDecimal: 2 } },
        ];
        this.gridOptions = {
            enableAutoResize: true,
            autoResize: {
                container: '#view-odt-slick-grid-container',
                bottomPadding: 150
            },
            enableCellNavigation: true,
            enableRowSelection: true,
            multiSelect: false,
            dataItemColumnValueExtractor: function (item, columnDef) {
                var names = columnDef.field.split('.'),
                    val = item[names[0]];

                for (var i = 1; i < names.length; i++) {
                    if (val && typeof val == 'object' && names[i] in val) {
                        val = val[names[i]];
                    } else {
                        val = '';
                    }
                }

                return val;
            }
        };
    }

    async activate(params, routeConfig, navigationInstruction) {
        if (!params.id) {
            this.router.navigateToRoute('viajes');
        }
        await this.obtenerOdt(params.id);
        await this.obtenerCliente();
    }

    async obtenerOdt(id: number) {
        const res = await this.viajeSvc.obtenerOdt(id);
        if (!res.status) {
            this.notify('alert', res.message);
            this.router.navigateToRoute('viajes');
            return;
        }
        res.data.detalle = res.data.detalle.map(e => {
            e.id = e.ordenTrabajoDetalleId;
            return e;
        })
        this.entity = res.data;
    }

    async obtenerCliente() {
        const res = await this.clienteSvc.get(this.entity.clienteId);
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

    onSelected(event: any, args: any) {

    }
}