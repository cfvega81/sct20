import { inject } from "aurelia-dependency-injection";
import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { Router } from "aurelia-router";
import { Config, Configuration } from "components/config";
import {
  DataTable_CurrencyConverter,
  DataTables,
} from "components/data-tables";
import { PageBase } from "components/page-base";
import { Utilities } from "components/utilities";
import { Clientes } from "pages/search/clientes";

@inject(Router, DialogService, Config, EventAggregator)
export class Index extends PageBase {
  tableId = "viajes-table";
  tableIdODT = "odts-table";
  cfg: Configuration;
  paths: Configuration;
  selected: any;
  showODT: boolean = false;
  dt: DataTables;
  dtOdt: DataTables;

  constructor(
    private router: Router,
    private ds: DialogService,
    config: Config,
    ea: EventAggregator
  ) {
    super(ea);
    this.cfg = config.get();
    this.paths = config.getPaths();
  }

  attached() {
    super.attached();
    this.initDt();
    this.initDtODT();
  }

  initDt() {
    var self = this;
    this.dt = new DataTables(Utilities.createHttpClient());
    this.dt.init({
      tableId: this.tableId,
      context: this,
      options: {
        columnDefs: [
          {
            targets: [2, 3],
            visible: true,
            searchable: false,
            orderable: false,
          },
          { targets: "_all", visible: true, searchable: true, orderable: true },
        ],
        ajax: {
          url: this.cfg.apis.viajes.getPaginated,
        },
        columns: [
          { data: "rfc" },
          { data: "razonSocial" },
          { data: "noViajes" },
          { data: "importe", render: DataTable_CurrencyConverter },
        ],
      },
      onSelected: function (e, dt, type, indexes) {
        self.selected = dt.rows(indexes).data()[0];
      },
      onDeselected: function (e, dt, type, indexes) {
        self.selected = null;
      },
    });
  }

  initDtODT() {
    var self = this;
    this.dtOdt = new DataTables(Utilities.createHttpClient());
    this.dtOdt.init({
      tableId: this.tableIdODT,
      onSelected: function (e, dt, type, indexes) {
        self.selected = dt.rows(indexes).data()[0];
      },
      onDeselected: function (e, dt, type, indexes) {
        self.selected = null;
      },
      context: this,
      options: {
        columnDefs: [
          {
            targets: [3, 4],
            visible: true,
            searchable: false,
            orderable: false,
          },
          { targets: "_all", visible: true, searchable: true, orderable: true },
        ],
        ajax: {
          url: this.cfg.apis.viajes.getPaginatedODT,
        },
        columns: [
          { data: "rfc" },
          { data: "razonSocial" },
          { data: "noOdts" },
          { data: "noViajes" },
          { data: "importe", render: DataTable_CurrencyConverter },
        ],
      },
    });
  }

  cambiarVista() {
    this.showODT = !this.showODT;
    this.selected = null;
    if (this.showODT) {
      this.dtOdt.refresh();
    } else {
      this.dt.refresh();
    }
  }

  async registrarContrarecibo() {
    if (this.selected == null) {
      var win = await this.ds
        .open({ viewModel: Clientes, model: {}, lock: true })
        .whenClosed();
      if (win.wasCancelled) {
        return;
      }
      this.selected = win.output;
    }

    this.router.navigateToRoute("registrar-contrarecibo", {
      id: this.selected.clienteId,
    });
  }

  async registrarOrdenViaje() {
    if (this.selected == null) {
      var win = await this.ds
        .open({ viewModel: Clientes, model: {}, lock: true })
        .whenClosed();
      if (win.wasCancelled) {
        return;
      }
      this.selected = win.output;
    }

    this.router.navigateToRoute("registrar-odt", {
      id: this.selected.clienteId,
    });
  }

  async verOdts() {
    this.router.navigateToRoute("views-odts", { id: this.selected.clienteId });
  }

  async verCliente() {
    this.router.navigateToRoute("views-customer", {
      id: this.selected.clienteId,
    });
  }
}
