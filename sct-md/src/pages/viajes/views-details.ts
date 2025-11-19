import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { AureliaGridInstance, Column, Formatters } from "aurelia-slickgrid";
import { BaseGrid } from "components/base-grid";
import { Config, Configuration } from "components/config";
import { PageBase } from "components/page-base";
import {
   PrintAction,
   PrintDocumentType,
   PrintRequest,
   PrinterServices,
} from "services/printer-services";
import { ViajeServices } from "services/viaje-services";
import { AnalyzeComponent } from "./components/analyze-component";

@inject(
   EventAggregator,
   DialogController,
   ViajeServices,
   Config,
   PrinterServices,
   AnalyzeComponent
)
export class ViewsDetails extends PageBase {
   selected: any;
   travelSelected: any;
   grid: ViewsDetailGrid;
   detalle: any[];
   configuration: Configuration;
   bindResize: (this: Window, ev: UIEvent) => any;

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      private viajeSvc: ViajeServices,
      config: Config,
      private printerSvc: PrinterServices,
      private ac: AnalyzeComponent
   ) {
      super(ea, true);
      this.grid = new ViewsDetailGrid(null);
      this.configuration = config.get();
   }

   async activate(params, routeConfig, navigationInstruction) {
      this.selected = params;
      const res = await this.viajeSvc.getPaginated2(
         {
            columns: [
               {
                  data: "descripcion",
                  name: "descripcion",
                  orderable: true,
                  searchable: true,
                  search: {
                     regex: false,
                     value: null,
                  },
               },
            ],
            draw: 0,
            order: [
               {
                  column: 0,
                  dir: "asc",
               },
            ],
            search: {
               regex: false,
               value: null,
            },
            length: 100,
            start: 0,
         },
         this.configuration.apis.viajes.getContrareciboDetallePaginated.replace(
            ":id",
            this.selected.contrareciboViajeId
         )
      );
      this.detalle = res.data;
   }

   attached(): void {
      var self = this;
      this.bindResize = (e) => {
         self.resize.call(self, e);
      };
      window.addEventListener("resize", this.bindResize);
   }

   detached() {
      window.removeEventListener("resize", this.bindResize);
   }

   aureliaGridReady(aureliaGrid: AureliaGridInstance) {
      this.grid.aureliaGrid = aureliaGrid;
   }

   onSelected(e, args) {
      this.travelSelected = this.detalle[args.changedSelectedRows[0]];
   }

   async imprimir() {
      const request: PrintRequest = {
         action: PrintAction.Print,
         items: [
            {
               documentId: [this.selected.contrareciboViajeId],
               documentType: PrintDocumentType.Contrarecibo,
            },
         ],
      };
      try {
         await this.printerSvc.generate(request);
      } catch (error) {
         this.alert(error);
      }
   }

   async descargar() {
      const request: PrintRequest = {
         action: PrintAction.Download,
         items: [
            {
               documentId: [this.selected.contrareciboViajeId],
               documentType: PrintDocumentType.Contrarecibo,
            },
         ],
      };
      try {
         await this.printerSvc.generate(request);
      } catch (error) {
         this.alert(error);
      }
   }

   resize() {
      this.grid.aureliaGrid.resizerService.resizeGrid(0, { width: "50%" });
   }

   async analizar() {
      const result = await this.ac.execute(this.selected.contrareciboViajeId);
   }
}

class ViewsDetailGrid extends BaseGrid {
   initialize() {
      const nSize = 125;
      const numberWidth = {
         minWidth: nSize,
         maxWidth: nSize * 1.25,
         cssClass: "text-right",
      };
      const optionGlobal = { sortable: true };

      this.columnDefinitions = [
         { id: "cvd-ref", name: "Referencia", field: "referencia" },
         { id: "cvd-des", name: "Descripción", field: "descripcion" },
         {
            id: "cvd-can",
            name: "Cantidad",
            field: "cantidad",
            formatter: Formatters.decimal,
            params: { minDecimal: 6, maxDecimal: 6 },
         },
         {
            id: "cvd-sub",
            name: "Sub-Total",
            field: "subTotal",
            formatter: this.monedaFormatter,
         },
         {
            id: "cvd-tot",
            name: "Total",
            field: "total",
            formatter: this.monedaFormatter,
         },
         {
            id: "cvd-est",
            name: "",
            field: "estatus",
            minWidth: 50,
            maxWidth: 50,
            formatter: this.estatusFormatter,
         },
      ];

      this.columnDefinitions = this.columnDefinitions.map((column, index) => {
         let options = Object.assign({}, optionGlobal);
         switch (index) {
            case 0:
            case 1:
               options = Object.assign({}, options, {
                  cssClass: "enable-shake",
               });
               break;
            case 2:
            case 3:
            case 4:
               options = Object.assign({}, options, numberWidth);
               break;
            default:
               break;
         }
         return Object.assign({}, column, options) as Column;
      });

      const container = "#contrarecibos-viaje-detalle-container";

      this.options = {
         datasetIdPropertyName: "contrareciboViajeDetalleId",
         rowSelectionOptions: {
            selectActiveRow: true,
         },
         multiSelect: false,
         enableAutoResize: true,
         enableAutoSizeColumns: true,
         autoResize: {
            delay: 100,
            gridContainer: container,
            container: container,
            resizeDetection: "container",
            calculateAvailableSizeBy: "container",
         },
      };
   }
}
