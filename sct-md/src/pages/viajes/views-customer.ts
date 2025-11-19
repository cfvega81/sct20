import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject, PLATFORM } from "aurelia-framework";
import { Router } from "aurelia-router";
import { Config, Configuration } from "components/config";
import {
    DataTable_CurrencyConverter,
    DataTable_DateTimeConverter,
    DataTable_EstatusCancelacionContrareciboConverter,
    DataTable_FolioStringConverter,
    DataTable_QuantityConverter,
    DataTables,
} from "components/data-tables";
import { PageBase } from "components/page-base";
import { Utilities } from "components/utilities";
import { ClienteServices } from "services/cliente-services";
import { ViajeServices } from "services/viaje-services";
import { CancelarContrarecibo } from "./cancelar-contrarecibo";
import { ViewsDetails } from "./views-details";
PLATFORM.moduleName("./cancelar-contrarecibo");
PLATFORM.moduleName("./views-details");

@inject(
  EventAggregator,
  ViajeServices,
  Config,
  ClienteServices,
  DialogService,
  Router,
  CancelarContrarecibo
)
export class ViewsCustomer extends PageBase {
  title: string = "Contrarecibos de viaje del cliente ";
  tableId: string = "contrarecibos-viaje-clientes";
  dt: DataTables;
  configuration: Configuration;
  id: any;
  selected: any;
  cliente: any;

  constructor(
    ea: EventAggregator,
    private viajeSvc: ViajeServices,
    config: Config,
    private clienteSvc: ClienteServices,
    private ds: DialogService,
    private router: Router,
    private cancelarComponent: CancelarContrarecibo
  ) {
    super(ea, false);
    this.configuration = config.get();
  }

  async activate(params, routeConfig, navigationInstruction) {
    this.id = params.id;
    await this.getClientes();
  }

  async getClientes() {
    const res = await this.clienteSvc.get(this.id);
    if (!res.status) {
      this.notify("alert", res.message);
      return;
    }
    this.cliente = res.data;
  }

  async attached() {
    super.attached();
    await this.initDt();
  }

  async initDt() {
    var self = this;
    this.dt = new DataTables(Utilities.createHttpClient());
    this.dt.init({
      tableId: this.tableId,
      context: this,
      options: {
        columnDefs: [
          {
            targets: [0, 1, 2],
            visible: true,
            searchable: true,
            orderable: true,
          },
          {
            targets: "_all",
            visible: true,
            searchable: false,
            orderable: false,
          },
        ],
        ajax: {
          url: this.configuration.apis.viajes.getContrareciboPaginated,
        },
        columns: [
          { data: "folio", render: DataTable_FolioStringConverter },
          {
            data: "fecha",
            render: function (data, type) {
              return DataTable_DateTimeConverter(
                "YYYY-MM-DDTHH:mm:ss.SSS",
                "YYYY-MM-DD",
                "es-mx"
              )(data, type);
            },
            className: "text-center",
          },
          { data: "socio" },
          {
            data: "cantidad",
            className: "text-right",
            render: DataTable_QuantityConverter,
          },
          {
            data: "precioUnidad",
            className: "text-right",
            render: DataTable_CurrencyConverter,
          },
          {
            data: "total",
            className: "text-right",
            render: DataTable_CurrencyConverter,
          },
          { data: "viajes", className: "text-center" },
          {
            data: "estatus",
            className: "text-center",
            render: DataTable_EstatusCancelacionContrareciboConverter,
          },
        ],
        order: [
          [7, "desc"],
          [1, "desc"],
        ],
      },
      onprerequest: function (e, settings, data) {
        data.columns.push({
          data: "clienteId",
          name: "",
          orderable: false,
          searchable: true,
          search: {
            value: self.id,
            regex: false,
          },
        });
      },
      onSelected: function (e, dt, type, indexes) {
        self.selected = dt.rows(indexes).data()[0];
      },
      onDeselected: function (e, dt, type, indexes) {
        self.selected = null;
      },
    });
  }

  async registrarContrarecibo() {
    this.router.navigateToRoute("registrar-contrarecibo", {
      id: this.cliente.clienteId,
    });
  }

  async editarContrarecibo() {
    this.router.navigateToRoute("editar-contrarecibo", {
      id: this.selected.contrareciboViajeId,
    });
  }

  async cancelarContrarecibo() {
    await this.cancelarComponent.cancelar(this.selected);
    this.dt.refresh();
  }

  async verDetalle() {
    const res = await this.ds
      .open({ viewModel: ViewsDetails, model: this.selected, lock: true })
      .whenClosed();
  }
}
