import { EventAggregator, Subscription } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { GenerarComprobanteModel } from "models/comprobantes";
import { SocioServices } from 'services/socio-services';
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from 'components/flow';
import { Socios } from 'pages/search/socios';
import { DialogService } from 'aurelia-dialog';

@inject(EventAggregator, DialogService, SocioServices)
export class SeleccionSocio implements IStepFlow<GenerarComprobanteModel> {
   name: string = "seleccionSocio";
   errorMessage: string;
   model: GenerarComprobanteModel;
   subs: Subscription;
   socio: { socioId: number, razonSocial: string, rfc: string };

   constructor(private ea: EventAggregator, private ds: DialogService, socioSvc: SocioServices) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      var rq = new RegisterAction<GenerarComprobanteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }


   avanzar() {
      var rq = new MoveAction<GenerarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "seleccionCuotasSocio";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   validate(): boolean {
      return this.model.idsBuscar != null && this.model.idsBuscar.length == 1;
   }

   init(model: GenerarComprobanteModel) {
      this.model = model;
      this.model.idsBuscar = [];
      this.model.idsParaTimbrar = [];
      this.model.resumen.socios = [];
      this.model.resumen.cliente = null;
      this.socio = null;
   }

   async buscarSocio() {
      const res = await this.ds.open({ viewModel: Socios, model: {}, lock: false }).whenClosed();
      if (res.wasCancelled) {
         return;
      }
      this.socio = {
         socioId: res.output.socio.socioId,
         rfc: res.output.socio.rfc,
         razonSocial: res.output.socio.razonSocial,
      };
      this.model.resumen.socios = [`${this.socio.razonSocial} (${this.socio.rfc})`];
      this.model.idsBuscar = [this.socio.socioId];
   }
}
