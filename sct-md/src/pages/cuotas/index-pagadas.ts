import { Router } from 'aurelia-router';
import { inject } from 'aurelia-dependency-injection';
import { PageBase } from 'components/page-base';
import { Config, Configuration } from 'components/config';
import { EventAggregator } from 'aurelia-event-aggregator';
import { CuotaService } from 'services/cuota-service';
import { DataTables, DataTable_CurrencyConverter, DataTable_RFCConverter } from 'components/data-tables';
import { DialogService } from 'aurelia-dialog';
import { VerReciboPago } from './ver-recibo-pago';
import { PrintAction, PrintDocumentType } from 'services/printer-services';
import { ImprimirDocumentosComponent } from 'components/imprimir-documentos-component';
import { PLATFORM } from 'aurelia-framework';
PLATFORM.moduleName('./ver-recibo-pago');

@inject(CuotaService, DataTables, Router, DialogService, Config, EventAggregator, ImprimirDocumentosComponent)
export class IndexPagadas extends PageBase {
   tableId = 'cuotas-table';
   cfg: Configuration;
   paths: Configuration;
   selected: any;
   showCancel = false;

   constructor(
      private svc: CuotaService,
      private dt: DataTables,
      private router: Router,
      private ds: DialogService,
      config: Config,
      ea: EventAggregator,
      private printSvc: ImprimirDocumentosComponent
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
               { targets: [3, 4], visible: true, searchable: false, orderable: false },
               { targets: "_all", visible: true, searchable: true, orderable: true },
            ],
            ajax: {
               url: this.cfg.apis.cuota.getPaginatedPagadas
            },
            columns: [
               { data: 'folio', render: function (value, type, entry) { return `${entry.folio}-${entry.serie}`; } },
               { data: 'razonSocial' },
               { data: 'rfc', render: DataTable_RFCConverter },
               { data: 'noCuotas' },
               { data: 'importe', render: DataTable_CurrencyConverter }
            ]
         }
      });
      super.attached();
   }

   toggleCancel() {
      this.selected = null;
      this.showCancel = !this.showCancel;
   }

   async imprimirRecibo() {
      await this.printSvc.imprimir({
         action: PrintAction.Print,
         items: [
            {
               documentId: [this.selected.idPago],
               documentType: PrintDocumentType.Cuota
            }
         ]
      });
   }

   async descargarRecibo() {
      await this.printSvc.imprimir({
         action: PrintAction.Download,
         items: [
            {
               documentId: [this.selected.idPago],
               documentType: PrintDocumentType.Cuota
            }
         ]
      });
   }

   async verPago() {
      var win = await this.ds.open({ viewModel: VerReciboPago, model: { info: this.selected }, lock: true }).whenClosed();
      this.dt.refresh();
   }
}
