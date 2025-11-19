import { inject } from 'aurelia-dependency-injection';
import { DialogController, DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { PLATFORM } from 'aurelia-framework';
import { PageBase } from 'components/page-base';
import { CamionServices } from 'services/camion-services';
import { SocioServices } from 'services/socio-services';
import { AsociarCamion } from './asociar-camion';
PLATFORM.moduleName('./asociar-camion');

const fnDisplay = (truck) => {
   if (truck.permisosCamiones && truck.permisosCamiones.length)
      truck.display = `${truck.numero} (${truck.permisosCamiones[0].permiso.numero})`;
   return truck;
}

const fnSort = (t1, t2) => {
   var [n1] = t1.numero.split('-');
   var [n2] = t2.numero.split('-');
   return parseInt(n1) - parseInt(n2);
};

@inject(DialogController, CamionServices, EventAggregator, DialogService, SocioServices)
export class Camiones extends PageBase {
   info: any;
   toAssign = null;
   toUnassign = null;

   constructor(private dc: DialogController, private svc: CamionServices, ea: EventAggregator, private ds: DialogService, private socioSvc: SocioServices) {
      super(ea, true);
   }

   async activate(data) {
      this.info = data;
      this.wait(true, 'Espere...', 'Espere mientras se obtienen los camiones.')
      var [camionesResponse, misCamionesResponse] = await Promise.all([this.svc.getUnassigned(), this.svc.getAssigned(data.socio.socioId)]);
      this.info.camiones = this.setCamiones(camionesResponse);
      this.info.misCamiones = this.setCamiones(misCamionesResponse);
      this.wait(false);
   }

   setCamiones(data: any) {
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
      this.info.camiones.map(e => { e.selected = false; });
      this.info.misCamiones.map(e => { e.selected = false; });
      item.selected = !status;
      if (item.selected) this.toUnassign = item;
   }

   onSelectUnassigned = async (item: any) => {
      this.toUnassign = null;
      this.toAssign = null;
      let status = item.selected ?? false;
      this.info.misCamiones.map(e => { e.selected = false; });
      this.info.camiones.map(e => { e.selected = false; });
      item.selected = !status;
      if (item.selected) this.toAssign = item;
   }

   async add() {
      if (this.info.misCamiones.length + 1 > this.info.socio.numPermisos) {
         this.notify('warning', 'No puede asignar mas camiones que concesiones');
         return;
      }
      const res = await this.ds.open({ viewModel: AsociarCamion, model: { socioId: this.info.socio.socioId }, lock: true }).whenClosed();
      if (res.wasCancelled) {
         return;
      }
      this.toAssign.permisosCamiones = [{ permiso: res.output }];
      fnDisplay(this.toAssign);
      await this.pass(this.toAssign, this.info.camiones, this.info.misCamiones);
      this.toAssign = null;
   }

   async remove() {
      this.toUnassign.permisosCamiones = null;
      await this.pass(this.toUnassign, this.info.misCamiones, this.info.camiones);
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
      let request = {
         camiones: this.info.misCamiones.map(e => {
            return {
               camionId: e.camionId,
               permisoId: e.permisosCamiones[0].permiso.permisoId
            };
         })
      };
      let res = await this.socioSvc.saveTrucks(this.info.socio.socioId, request);
      if (res.status)
         this.notify("success", "Movimiento registrado.");
      else
         this.notify("warning", res.message);
   }
}
