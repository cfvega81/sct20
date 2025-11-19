import { inject } from 'aurelia-dependency-injection';
import { DialogController } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { PageBase } from 'components/page-base';
import Enumerable from 'linq';
import { AuthServices } from 'services/auth-services';
import { PermisoServices } from 'services/permiso-services';
import { SocioServices } from 'services/socio-services';

const fnDisplay = (concession) => {
   if (concession.permisosCamiones && concession.permisosCamiones.length)
      concession.display = `${concession.numero} (${concession.permisosCamiones[0].camion.numero})`;
   return concession;
}

const fnSort = (t1, t2) => {
   var [n1] = t1.numero.split('-');
   var [n2] = t2.numero.split('-');
   return parseInt(n1) - parseInt(n2);
};

@inject(DialogController, PermisoServices, EventAggregator, AuthServices, SocioServices)
export class Permisos extends PageBase {
   info: any;
   toUnassign = null;
   toAssign = null;

   constructor(private dc: DialogController, private svc: PermisoServices, ea: EventAggregator, private authSvc: AuthServices, private socioSvc: SocioServices) {
      super(ea, true);
   }

   async activate(data) {
      this.info = data;
      this.wait(true, 'Espere...', 'Espere mientras se obtienen las concesiones.')
      var [permisosResponse, misPermisosResponse] = await Promise.all([this.svc.getUnassigned(), this.svc.getAssigned(data.socio.socioId)]);
      this.info.permisos = this.setPermisos(permisosResponse);
      this.info.misPermisos = this.setPermisos(misPermisosResponse);
      this.wait(false);
   }

   setPermisos(data: any) {
      if (data.status) {
         const _data = data.data.map(fnDisplay);
         return _data.sort(fnSort);
      }
      return [];
   }

   onSelectAssigned = async (item: any) => {
      this.toAssign = null;
      this.toUnassign = null;
      let status = item.selected ?? false;
      this.info.permisos.map(e => { e.selected = false; });
      this.info.misPermisos.map(e => { e.selected = false; });
      item.selected = !status;
      if (item.selected) this.toUnassign = item;
   }

   onSelectUnassigned = async (item: any) => {
      this.toUnassign = null;
      this.toAssign = null;
      let status = item.selected ?? false;
      this.info.misPermisos.map(e => { e.selected = false; });
      this.info.permisos.map(e => { e.selected = false; });
      item.selected = !status;
      if (item.selected) this.toAssign = item;
   }

   async add() {
      await this.pass(this.toAssign, this.info.permisos, this.info.misPermisos);
      this.toAssign = null;
   }

   async remove() {
      if (this.info.socio.numCamiones > this.info.misPermisos.length - 1) {
         this.notify('warning', 'Debe desasignar camiones para poder desasignar concesiones');
         return;
      }
      this.toUnassign.permisosCamiones = null;
      await this.pass(this.toUnassign, this.info.misPermisos, this.info.permisos);
      this.toUnassign = null;
   }

   async pass(element: any, from: any, to: any) {
      const ndx = from.indexOf(element);
      from.splice(ndx, 1);
      to.push(element);
      to.sort(fnSort);
      element.selected = false;
      await this.save();
   }

   async save() {
      try {
         const q = Enumerable.from(this.info.misPermisos).select((e: any, n: number) => `asignar concesión ${e.numero}`);
         let message = `Se requiere la aprobación para los siguientes movimientos al socio ${this.info.socio.rfc}: `;
         message += q.any() ? q.count() > 1 ? q.aggregate((a: string, b: string) => `${a}, ${b}`) : q.first() : "Se desasignaron todas las concesiones";

         const resauth = await this.authSvc.requestAuthorize({
            url: this.info.url,
            message
         })

         if (!resauth.status) {
            this.notify("alert", resauth.message);
            return;
         }
         const token = resauth.data;

         let request = {
            permisos: this.info.misPermisos.map(e => e.permisoId)
         };

         let res = await this.socioSvc.saveConcessions(this.info.socio.socioId, token, request);
         if (res.status)
            this.notify("success", "Concesiones asignadas.");
         else
            this.notify("warning", res.message);

      } catch (error) {
         this.notify("alert", error);
      }

   }
}
