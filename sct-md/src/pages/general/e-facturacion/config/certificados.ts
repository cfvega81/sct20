import { inject } from 'aurelia-dependency-injection';
import { DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { Config, Configuration } from 'components/config';
import { PageBase } from 'components/page-base';
import { Authorizate } from 'pages/auth/authorizate';
import { SetPassword } from 'pages/auth/set-password';
import { FeServices } from 'services/fe-services';

@inject(EventAggregator, Config, DialogService, FeServices)
export class Certificados extends PageBase {
   fileCertificadoPublico: string;
   fileLlavePrivada: string;
   fileCertificadoPFX: string;
   model: any;
   cfg: Configuration;
   paths: Configuration;

   constructor(ea: EventAggregator, config: Config, private ds: DialogService, private feServices: FeServices) {
      super(ea);
      this.cfg = config.get();
      this.paths = config.getPaths();
      this.clean();
      this.model = {};
   }

   clean() {
      this.fileCertificadoPublico = null;
      this.fileLlavePrivada = null;
      this.fileCertificadoPFX = null;
   }

   async cargaCer() {
      await this.authorizate(this.paths.apis.fe.loadGeneralCer, async () => {
         this.wait(true, 'Cargando certificado público', 'Espere mientras se hace la carga del certificado público.');
         const response = await this.feServices.cargarCatalogosCer(this.model);
         this.notify(response.status ? 'success' : 'alert', response.message);
         this.clean();
         this.wait(false);
      });
   }

   async cargaKey() {
      await this.authorizate(this.paths.apis.fe.loadGeneralKey, async () => {
         this.wait(true, 'Cargando llave privada', 'Espere mientras se hace la carga de la llave privada.');
         const response = await this.feServices.cargarCatalogosKey(this.model);
         this.notify(response.status ? 'success' : 'alert', response.message);
         this.clean();
         this.wait(false);
      });
   }

   async cargaPfx() {
      await this.authorizate(this.paths.apis.fe.loadGeneralPfx, async () => {
         this.wait(true, 'Cargando certificado de intercambio', 'Espere mientras se hace la carga del certificado de intercambio.');
         const response = await this.feServices.cargarCatalogosPfx(this.model);
         this.notify(response.status ? 'success' : 'alert', response.message);
         this.clean();
         this.wait(false);
      });
   }

   async changePassword() {
      const res = await this.ds.open({ viewModel: SetPassword, model: { info: {}, errors: [] }, lock: true }).whenClosed();
      if (!res.wasCancelled) {
         this.model.password = res.output;
         await this.authorizate(this.paths.apis.fe.changeKeyPassword, async () => {
            this.wait(true, 'Cambiando contraseña', 'Espere mientras se hace el cambio de contraseña de la llave privada.');
            const response = await this.feServices.changeKeyPassword(this.model);
            this.notify(response.status ? 'success' : 'alert', response.message);
            this.clean();
            this.wait(false);
         });
      }
   }

   async authorizate(url: string, callback: () => void) {
      const ar = await this.ds.open({
         viewModel: Authorizate, model: { url }, lock: true
      }).whenClosed();
      if (!ar.wasCancelled) {
         this.model.token = ar.output;
         await callback.call(this);
      }
   }
}
