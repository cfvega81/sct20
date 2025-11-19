import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { CuotaAudiencia, CuotaCardinalidad, CuotaPeriodo, CuotaSeleccion, GenerarCuotaModel } from "models/cuotas";
import moment from "moment";
import { PermisoServices } from "services/permiso-services";
import { SocioServices } from "services/socio-services";

moment.locale('es-mx');

@inject(EventAggregator, PermisoServices, SocioServices)
export class Verificar implements IStepFlow<GenerarCuotaModel> {
   name = "verificar";
   errorMessage: string;
   model: GenerarCuotaModel;
   subs: Subscription;

   constructor(private ea: EventAggregator, private permisoSvc: PermisoServices, private socioSvc: SocioServices) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarCuotaModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      return true;
   }

   get textoFechaInicial(): string {
      if (this.model.periodo == CuotaPeriodo.Unico) {
         return 'día de ' + moment(this.model.fechaInicial).calendar();
      }
      return 'mes de ' + moment(this.model.fechaInicial).format('MMMM [de] YYYY');
   }

   get textoFechaFinal(): string {
      return 'mes de ' + moment(this.model.fechaFinal).format('MMMM [de] YYYY');
   }

   init(model: GenerarCuotaModel) {
      this.model = model;
      const value = `${this.model.audiencia || 0},${this.model.cardinalidad || 0},${this.model.seleccion || 0}`;
      switch (value) {
         case `${CuotaAudiencia.Concesiones},0,0`:
            (async _ => {
               const res = await this.permisoSvc.getSelection(model.ids);
               if (res.status) {
                  this.model.items = res.data.map(e => e.numero);
               }
            })();
            break;
         case `${CuotaAudiencia.Socios},${CuotaCardinalidad.Un_Socio},0`:
         case `${CuotaAudiencia.Socios},${CuotaCardinalidad.Muchos_Socios},${CuotaSeleccion.Seleccion}`:
            (async _ => {
               const res = await this.socioSvc.getSelection(model.ids);
               if (res.status) {
                  this.model.items = res.data.map(e => `${e.razonSocial} (${e.rfc})`);
               }
            })();
            break;
         default:
            break;
      }
   }

   next() {
      const rq = new MoveAction<GenerarCuotaModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "finalizar";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
