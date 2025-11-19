import { Config, Configuration } from 'components/config';
import { inject } from 'aurelia-dependency-injection';
import { DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { Authorizate } from 'pages/auth/authorizate';
import { PageBase } from 'components/page-base';
import { SocioServices } from 'services/socio-services';

@inject(SocioServices, DialogService, Config, EventAggregator)
export class Index extends PageBase {
   fileSociosSelected: string;
   files = null;
   cfg: Configuration;
   paths: Configuration;

   constructor(private socioSvc: SocioServices, private ds: DialogService, config: Config, ea: EventAggregator) {
      super(ea, false);
      this.fileSociosSelected = null;
      this.cfg = config.get();
      this.paths = config.getPaths();
   }

   async cargaSocios() {
      try {
         var ar = await this.ds.open({
            viewModel: Authorizate, model: {
               url: this.paths.apis.socio.load
            }, lock: true
         }).whenClosed();
         if (!ar.wasCancelled) {
            this.wait(true, 'Cargando socios', 'Espere mientras se hace la carga de socios.');
            var res = await this.socioSvc.cargarSocios(this.files, ar.output);
            if (res.status)
               this.notify("success", "Socios cargados.");
            else
               this.notify("warning", res.message);
            this.wait(false);
         } else {
            this.notify('info', "Operación cancelada.");
         }

      } catch (error) {
         this.notify("alert", error);
      }
   }
}
