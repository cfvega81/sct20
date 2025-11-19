import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { AureliaGridInstance, OnSelectedRowsChangedEventArgs, SlickEventData } from "aurelia-slickgrid";
import { PageBase } from "components/page-base";
import { SociosAlianzaGrid } from "models/cuotas";
import moment from "moment";
import { ImportadorServices } from "services/importador-services";
import { VisorCuotasComponent } from "./visor-cuotas-component";

@autoinject
export class Index extends PageBase {
    title: string = 'Importador de cuotas';
    okLabel: string = 'Aceptar';
    cancelLabel: string = 'Cerrar';
    socios: any[] = [];
    grid: SociosAlianzaGrid;
    onSelectedRowsChanged: (e: SlickEventData, data: OnSelectedRowsChangedEventArgs) => void;
    selected: any;

    constructor(ea: EventAggregator, private dc: DialogController, private importador: ImportadorServices, private visor: VisorCuotasComponent) {
        super(ea, true);
        this.grid = new SociosAlianzaGrid("grid-socios-deudores-container");
    }

    async obtenerSociosDeudores(): Promise<any> {
        return new Promise<any>(async (resolve, reject) => {
            try {
                var self = this;
                this.wait(true, "Obteniendo socios deudores de Alianza", "Espere mientras se obtiene la información...");
                this.socios = await this.importador.obtenerCuotasPendientes();
            } catch (ex) {
                reject(ex);
            } finally {
                this.wait(false);
            }
        });
    }

    async verCuotas() {
        this.selected.Cuotas = this.selected.Cuotas.map(e => {
            e.FechaCobro = moment(e.FechaCobro).toDate();
            return e;
        });
        var result = await this.visor.execute(this.selected);
        if (result) {
            await this.obtenerSociosDeudores();
        }
    }

    aureliaGridReady(aureliaGrid: AureliaGridInstance) {
        const self = this;
        this.grid.aureliaGrid = aureliaGrid;
        this.onSelectedRowsChanged = (e: SlickEventData, data: OnSelectedRowsChangedEventArgs) => {
            self.selected = undefined;
            data.rows.forEach(index => {
                self.selected = self.grid.aureliaGrid.slickGrid.getDataItem(index);
                return;
            });
        };
        this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.subscribe(this.onSelectedRowsChanged)
    }
}

