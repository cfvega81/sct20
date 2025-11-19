import { autoinject } from "aurelia-framework";
import { AuthorizationComponent } from "components/authorization-component";
import { Config, Configuration } from "components/config";
import { MotivoCancelacionComponent } from "components/motivo-cancelacion-component";
import { NotifyComponent } from "components/notify-component";
import { WaitComponent } from "components/wait-component";
import { LiquidacionesServices } from "services/liquidaciones-services";

@autoinject
export class CancelarLiquidacion {
    cfg: Configuration;

    constructor(config: Config, private motivoCancelacion: MotivoCancelacionComponent, private liquidacionSvc: LiquidacionesServices, private authorization: AuthorizationComponent, private notify: NotifyComponent, private wait: WaitComponent) {
        this.cfg = config.get();
    }

    async cancelar(liquidacion: any): Promise<boolean> {
        var self = this;
        return new Promise<boolean>(async (resolve, reject) => {
            let result = await this.notify.confirmAsync(
                "Cancelación de liquidación",
                `¿Desea proceder a la cancelación de la liquidación ${liquidacion.folio}?`);
            if (!result) {
                resolve(false);
            } else {
                try {
                    const motivo = await self.motivoCancelacion.execute({});
                    if (motivo == null) {
                        resolve(false);
                    } else {
                        var token = await this.authorization.requestAuthorizeAsync(this.cfg.apis.liquidaciones.cancel, `Se cancela la liquidación ${liquidacion.folio}.`);
                        this.wait.on("Cancelación de liquidación", "Espere mientras se realiza la cancelación de la liquidación");
                        try {
                            const response = await self.liquidacionSvc.cancel({
                                liquidacionId: liquidacion.liquidacionId,
                                motivo
                            }, token);
                            if (response.status) {
                                self.notify.success(response.message);
                            } else {
                                self.notify.warning(response.message);
                            }
                            resolve(true);
                        } catch (ex) {
                            reject(ex);
                        }
                        finally {
                            this.wait.off();
                        }
                    }
                } catch (error) {
                    this.notify.error(error);
                    reject(error);
                }
            }
        });
    }
}