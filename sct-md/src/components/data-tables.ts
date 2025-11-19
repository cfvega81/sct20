/* eslint-disable @typescript-eslint/no-this-alias */
/* eslint-disable @typescript-eslint/no-empty-function */
import { inject } from "aurelia-dependency-injection";
import { HttpClient } from "aurelia-fetch-client";
import env from "config/environment.json";
import numeral from "numeral";
import 'jquery';
import 'datatables.net-bs4';
import 'datatables.net-select'
import 'datatables.net-responsive-bs4';
import moment from 'moment';

@inject(HttpClient)
export class DataTables {
   t: any;
   isAjax = false;
   initialized = false;

   constructor(private hc: HttpClient) {}

   init(config: DataTableConfig) {
      const id = `#${config.tableId}`;
      const $table = $(id);
      let $t;
      if ($.fn.dataTable.isDataTable(id)) {
         $t = this.t = $table.DataTable();
      } else {
         config.options.dom =
            config.options.dom ||
            '<"top"i>tr<"row"<"col-lg-4 col-md-4"l><"col-lg-8 col-md-8"p>><"clear">';
         if (config.options.ajax) {
            this.isAjax = true;
            config.options.serverSide = true;
            config.options.ajax.method = "post";
            config.options.ajax.headers = {
               Authorization: this.hc.defaults.headers["Authorization"],
               "SCT-Version": this.hc.defaults.headers["SCT-Version"],
            };
         }
         config.options.language = env.lang.dataTable;

         config.options.lengthMenu = config.options.lengthMenu || [
            10,
            25,
            50,
            100,
            "All",
         ];
         config.onprerequest = config.onprerequest || function () {};
         config.onloadcomplete = config.onloadcomplete || function () {};
         config.onSelected = config.onSelected || function () {};
         config.onDeselected = config.onDeselected || function () {};
         config.onDblClick = config.onDblClick || function () {};

         config.options.serverSide = config.options.serverSide || false;
         config.options.info = config.options.info || false;
         config.options.paging = config.options.paging || true;
         config.options.ordering = config.options.ordering || true;
         config.options.processing = config.options.processing || true;
         config.options.select = config.options.select || "single";
         config.options.columnDefs = config.options.columnDefs || [
            {
               target: "_all",
               visible: true,
               searchable: true,
               orderable: true,
            },
         ];

         const onInitComplete = function () {
            this.api()
               .columns()
               .every(function () {
                  const that = this;
                  let debounce: ReturnType<typeof setTimeout>;
                  $("input", this.footer()).on(
                     "keyup change clear",
                     function () {
                        clearTimeout(debounce);
                        debounce = setTimeout(
                           (v) => {
                              if (that.search() !== v) {
                                 that.search(v).draw();
                              }
                           },
                           250,
                           (this as HTMLInputElement).value
                        );
                     }
                  );
               });
         };

         config.options.initComplete =
            config.options.initComplete || onInitComplete;

         if (config.options.ajax) {
            $table.on("preXhr.dt", function (e, settings, data) {
               config.onprerequest(e, settings, data);
            });
            $table.on("xhr.dt", function (e, settings, data, xhr) {
               config.onloadcomplete(e, settings, data, xhr);
            });
         }

         $t = this.t = $table.DataTable(config.options);

         this.t
            .on("select", config.onSelected)
            .on("deselect", config.onDeselected)
            .on("dblclick", 'tr', config.onDblClick)
            .on("draw", () => {});
         
         let resizeTimer;

         $(window).on('resize', function() {
            clearTimeout(resizeTimer);
            if ($t != undefined) {
               resizeTimer = setTimeout(function () {
                  $t.columns.adjust().responsive.recalc();
               }, 200);
            }
         });
         //$table
      }
      this.initialized = true;
   }

   refresh(data?: any) {
      setTimeout(
         (tis) => {
            if (tis.isAjax) {
               tis.t.ajax.reload().draw();
            } else if (data) {
               tis.t.clear();
               tis.t.rows.add(data)
               this.t.draw();
               window["__data"] = data;
               window["__tabl"] = tis.t;
            }
         },
         250,
         this
      );
   }

   getParameters(): any {
      return this.t.ajax.params();
   }

   clear() {
      this.t.clear().draw();
   }

