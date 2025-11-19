import { inject } from 'aurelia-dependency-injection';
import { DialogController, DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { PageBase } from 'components/page-base';
import Enumerable from 'linq';
import { LoadFile } from 'pages/helpers/load-file';
import { PrintAction, PrintDocumentType, PrinterServices } from 'services/printer-services';
import { SocioServices } from 'services/socio-services';

@inject(DialogController, DialogService, SocioServices, PrinterServices, EventAggregator)
export class Tasks extends PageBase {
   info: any;
   tareas = {
      cartaCoordinado: false
   };
   mis_tareas = [];
   query: Enumerable.IEnumerable<any>;

   constructor(private dc: DialogController, private ds: DialogService, private svc: SocioServices, private printer: PrinterServices, ea: EventAggregator) {
      super(ea, true);
   }

   async activate(data) {
      this.info = data;
      var res = await this.svc.tasks(this.info.socioId);
      if (res.status) {
         this.mis_tareas = res.data;
         this.query = Enumerable.from(this.mis_tareas);
         this.tareas.cartaCoordinado = this.query.where(e => e.tipoTarea == 1).any();
      }
   }

   async generate() {
      try {

         await this.printer.generate({
            action: PrintAction.Download,
            items: [
               {
                  documentType: PrintDocumentType.CartaCoordinado,
                  documentId: [
                     this.info.socioId
                  ]
               }
            ]
         });
      } catch (ex) {
         this.notify('alert', ex);
      }
   }

   async loadLetter() {
      try {
         const res = await this.ds.open({
            viewModel: LoadFile,
            model: { accept: '.pdf' },
            lock: true
         }).whenClosed();

         if (!res.wasCancelled) {
            const result = await this.svc.cargarCarta(this.info.socioId, res.output);
         }
      } catch (ex) {
         this.notify('alert', ex);
      }
   }

   async showLetter() {
      try {
         var item = this.query.where(e => e.tipoTarea == 1).first();
         this.printer.showFile(item.documentos, item.datos.rootElement.FileName, { contentType: 'application/pdf' });
      } catch (ex) {
         this.notify('alert', ex);
      }
   }
}


