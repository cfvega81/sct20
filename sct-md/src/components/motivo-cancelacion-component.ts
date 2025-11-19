import { DialogService } from "aurelia-dialog";
import { inject, PLATFORM } from "aurelia-framework";
import { MotivoCancelacionModel } from "models/comprobantes";
import { MotivoCancelacion } from "pages/helpers/motivo-cancelacion";
import { NotifyComponent } from "./notify-component";
PLATFORM.moduleName("./notify-component");

@inject(DialogService, NotifyComponent)
export class MotivoCancelacionComponent {
    constructor(private ds: DialogService, private notify: NotifyComponent) {

    }

    async execute(option: MotivoCancelacionOption): Promise<MotivoCancelacionModel> {
        const page = await this.ds.open({ viewModel: MotivoCancelacion, model: option, lock: true }).whenClosed();
        if (page.wasCancelled) {
            this.notify.warning('El usuario ha abortado el proceso de captura de motivo de cancelación.');
            return null;
        }
        return page.output;
    }
}

export class MotivoCancelacionOption {
    mostrarMotivoComprobante?: boolean = false;
}