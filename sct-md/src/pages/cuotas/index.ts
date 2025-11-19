import { Router } from 'aurelia-router';
import { inject } from 'aurelia-dependency-injection';
import { PageBase } from 'components/page-base';
import { Config, Configuration } from 'components/config';
import { EventAggregator } from 'aurelia-event-aggregator';
import { CuotaService } from 'services/cuota-service';
import { DataTables, DataTable_CurrencyConverter, DataTable_RFCConverter } from 'components/data-tables';
import { DialogService } from 'aurelia-dialog';
import Enumerable from 'linq';
import { PrinterServices } from 'services/printer-services';
import { Pagar } from './pagar';
import { Cancelar } from './cancelar';
import { AuthServices } from 'services/auth-services';
import { PLATFORM } from 'aurelia-framework';
import { ImportarCuotasComponent } from './importador/importar-cuotas-component';
PLATFORM.moduleName('./pagar');
PLATFORM.moduleName('./cancelar');


@inject(CuotaService, DataTables, Router, DialogService, Config, EventAggregator, PrinterServices, AuthServices, ImportarCuotasComponent)
export class Index extends PageBase {
   tableId = 'cuotas-table';
   cfg: Configuration;
   paths: Configuration;
   selected: any;

   constructor(
      private svc: CuotaService,
      private dt: DataTables,
      private router: Router,
      private ds: DialogService,
      config: Config,
      ea: EventAggregator,
      private printerSvc: PrinterServices,
      private authSvc: AuthServices,
      private importador: ImportarCuotasComponent
   ) {
      super(ea);
      this.cfg = config.get();
      this.paths = config.getPaths();
   }

   attached() {
      var self = this;
      this.dt.init({
         tableId: this.tableId,
         onSelected: function (e, dt, type, indexes) {
            self.selected = dt.rows(indexes).data()[0];
         },
         onDeselected: function (e, dt, type, indexes) {
            self.selected = null;
         },
         context: this,
         options: {
            columnDefs: [
               { targets: [2, 3], visible: true, searchable: false, orderable: false },
               { targets: "_all", visible: true, searchable: true, orderable: true },
            ],
            ajax: {
               url: this.cfg.apis.cuota.getPaginated
            },
            columns: [
               { data: 'razonSocial' },
               { data: 'rfc', render: DataTable_RFCConverter },
               { data: 'noCuotas' },
               { data: 'importe', render: DataTable_CurrencyConverter }
            ]
         }
      });
      super.attached();
   }

   async pagar() {
      let model = {
         info: this.selected,
         token: null,
         items: []
      };
      const onClose = await this.ds.open({ viewModel: Pagar, model, lock: true }).whenClosed();
      if (onClose.wasCancelled) {
         this.warning('Operación de pagos de cuotas cancelada');
      }
      this.dt.refresh();
      this.selected = null;
   }

   async import() {
      await this.importador.execute();
   }

   async cancelar() {
      let model = {
         info: this.selected,
         token: null
      };
      const onClose = await this.ds.open({ viewModel: Cancelar, model, lock: true }).whenClosed();
      if (!onClose.wasCancelled) {
         let model2 = onClose.output;
         let message = "Se requiere aprobación para la cancelación de las siguientes cuotas:";
         const q = Enumerable.from(model2.items).select((e: any) => `CuotaId = ${e.cuotaId}`);
         message += q.count() > 1 ? q.aggregate((a, b) => `${a}, ${b}`) : q.first();
         await this.authorizate(model2, this.paths.apis.cuota.cancelar, message, this.onCancelar);
      }
   }

   async onCancelar(model: any) {
      const res = await this.svc.cancelar(model);
      if (res.status) {
         this.notify("success", "Cuotas canceladas");
      } else {
         this.notify("warning", res.message);
      }
      this.dt.refresh();
      this.selected = null;
   }

   async authorizate(model: any, url: string, message: string, callback: Function) {
      const ar = await this.authSvc.requestAuthorize({ url, message });
      if (!ar.status) {
         this.alert(ar.message);
         return;
      }
      model.token = ar.data;
      await callback.call(this, model);
   }
}
