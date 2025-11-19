import { inject } from 'aurelia-dependency-injection';
import { DialogController, DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { Config, Configuration } from 'components/config';
import { PageBase } from 'components/page-base';
import Enumerable from 'linq';
import { CancelarComprobanteModel } from 'models/comprobantes';
import { Motivos } from 'pages/helpers/motivos';
import { AuthServices } from 'services/auth-services';
import { ComprobantesServices } from 'services/comprobantes-service';

@inject(EventAggregator, Config, DialogController, DialogService, ComprobantesServices, AuthServices)
export class Cancelar extends PageBase {
   info: any;
   cfg: Configuration;
   paths: Configuration;

   constructor(ea: EventAggregator, config: Config, private dc: DialogController, private ds: DialogService, private comprobanteSvc: ComprobantesServices, private authSvc: AuthServices) {
      super(ea, true);
      this.cfg = config.get();
      this.paths = config.getPaths();
   }

   async activate(model: any) {
      try {
         const res = await this.comprobanteSvc.getDetail(model);
         if (!res.status) {
            this.notify('warning', res.message);
            this.dc.cancel();
            return;
         }
         this.info = res.data;
      } catch (ex) {
         this.notify('alert', ex);
         this.dc.cancel();
      }
   }

   async ok() {
      try {
         const onClose = await this.ds.open({ viewModel: Motivos, model: { title: 'Motivo de cancelación' }, lock: true }).whenClosed();
         if (onClose.wasCancelled) {
            return;
         } else if (!onClose.output || onClose.output.length <= 20) {
            this.notify('warning', 'Debe especificar el motivo de cancelación.');
            return;
         }

         const request = new CancelarComprobanteModel();
         request.detalle = [];
         request.detalle.push({
            uuid: this.info.comprobante.uUID,
            folio: `${this.info.comprobante.folio}-${this.info.comprobante.serie}`,
            razonSocial: this.info.cFDI.receptor.nombre,
            rfc: this.info.cFDI.receptor.rfc,
         });
         request.motivo = onClose.output;
         request.motivoCancelacion = this.info.motivoCancelacion;

         const url = this.paths.apis.comprobantes.cancel;
         let message = "Se autoriza la cancelación de los siguientes comprobantes: ";
         const q = Enumerable.from(request.detalle).select(e => `UUID = ${e}`);
         message += q.first();

         const resauth = await this.authSvc.requestAuthorize({ url, message });
         if (!resauth.status) {
            this.alert(resauth.message);
            return;
         }

         this.wait(true, 'Cancelación de comprobante', 'Espere mientras se cancela el comprobante.');

         const res = await this.comprobanteSvc.cancelar({ token: resauth.data, request });
         if (!res.status) {
            this.notify('warning', res.message);
            return;
         }

         this.notify('success', res.message);
         this.dc.ok();

      } catch (ex) {
         this.notify('alert', ex);
         this.dc.cancel();
      } finally {
         this.wait(false);
      }
   }
}
