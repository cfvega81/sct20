import { inject } from 'aurelia-dependency-injection';
import { DataTables, DataTable_DefaultConverter } from "components/data-tables";
import { Config, Configuration } from 'components/config';
import { bindable, bindingMode, observable } from 'aurelia-framework';

@inject(DataTables, Config)
export class Autotransporte {
  tableId = "autotransporte-catalogo";
  cfg: Configuration;
  @bindable({ defaultBindingBehavior: bindingMode.fromView }) @observable version: string;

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
          { targets: "_all", visible: true, searchable: true, orderable: true }
        ],
        ajax: {
          url: `${this.cfg.apis.fe.getPaginated}/port/${this.version}/auto`
        },
        columns: [
          { data: 'code' },
          { data: 'name' },
          { data: 'axis' },
          { data: 'tires' }
        ]
      }
    });
  }

  detached() {
    this.dt.destroy();
  }
}
