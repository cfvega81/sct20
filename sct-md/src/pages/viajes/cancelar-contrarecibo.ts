import { inject } from "aurelia-framework";
import { MotivoCancelacionComponent } from "components/motivo-cancelacion-component";
import { NotifyComponent } from "components/notify-component";
import { WaitComponent } from "components/wait-component";
import { ViajeServices } from "services/viaje-services";

@inject(MotivoCancelacionComponent, ViajeServices, NotifyComponent, WaitComponent)
export class CancelarContrarecibo {
    constructor(private motivoComponent: MotivoCancelacionComponent, private viajeSvc: ViajeServices, private notify: NotifyComponent, private waitComponent: WaitComponent) {

    }

    async cancelar(contrarecibo: any) {
        const self = this;
        this.notify.confirm(
            "Cancelación de contrarecibo de viaje",
            `¿Desea proceder a la cancelación del contrarecibo de viaje ${contrarecibo.folio}?`
            , async () => {
                try {
                    const motivo = await self.motivoComponent.execute({});
                    if (motivo == null) return;
                    this.waitComponent.on("Cancelación de contrarecibo de viaje", "Espere mientras se realiza la cancelación del contrarecibo de viaje");
                    const response = await self.viajeSvc.cancelarContrarecibo({
                        contrareciboId: contrarecibo.contrareciboViajeId,
                        motivo
                    });
                    if (response.status) {
                        self.notify.success(response.message);
                    } else {
                        self.notify.warning(response.message);
                    }
                } catch (error) {
                    this.notify.error(error);
                } finally {
                    this.waitComponent.off();
                }
            });
    }
}

