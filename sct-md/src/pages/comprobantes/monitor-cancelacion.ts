import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { Config, Configuration } from "../../components/config";
import {
   DataTable_DateTimeStampConverter,
   DataTables,
} from "../../components/data-tables";
import { PageBase } from "../../components/page-base";
import { ComprobantesServices } from "../../services/comprobantes-service";
import { CancelarComprobante } from "./components/cancelar-comprobante";

@autoinject
export class MonitorCancelacion extends PageBase {
   tableId = "monitor-cancelaciones-detalle";
   model: any;
   cfg: Configuration;
   items: any;

   /**
    *
    */
   constructor(
      ea: EventAggregator,
      config: Config,
      public dc: DialogController,
      private readonly svc: ComprobantesServices,
      private readonly dt: DataTables,
      private readonly cancel: CancelarComprobante
   ) {
      super(ea, true);
      this.cfg = config.get();
   }

   async activate(model: any) {
      this.wait(
         true,
         `Recuperando información`,
         `Espere mientras se recupera la información del comprobante ${model.folio}`
      );
      this.model = model;
      await this.refreshTable(() => {
         this.initTable();         
      });
   }

   deactivate(): void {
      super.deactivate();
   }

   initTable() {
      setTimeout(() => {
         this.dt.init({
            tableId: this.tableId,
            onSelected: () => { },
            onDeselected: () => { },
            context: this,
            options: {
               data: this.items,
               order: [[2, 'desc']],
               columnDefs: [
                  {
                     targets: "_all",
                     visible: true,
                     searchable: true,
                     orderable: true,
                  },
               ],
               columns: [
                  {
                     title: "mensaje",
                     data: "mensaje",
                  },
                  {
                     title: "estatus",
                     data: "estatus",
                  },
                  {
                     title: "fecha",
                     data: null,
                     render: DataTable_DateTimeStampConverter("fecha", "hora"),
                  },
               ],
            },
         });
      }, 250);
   }

   async cancelar() {
      if (!this.model) 
         return;
      
      this.model.uuid

      try {
         const res = await this.cancel.execute(this.model);
         await this.refreshTable(() => {
            setTimeout(() => {
               this.dt.refresh(this.items);
            }, 250);
         });
      }
      catch(ex) { }
      
   }

   async refreshTable(callback: () => void) {
      try {
         const resp = await this.svc.getMonitorCancellationDetail(
            this.model.uuid
         );
         if (!resp.status) {
            this.notify("warning", resp.message);
         } else {
            this.items = resp.data;
            callback();
         }
      } catch (ex) {
         this.alert(ex);
      } finally {
         this.wait(false);
      }      
   }
}
