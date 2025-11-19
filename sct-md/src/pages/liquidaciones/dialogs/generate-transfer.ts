import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject, observable } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { BancoServices } from "services/banco-services";
import { LiquidacionesServices } from "services/liquidaciones-services";
import { SocioServices } from "services/socio-services";
import { GenerarTransferModel } from "types";

@autoinject
export class GenerateTransfer extends PageBase {
    title: string = 'Generar transferencia de liquidación para el socio ';
    okLabel: string = 'Transferir y generar poliza';
    cancelLabel: string = 'Cerrar';
    liquidacion: any;
    socio: any;
    bancos: any[];
    modelo: GenerarTransferModel;
    @observable banco: any;

    constructor(ea: EventAggregator, private dc: DialogController, private liquidacionSvc: LiquidacionesServices, private socioSvc: SocioServices, private bancoSvc: BancoServices) {
        super(ea, true);
    }

    bancoChanged(nv, ov) {
        if (nv) {
            this.modelo.bancoId = nv.bancoId;
            this.modelo.cuenta = nv.cuenta;
        }
    }

    async activate(params, routeConfig, navigationInstruction) {
        this.liquidacion = params;
        this.modelo = { bancoId: null, cuenta: null, referencia: null, liquidacionId: this.liquidacion.liquidacionId, fechaGeneracion: null };

        const res = await this.socioSvc.get(this.liquidacion.socioId);
        if (!res.status) {
            this.warning(res.message);
            this.dc.cancel();
            return;
        }
        this.socio = res.data;

        const resBancos = await this.bancoSvc.getByStatus(1);
        if (!resBancos.status) {
            this.warning(resBancos.message);
            this.dc.cancel();
            return;
        }
        this.bancos = resBancos.data;
    }

    async ok() {
        this.wait(true, "Generando transferencia de liquidación", `Espere mientras se genera la transferencia de la liquidación del socio ${this.socio.razonSocial}.`);
        try {
            const res = await this.liquidacionSvc.generateTransfer(this.modelo);
            if (!res.status) {
                this.warning(res.message);
                if (res.data && res.data.errors) {
                    this.errors = res.data.errors;
                }
                return;
            }
            this.success(res.message);
            this.dc.ok();
        } catch (error) {
            this.alert(error);
        } finally {
            this.wait(false);
        }
    }
}