   refreshUrl(url: string) {
      this.t.ajax.url(url).load();
   }

   destroy() {
      this.t.destroy(false);
   }
}

export function DataTable_RootElementConverter(_e, _settings, json, _xhr) {
   json.data = json.data.map((d) => d.rootElement);
}

export function DataTable_JsonElementConverter(_e, _settings, json, _xhr) {
   json.data = json.data.map((d) => JSON.parse(d));
}

export function DataTable_DefaultConverter(e, settings, json, xhr) {
   DataTable_RootElementConverter(e, settings, json, xhr);
}

export function DataTable_FolioStringConverter(e, _settings, _json, _xhr) {
   const [folio, serie] = e.split("-");
   return `${parseInt(folio)}-${serie}`;
}

export function DataTable_CurrencyConverter(data) {
   const number = numeral(data).format("$ (0,0.00)");
   return number;
}

export function DataTable_QuantityConverter(data) {
   const number = numeral(data).format("(0,0.000000)");
   return number;
}

export function DataTable_DateConverter(data) {
   const number = moment(data).locale("es").format("DD-MMM-YYYY");
   return number;
}

export function DataTable_EstatusCancelacionContrareciboConverter(data, type) {
   if (type === "display") {
      const title = data ? "Activo" : "Cancelado";
      const className = data ? "check-circle text-success" : "ban text-danger";
      return `<em class='fas fa-fw fa-${className}' title="${title}"></em>`;
   }
   return data;
}

export function DataTable_TipoMovimientoCajaConverter(data) {
   return data == 1 ? "Entrada" : "Salida";
}

export function DataTable_TimeStampConverter(data) {
   const secs = "0" + data.seconds;
   const hour = "0" + data.hours;
   const minu = "0" + data.minutes;
   return `${hour.substring(hour.length - 2)}:${minu.substring(
      minu.length - 2
   )}:${secs.substring(secs.length - 2)}`;
}

export function DataTable_DateTimeStampConverter(dateCol, hourCol) {
   return function(_d, _t, row) {
      const datepart = DataTable_DateConverter(row[dateCol]);
      const timepart = DataTable_TimeStampConverter(row[hourCol]);
      return `${datepart} ${timepart}`;
   }
}

export function DataTable_DateTimeConverter(
   from: string,
   to: string,
   locale: string
) {
   if (arguments.length === 1) {
      locale = "es";
      to = from;
      from = "YYYY-MM-DD";
   } else if (arguments.length === 2) {
      locale = "es";
   }

   return function (d, type) {
      if (!d) {
         return type === "sort" || type === "type" ? 0 : d;
      }

      const m = moment(d, from, locale, false);

      return m.format(type === "sort" || type === "type" ? "x" : to);
   };
}

export function DataTable_PhoneConverter(data) {
   return `(${data.substr(0, 3)})-${data.substr(3, 3)}-${data.substr(6)}`;
}

export function DataTable_RFCConverter(data) {
   const rfc =
      data.length == 13
         ? DataTable_RFCFisicaParser(data)
         : DataTable_RFCMoralParser(data);
   return rfc;
}

function DataTable_RFCMoralParser(data) {
   return `${data.substr(0, 3)}-${data.substr(3, 6)}-${data.substr(9)}`;
}

function DataTable_RFCFisicaParser(data) {
   return `${data.substr(0, 4)}-${data.substr(4, 6)}-${data.substr(10)}`;
}

export class DataTableConfig {
   tableId: string;
   context: any;
   onprerequest?: (e:any, s:any, d:any, x?: any) => void;
   onloadcomplete?: (e:any, s:any, d:any, x?: any) => void;
   onSelected?: (e, dt, type, indexes) => void;
   onDeselected?: (e, dt, type, indexes) => void;
   onDblClick?: (e) => void;
   options: DataTableOptions;
}

export class DataTableOptions {
   dom?: string;
   ajax?: any;
   data?: any;
   language?: any;
   info?: boolean;
   paging?: boolean;
   ordering?: boolean;
   processing?: boolean;
   serverSide?: boolean;
   select?: string;
   columnDefs?: any;
   columns: Array<any>;
   initComplete?: () => void;
   lengthMenu?: any[];
   order?: any[];
}
