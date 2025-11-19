import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { AureliaGridInstance, GridOption, SlickEventHandler } from "aurelia-slickgrid";
import { PageBase } from "components/page-base";
import { SocioServices } from "services/socio-services";
import 'jquery';

@autoinject
export class Socios extends PageBase {
   title = "Busqueda de socios";
   okLabel = "Seleccionar";
   cancelLabel = "Cerrar";
   gridOptions: GridOption;
   _eventHandler: SlickEventHandler;

   columnDefinitions;
   dataset = [];
   modelo: any;
   selected: any;

   constructor(
      ea: EventAggregator,
      private socioSvc: SocioServices,
      private dc: DialogController
   ) {
      super(ea, true);
      this.defineGrid();
      this.modelo = {};
   }

   defineGrid() {
      this.columnDefinitions = [
         {
            id: "razonSocial",
            name: "RazonSocial",
            field: "razonSocial",
            sortable: true,
            minWidth: 100,
         },
         {
            id: "rfc",
            name: "R.F.C",
            field: "rfc",
            sortable: true,
            minWidth: 100,
         },
      ];
      this.gridOptions = {
         enableAutoResize: true,
         autoResize: {
            container: "#socio-slick-grid-container",
            bottomPadding: 150,
         },
         enableCellNavigation: true,
         enableRowSelection: true,
         multiSelect: false,
      };
   }

   async buscar() {
      const response = await this.socioSvc.find(this.modelo);
      if (response.status) {
         this.dataset = response.data.map((e) => {
            return {
               razonSocial: e.razonSocial,
               rfc: e.rfc,
               id: e.socioId,
               socio: e,
            };
         });
         this.notify("success", response.message);
      }
   }

   onSelected(e, args) {
      this.selected = this.dataset[args.changedSelectedRows[0]];
   }

   attached(): void {
      super.attached();
      if (this.modelo.tieneCamiones == null) {
         this.clearCamiones();
      }
   }

   clearCamiones() {
      $("#tiene-camiones").prop("indeterminate", true);
   }

   activate(model: any) {
      this.modelo.tieneCamiones = model.tieneCamiones;
   }

   deactivate(): void {
      super.deactivate();
   }

   aureliaGridReady(grid: AureliaGridInstance): void {
      grid.slickGrid.onDblClick.subscribe((e, args) => {
         this.selected = this.dataset[args.row];
         this.dc.ok(this.selected);
      });
   }
}
