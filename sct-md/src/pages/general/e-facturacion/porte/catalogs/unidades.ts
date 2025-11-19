import { inject } from "aurelia-dependency-injection";
import { bindable, bindingMode, observable } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import { DataTable_DefaultConverter, DataTables } from "components/data-tables";

@inject(DataTables, Config)
export class Unidades {
   tableId = "unidades-catalogo";
   cfg: Configuration;
   @bindable({ defaultBindingBehavior: bindingMode.fromView })
   @observable
   version: string;

   constructor(private dt: DataTables, config: Config) {
      this.cfg = config.get();
   }

   attached() {
      this.dt.init({
         tableId: this.tableId,
         context: this,
         onloadcomplete: DataTable_DefaultConverter,
         options: {
            columnDefs: [
               {
                  targets: "_all",
                  visible: true,
                  searchable: true,
                  orderable: true,
               },
            ],
            ajax: {
               url: `${this.cfg.apis.fe.getPaginated}/port/${this.version}/peso`,
            },
            columns: [
               { data: "code" },
               { data: "name" },
               { data: "description" },
               { data: "note" },
               { data: "symbol" },
               { data: "flag" },
            ],
         },
      });
   }

   detached() {
      this.dt.destroy();
   }
}
