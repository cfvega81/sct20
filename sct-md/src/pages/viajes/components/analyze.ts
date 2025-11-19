import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject, inject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { TipoConciliacion } from "models/viajes";
import { ViajeServices } from "services/viaje-services";

@autoinject
export class Analyze extends PageBase {
    title: string = 'Analizar contrarecibo de viaje';
    okLabel: string = 'Aceptar';
    cancelLabel: string = 'Cerrar';
    facturas: any;
    liquidaciones: any;

    constructor(ea: EventAggregator, private dc: DialogController, private viajeServices: ViajeServices) {
        super(ea, true);
    }

    async activate(params, routeConfig, navigationInstruction) {
        await this.init(params.contrareciboViajeId);
    }

    async init(contrareciboViajeId: number) {
        const result = await this.viajeServices.conciliacion({
            id: contrareciboViajeId,
            tipo: TipoConciliacion.Viaje
        });
        if (result.status) {
            result.data.facturas.map(f => {
                f.uuid = f.uUID;
            });
            this.facturas = result.data.facturas;
            this.liquidaciones = result.data.liquidaciones;
        }
    }
}

