import { inject } from 'aurelia-dependency-injection';
import { DataTables, DataTable_DefaultConverter } from "components/data-tables";
import { Config, Configuration } from 'components/config';
import { bindable, bindingMode, observable } from 'aurelia-framework';
let $ = window["$"];

@inject(DataTables, Config)
export class FormaPago {
    tableId = "forma-pago-catalogo";
    cfg: Configuration;
    @bindable({ defaultBindingBehavior: bindingMode.fromView })
    @observable
    version: string;
    initialized: boolean;
    stype: string = "fdp";

    constructor(private dt: DataTables, config: Config) {
        this.cfg = config.get();
    }

    versionChanged() {
        if (this.initialized) {
            this.dt.refreshUrl(`${this.cfg.apis.fe.getPaginated}/cfdi/${this.version}/${this.stype}`);
        }
    }

    attached() {
        this.dt.init({
            tableId: this.tableId,
            context: this,
            onloadcomplete: DataTable_DefaultConverter,
            options: {
                columnDefs: [
                    { targets: "_all", visible: true, searchable: true, orderable: true }
                ],
                ajax: {
                    url: `${this.cfg.apis.fe.getPaginated}/cfdi/${this.version}/${this.stype}`
                },
                columns: [
                    { data: 'code' },
                    { data: 'name' },
                    { data: 'banked' },
                    { data: 'patternOrd' },
                    { data: 'patternBen' }
                ]
            }
        });
        this.initialized = true;
    }

    detached() {
        this.dt.destroy();
    }
}
