import { EventAggregator, Subscription } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { GenerarComprobanteModel } from "models/comprobantes";
import { SocioServices } from 'services/socio-services';
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from 'components/flow';
import Enumerable from 'linq';
import { DialogService } from 'aurelia-dialog';
import { SociosMulti } from 'pages/search/socios-multi';

@inject(EventAggregator, DialogService, SocioServices)
export class SeleccionSocios implements IStepFlow<GenerarComprobanteModel> {
   name: string = "seleccionSocios";
   errorMessage: string;
   model: GenerarComprobanteModel;
   selectSocioOptions: any;
   subs: Subscription;
   socios: { socioId: number, razonSocial: string, rfc: string }[];
   sociosSeleccionados: string;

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
      rq.to = "datos";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   validate(): boolean {
      const buscar = Enumerable.from(this.model.idsBuscar || []);
      this.model.resumen.socios = Enumerable.from(this.socios || []).where((e: any) => buscar.contains(e.id)).select((e: any) => e.text).distinct().toArray();
      const res = this.model.idsBuscar != null && this.model.idsBuscar.length > 0;
      if (res) {
         this.model.idsParaTimbrar = this.model.idsBuscar;
      }
      return res;
   }

   init(model: GenerarComprobanteModel) {
      this.model = model;
      this.model.idsBuscar = [];
      this.model.idsParaTimbrar = [];
      this.socios = [];
   }

   async buscarSocio() {
      const res = await this.ds.open({ viewModel: SociosMulti, model: {}, lock: false }).whenClosed();
      if (res.wasCancelled) {
         return;
      }
      this.socios = [];
      res.output.forEach(reg => {
         const miSocio = {
            socioId: reg.socio.socioId,
            rfc: reg.socio.rfc,
            razonSocial: reg.socio.razonSocial,
         };
         this.socios.push(miSocio);
      });
      this.model.resumen.socios = this.socios.map(e => `${e.razonSocial} (${e.rfc})`);
      this.model.idsBuscar = this.socios.map(e => e.socioId);
      this.sociosSeleccionados =
         this.socios.length == 1
            ? `${this.socios[0].razonSocial} (${this.socios[0].rfc})`
            : this.socios.length > 1 ? `${this.socios.length} socios fueron seleccionados.` : null;
   }
}
