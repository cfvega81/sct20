import { inject, PLATFORM } from "aurelia-framework";
import { ImprimirDocumentosContract } from "contracts/imprimir-documentos-contract";
import { PrinterServices, PrintRequest } from "services/printer-services";
import { NotifyComponent } from "./notify-component";
import { WaitComponent } from "./wait-component";
PLATFORM.moduleName("./notify-component");
PLATFORM.moduleName("./wait-component");

@inject(NotifyComponent, WaitComponent, PrinterServices)
export class ImprimirDocumentosComponent implements ImprimirDocumentosContract {
    constructor(
        private notify: NotifyComponent,
        private wait: WaitComponent,
        private printSvc: PrinterServices
    ) {

    }

    async imprimir(documentos: PrintRequest) {
        try {
            this.wait.on('Imprimiendo', 'Espera mientras se imprime el/los documento(s)');
            var res = await this.printSvc.generate(documentos);
            if (!res.status) {
                this.notify.warning(res.message);
                return;
            }
            this.notify.success(res.messsage);
        } catch (ex) {
            this.notify.error(ex);
        } finally {
            this.wait.off();
        }
    }
}