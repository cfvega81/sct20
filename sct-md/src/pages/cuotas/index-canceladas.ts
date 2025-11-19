import { inject } from 'aurelia-dependency-injection';
import { PageBase } from 'components/page-base';
import { Config, Configuration } from 'components/config';
import { EventAggregator } from 'aurelia-event-aggregator';
import { CuotaService } from 'services/cuota-service';
import { DataTables, DataTable_CurrencyConverter, DataTable_RFCConverter } from 'components/data-tables';
import { DialogService } from 'aurelia-dialog';
import { VerCanceladas } from './ver-canceladas';
import { PLATFORM } from 'aurelia-framework';
PLATFORM.moduleName('./ver-canceladas');

@inject(CuotaService, DataTables, DialogService, Config, EventAggregator)
export class IndexCanceladas extends PageBase {
   tableId = 'cuotas-table';
   cfg: Configuration;
   selected: any;
   showCancel = false;

   constructor(
      private svc: CuotaService,
      private dt: DataTables,
      private ds: DialogService,
      config: Config,
      ea: EventAggregator
   ) {
      super(ea);
      this.cfg = config.get();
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
               url: this.cfg.apis.cuota.getPaginatedCanceladas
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

   async verCuotas() {
      let model = {
         info: this.selected,
         token: null,
         items: []
      };
      const onClose = await this.ds.open({ viewModel: VerCanceladas, model, lock: true }).whenClosed();
   }
}
