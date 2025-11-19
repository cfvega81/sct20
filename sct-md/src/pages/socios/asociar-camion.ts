import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { PermisoServices } from "services/permiso-services";

@inject(EventAggregator, DialogController, PermisoServices)
export class AsociarCamion extends PageBase {
    title: string = 'Selección de concesión';
    okLabel: string = 'Aceptar';
    cancelLabel: string = 'Cerrar';
    permisos: any[] = [];
    selected = null;

    constructor(ea: EventAggregator, private dc: DialogController, private permisoSvc: PermisoServices) {
        super(ea, true);
    }

    async activate(params, routeConfig, navigationInstruction) {
        const res = await this.permisoSvc.getUntrucked(params.socioId);
        if (!res.status) {
            this.notify('alert', res.message);
            return;
        }
        this.permisos = res.data;
    }

    onSelected = async (item: any) => {
        this.selected = null;
        let status = item.selected ?? false;
        this.permisos.map(e => { e.selected = false; });
        item.selected = !status;
        if (item.selected) this.selected = item;
    }
}

