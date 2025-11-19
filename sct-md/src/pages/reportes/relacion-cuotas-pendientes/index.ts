import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import {
   AureliaGridInstance,
   Formatters,
   GridOption,
   SlickDataView,
   SlickGrid,
} from "aurelia-slickgrid";
import { PageBase } from "components/page-base";
import { Utilities } from "components/utilities";
import environment from "config/environment.json";
import {
   PrintAction,
   PrintDocumentType,
   PrinterServices,
} from "services/printer-services";
import {
   IRelacionCuotasPendientesPorPagarRequest,
   ReporteServices,
} from "services/reportes-services";

@autoinject
export class Index extends PageBase {
   title = "Relación de cuotas pendientes";

   model: IRelacionCuotasPendientesPorPagarRequest = {};
   socio: any;
   buscarPorSocio = false;

   gridOptions: GridOption;
   columnDefinitions: any;
   dataset: any[] = [];
   dataviewObj!: SlickDataView;
   selecteds: number[] = [];
   aureliaGrid!: AureliaGridInstance;
   gridObj!: SlickGrid;

   constructor(
      ea: EventAggregator,
      private reporteSvc: ReporteServices,
      private printSvc: PrinterServices
   ) {
      super(ea, false);
      this.defineGrid();
   }

   defineGrid() {
      this.defineGridColumns();
      this.defineGridOptions();
   }

   defineGridOptions = () => {
      this.gridOptions = {
         enableAutoResize: true,
         autoResize: {
            container: "#relacion-slick-grid-container",
            bottomPadding: 150,
         },
         enableCellNavigation: true,
         enableRowSelection: true,
         multiSelect: true,
      };
   };

   defineGridColumns = () => {
      this.columnDefinitions = [
         {
            id: "cantidad",
            name: "Cantidad",
            field: "cantidad",
            cssClass: "text-center",
            sortable: true,
            minWidth: 75,
            maxWidth: 75,
         },
         {
            id: "socio",
            name: "Socio",
            field: "socio",
            sortable: true,
            minWidth: 300,
         },
         {
            id: "camion",
            name: "Camión",
            field: "camion",
            sortable: true,
            minWidth: 75,
            maxWidth: 75,
         },
         {
            id: "tipoCuota",
            name: "Tipo",
            field: "tipoCuota",
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "anio",
            name: "Año",
            field: "anio",
            sortable: true,
            minWidth: 50,
            maxWidth: 50,
         },
         {
            id: "meses",
            name: "Meses",
            field: "meses",
            sortable: false,
            minWidth: 200,
         },
         {
            id: "importe",
            name: "Importe",
            field: "importe",
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
            cssClass: "text-right",
            formatter: Formatters.dollar,
         },
      ];
   };

   aureliaGridReady(aureliaGrid: AureliaGridInstance) {
      this.aureliaGrid = aureliaGrid;
      this.dataviewObj = aureliaGrid.dataView;
      this.gridObj = aureliaGrid.slickGrid;
   }

   onSelected(event: any, args: any) {
      this.selecteds = args.rows;
   }

   async buscar() {
      this.wait(
         true,
         "Generando información",
         "Espere mientras se genera la información"
      );
      if (this.socio) {
         this.model.socio_id = this.socio.id;
      } else {
         this.model.socio_id = undefined;
      }
      try {
         const response = await this.reporteSvc.relacionCuotasPendientesPorPagar(
            this.model
         );
         if (response.result) {
            this.dataset = response.result.map((e, i) => {
               e.id = i;
               return e;
            });
         }
      } catch (error) {
         this.notify("alert", error);
      } finally {
         this.wait(false);
      }
   }

   async generar() {
      this.wait(
         true,
         "Generando reporte",
         "Espere mientras se genera el reporte"
      );
      try {
         this.printSvc.generate({
            action: PrintAction.Print,
            items: [
               {
                  documentType: PrintDocumentType.RelacionCuotasNoPagadas,
                  documentId: [
                     JSON.stringify(this.model),
                     Utilities.getCookie("token"),
                     environment.version,
                  ],
               },
            ],
         });
      } catch (error) {
         this.notify("alert", error);
      } finally {
         this.wait(false);
      }
   }

   async descargar() {
      this.wait(
         true,
         "Generando reporte",
         "Espere mientras se genera el reporte"
      );
      try {
         this.printSvc.generate({
            action: PrintAction.Download,
            items: [
               {
                  documentType: PrintDocumentType.RelacionCuotasNoPagadas,
                  documentId: [
                     JSON.stringify(this.model),
                     Utilities.getCookie("token"),
                     environment.version,
                  ],
               },
            ],
         });
      } catch (error) {
         this.notify("alert", error);
      } finally {
         this.wait(false);
      }
   }

   change(event) {
      if (!this.buscarPorSocio) {
         this.socio = null;
      }
   }
}
