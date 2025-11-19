import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { RealGenericResponse } from "models/generic";
import { GenerarLiquidacionesModel } from "models/liquidaciones";
import { LiquidacionesServices } from "services/liquidaciones-services";

@inject(EventAggregator, DialogController, LiquidacionesServices)
export class Generate extends PageBase {
    title = 'Generar liquidaciones';
    okLabel = 'Generar liquidaciones';
    cancelLabel = 'Cerrar';
    model: GenerarLiquidacionesModel;

    constructor(ea: EventAggregator, private dc: DialogController, private svc: LiquidacionesServices) {
        super(ea, true);
    }

    activate(params, routeConfig, navigationInstruction) {
        this.model = {};
    }

    attached() {
        super.attached();
    }

    deactivate(): void {
        super.deactivate();
    }

    limpiarFecha() {
        this.model.fechaPagoComprobante = undefined;
    }

    async ok() {
        this.wait(true, "Generación de Liquidaciones", "Espere mientras se generan las liquidaciones.");
        let response: RealGenericResponse<any> = {
            status: true,
            message: "Liquidaciones generadas con éxito"
        };
        try {
            if (this.model.socio) {
                this.model.socio.socioId = this.model.socio.id;
            }
            response = await this.svc.generate(this.model);
            if (!response.status) {
                this.warning(response.message);
                return;
            }

            if (response.data.errores.length) {
               const msg = response.data.errores.reduce((a, b) => `${a}</br>${b}`, 'Resultado de la generación de liquidaciones:');
               this.information(msg);
            }

            this.confirm({
                confirmLabel: 'Generación de Liquidaciones',
                message: `Se han generado ${response.data.cantidad} liquidacion(es).`,
                onCancel: false,
                onOk: () => { this.dc.ok(); }
            });
        } catch (error) {
            this.alert(response.message);
        } finally {
            this.wait(false);
        }
    }
}

