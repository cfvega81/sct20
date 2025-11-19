import { inject } from 'aurelia-dependency-injection';
import { DataTables, DataTable_DefaultConverter } from "components/data-tables";
import { Config, Configuration } from 'components/config';
import { bindable, bindingMode, observable } from 'aurelia-framework';
let $ = window["$"];

@inject(DataTables, Config)
export class TasaCuota {
   tableId = "tasa-cuotas-catalogo";
   cfg: Configuration;
   @bindable({ defaultBindingBehavior: bindingMode.fromView })
   @observable
   version: string;
   initialized: boolean;
   stype: string = "tac";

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
               { data: 'type' },
               { data: 'minValue' },
               { data: 'maxValue' },
               { data: 'taxi' },
               { data: 'factor' },
               { data: 'translate' },
               { data: 'retention' }
            ]
         }
      });
      this.initialized = true;
   }

   detached() {
      this.dt.destroy();
   }
}
