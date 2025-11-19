import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import {
   AureliaGridInstance,
   Formatters,
   GridOption,
   Grouping,
   SlickDataView,
   SlickGrid,
} from "aurelia-slickgrid";
import { PageBase } from "components/page-base";

@inject(EventAggregator, DialogController)
export class Busqueda extends PageBase {
   title: string = "Busqueda de liquidaciones";
   cancelLabel: string = "Cerrar";

   gridOptions: GridOption;
   columnDefinitions: any;
   dataset: any[] = [];
   dataviewObj!: SlickDataView;
   selecteds: number[] = [];
   aureliaGrid!: AureliaGridInstance;
   gridObj!: SlickGrid;

   constructor(ea: EventAggregator, public dc: DialogController) {
      super(ea, true);
      this.defineGrid();
   }

   attached(): void {}

   defineGrid() {
      this.defineGridColumns();
      this.defineGridOptions();
   }

   defineGridOptions = () => {
      this.gridOptions = {
         enableGrouping: true,
         enableAutoResize: true,
         autoResize: {
            container: "#liquidaciones-slick-grid-container",
            bottomPadding: 150,
         },
         datasetIdPropertyName: "liquidacionComprobanteDetalleId",
         enableCellNavigation: true,
         enableRowSelection: true,
         multiSelect: true,
      };
   };

   defineGridColumns = () => {
      this.columnDefinitions = [
         {
            id: "liq_folio",
            name: "Liquidacion",
            field: "liquidacionFolio",
            sortable: true,
            minWidth: 75,
            maxWidth: 100,
         },
         {
            id: "pag_folio",
            name: "Pago",
            field: "pagoFolio",
            sortable: true,
            minWidth: 75,
            maxWidth: 100,
         },
         {
            id: "com_folio",
            name: "Comprobante",
            field: "comprobanteFolio",
            sortable: true,
            minWidth: 75,
            maxWidth: 100,
         },
         {
            id: "via_folio",
            name: "Viaje",
            field: "contrareciboFolio",
            sortable: true,
            minWidth: 75,
            maxWidth: 100,
         },
         {
            id: "socio",
            name: "Socio",
            field: "socio",
            sortable: true,
            minWidth: 100,
            maxWidth: 250,
         },
         {
            id: "ref",
            name: "Referencia",
            field: "referencia",
            sortable: true,
            minWidth: 100,
         },
         {
            id: "fecha",
            name: "Fecha",
            field: "fechaPago",
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
            formatter: Formatters.dateIso,
         },
      ];
   };

   defineGridGrouping = () => {
      this.dataviewObj.setGrouping({
         getter: "cliente",
         aggregateCollapsed: true,
         collapsed: true,
      } as Grouping);
      this.gridObj.invalidate();
   };

   aureliaGridReady(aureliaGrid: AureliaGridInstance) {
      this.aureliaGrid = aureliaGrid;
      this.dataviewObj = aureliaGrid.dataView;
      this.gridObj = aureliaGrid.slickGrid;
      this.defineGridGrouping();
   }

   onSelected(event: any, args: any) {
      this.selecteds = args.rows;
   }
}
