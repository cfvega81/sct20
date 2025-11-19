import { DialogService } from "aurelia-dialog";
import { Router } from 'aurelia-router';
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Formatters } from "aurelia-slickgrid";
import { Contrarecibos } from "pages/search/contrarecibos";
import { PageBase } from "components/page-base";
import { BuscarContrareciboRequest, BuscarContrareciboResponse, OperacionEnum, RegistrarOrdenTrabajoDetalleRequest, RegistrarOrdenTrabajoRequest } from "models/viajes";
import { ClienteServices } from "services/cliente-services";
import { ViajeServices } from "services/viaje-services";

@inject(EventAggregator, DialogService, ClienteServices, ViajeServices, Router)
export class GenerateOdt extends PageBase {
   title = "Registrar orden de trabajo para"
   cliente: { razonSocial: string, rfc: string, id: number };
   columnDefinitions: any;
   gridOptions: any;
   dataset: BuscarContrareciboResponse[] = [];
   dataview: any;
   saldo: { subTotal: number, impTra: number, impRet: number, total: number } = { subTotal: 0, impRet: 0, impTra: 0, total: 0 };

   constructor(ea: EventAggregator, private ds: DialogService, private clienteSvc: ClienteServices, private viajeSvc: ViajeServices, private router: Router) {
      super(ea, false);
      this.defineGrid();
   }

   attached(): void {
      const self = this;
      super.attached();
      super.setActions({
         ok: this.registrar,
         textOk: "Registrar",
         canExecute: () => self.dataset.length > 0,
         context: this,
      });
   }

   detached() {
      super.clearActions();
   }

   defineGrid() {
      const self = this;
      this.columnDefinitions = [
         {
            id: 'delete', field: 'id', excludeFromColumnPicker: true, excludeFromGridMenu: true, excludeFromHeaderMenu: true, formatter: Formatters.deleteIcon, minWidth: 30, maxWidth: 30,
            onCellClick: (_e: Event, args: any) => {
               self.dataset.splice(args.row, 1);
               self.dataview.refresh();
               self.recalculateTotal();
            }
         },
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
            container: '#odt-contrarecibos-slick-grid-container',
            bottomPadding: 150
         },
         enableCellNavigation: true,
         enableRowSelection: true,
         multiSelect: false
      };
   }

   async activate(params) {
      this.wait(true, 'Recuperando información', 'Espere por favor');
      const res = await this.clienteSvc.get(params.id);
      if (!res.status) {
         this.notify('alert', res.message);
         return;
      }
      this.cliente = {
         razonSocial: res.data.razonSocial,
         rfc: res.data.rfc,
         id: res.data.clienteId
      };
      this.wait(false);
   }

   async buscarContrarecibos() {
      const req = new BuscarContrareciboRequest();
      req.clienteId = this.cliente.id;
      const res = await this.ds.open({ viewModel: Contrarecibos, model: req, lock: false }).whenClosed();
      if (res.wasCancelled) {
         return;
      }
      this.dataset.push(...res.output);
      this.dataview.refresh();
      await this.recalculateTotal();
   }

   onSelected(event: any, args: any) {

   }

   async recalculateTotal() {
      const request = {
         modelo: {
            detalle: this.dataset.map(e => e.contrareciboViajeDetalleId)
         }
      };
      const result = await this.viajeSvc.hacerOperacion(OperacionEnum.CalcularOrdenTrabajo, request);

      if (!result.status) {
         this.notify('warning', result.message);
         return;
      }

      this.saldo.subTotal = result.data.modelo.subTotal;
      this.saldo.impTra = result.data.modelo.impuestosTrasladados;
      this.saldo.impRet = result.data.modelo.impuestosRetenidos;
      this.saldo.total = result.data.modelo.total;
   }

   async registrar() {
      try {
         const req = new RegistrarOrdenTrabajoRequest();
         req.clienteId = this.cliente.id;
         req.detalle = this.dataset.map((det: BuscarContrareciboResponse) => {
            const detReq = new RegistrarOrdenTrabajoDetalleRequest();
            detReq.contrareciboViajeDetalleId = det.contrareciboViajeDetalleId;
            detReq.contrareciboViajeId = det.contrareciboViajeId;
            return detReq;
         });
         const res = await this.viajeSvc.registrarOdt(req);
         if (!res.status) {
            this.notify('alert', res.message);
            return;
         }
         this.confirm({
            confirmLabel: 'Generación de ordenes de trabajo de viaje',
            message: `Se ha generado la orden de trabajo con folio ${res.data.folio}-${res.data.serie}`,
            onCancel: false,
            onOk: () => { this.router.navigateToRoute('viajes'); }
         })
      } catch (ex) {
         this.notify('alert', ex);
      }
   }
}
