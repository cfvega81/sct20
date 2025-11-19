import { DialogService } from 'aurelia-dialog';
import { autoinject } from "aurelia-framework";
import { Config, Configuration } from 'components/config';
import { AuthServices } from 'services/auth-services';
import { Authorizate } from '../authorizate';
import { SetPassword } from '../set-password';
import { NotifyComponent } from './../../../components/notify-component';

@autoinject
export default class RestaurarPassService {
   cfg: Configuration;
   paths: Configuration;
   
   constructor(config: Config, private auth: AuthServices, private nc: NotifyComponent, private ds: DialogService) {
      this.cfg = config.get();
      this.paths = config.getPaths();
   }

   async execute(info: any) {
      const url = this.paths.apis.auth.restorePassword;

      //Primero se define el nuevo password
      const br = await this.ds.open({
         viewModel: SetPassword, model: { info: { } }, lock: true
      }).whenClosed();
      if (br.wasCancelled) {
         return;
      }

      //Despues se solicita autorización
      const ar = await this.ds.open({
         viewModel: Authorizate, model: { url }, lock: true
      }).whenClosed();
      if (ar.wasCancelled) {
         return;
      }

      const token = ar.output;

      const request = { ...br.output, email: info.email };

      const cr = await this.auth.restorePassword(token, request);

      const fn = cr.status ? this.nc.success : this.nc.error;

      fn.call(this.nc, cr.message);
   }
}
