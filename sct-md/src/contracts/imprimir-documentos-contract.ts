import { PrintRequest } from "services/printer-services";

export interface ImprimirDocumentosContract {
    imprimir(documentos: PrintRequest);
}