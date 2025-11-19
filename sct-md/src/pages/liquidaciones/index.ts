import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject, PLATFORM } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import {
   DataTable_CurrencyConverter,
   DataTable_DateConverter,
   DataTable_EstatusCancelacionContrareciboConverter,
   DataTable_FolioStringConverter,
   DataTables,
} from "components/data-tables";
import { PageBase } from "components/page-base";
import { PrintAction, PrintDocumentType, PrinterServices, PrintRequest } from "../../services/printer-services";
import { Busqueda } from "./busqueda";
import { CancelarLiquidacion } from "./cancelar-liquidacion";
import { RelacionNCViajes } from "./dialogs/relacion-nc-viajes";
import { Generate } from "./generate";
import { Ver } from "./ver";
PLATFORM.moduleName("./generate");
PLATFORM.moduleName("./ver");
PLATFORM.moduleName("./busqueda");
PLATFORM.moduleName("./cancelar-liquidacion");

@inject(EventAggregator, Config, DataTables, DialogService, CancelarLiquidacion, PrinterServices)
export class Index extends PageBase {
   tableId = "liquidaciones-table";
   cfg: Configuration;
   selected: any;

   constructor(
      ea: EventAggregator,
      config: Config,
      private dt: DataTables,
      private ds: DialogService,
      private cancelarLiquidacion: CancelarLiquidacion,
      private printerSvc: PrinterServices

   ) {
      super(ea);
      this.cfg = config.get();
   }

   attached() {
      this.initTable();
      super.attached();
   }

   initTable() {
      this.dt.init({
         tableId: this.tableId,
         context: this,
         options: {
            columnDefs: [
               {
                  targets: [3],
                  visible: true,
                  searchable: false,
                  orderable: false,
               },
               {
                  targets: "_all",
                  visible: true,
                  searchable: true,
                  orderable: true,
               },
            ],
            ajax: {
               url: this.cfg.apis.liquidaciones.getPaginated,
            },
            columns: [
               {
                  name: "folio",
                  data: "folio",
                  render: DataTable_FolioStringConverter,
               },
               {
                  name: "fecha",
                  data: "fecha",
                  class: "text-center",
                  render: DataTable_DateConverter,
               },
               { name: "socio", data: "socio" },
               {
                  name: "subTotal",
                  data: "subTotal",
                  className: "text-right",
                  render: DataTable_CurrencyConverter,
               },
               {
                  name: "importe",
                  data: "importe",
                  className: "text-right",
                  render: DataTable_CurrencyConverter,
               },
               {
                  name: "estatus",
                  data: "estatus",
                  className: "text-center",
                  render: DataTable_EstatusCancelacionContrareciboConverter,
               },
            ],
            order: [[1, "desc"], [0, "desc"]],
         },
         onSelected: (_e, dt, _type, index) => {
            this.selected = dt.rows(index).data()[0];
         },
         onDeselected: () => {
            this.selected = null;
         },
      });
   }

   deactivate() {
      this.dt.destroy();
      super.deactivate();
   }

   async generate() {
      try {
         const pageResult = await this.ds
            .open({ viewModel: Generate, lock: true })
            .whenClosed();
         if (pageResult.wasCancelled) {
            this.warning("El usuario eligió no generar liquidaciones");
            return;
         }
         this.dt.refresh();
      } catch (error) {
         this.alert(error);
      }
   }

   async verLiquidacion() {
      try {
         const pageResult = await this.ds
            .open({ viewModel: Ver, model: this.selected, lock: true })
            .whenClosed();
         if (pageResult.wasCancelled) {
            return;
         }
         this.dt.refresh();
      } catch (error) {
         this.alert(error);
      }
   }

   async descargar() {
      const request: PrintRequest = {
         action: PrintAction.Download,
         items: [
            {
               documentId: [this.selected.liquidacionId],
               documentType: PrintDocumentType.Liquidaciones,
            },
         ],
      };
      try {
         await this.printerSvc.generate(request);
      } catch (error) {
         this.alert(error);
      }
   }

   async cancelar() {
      await this.cancelarLiquidacion.cancelar(this.selected);
      setTimeout(() => {
         this.dt.refresh();
      }, 500);
   }

   async link() {
      await this.ds
         .open({ viewModel: RelacionNCViajes, lock: true })
         .whenClosed();
   }

   async search() {
      await this.ds
         .open({ viewModel: Busqueda, model: {}, lock: true })
         .whenClosed();
   }
}
