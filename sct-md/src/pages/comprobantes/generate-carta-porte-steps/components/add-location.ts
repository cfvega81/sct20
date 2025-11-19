/* eslint-disable @typescript-eslint/no-explicit-any */
import { DialogController, DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject, observable } from "aurelia-framework";
import { CfvRegex } from "components/cfv-regex";
import { Config, Configuration } from "components/config";
import { CurrencyHandler, NumericHandler, ToUpper } from "components/html-events";
import { PageBase } from "components/page-base";
import { DatoCartaPorteUbicacion } from "models/comprobantes";
import moment from "moment";
import numeral from "numeral";
import { PaginatedRequest } from "resources/elements/select-e";
import { FeServices } from "services/fe-services";
import { Clientes } from "../../../search/clientes";

@inject(EventAggregator, DialogController, DialogService, FeServices, Config)
export class AddLocation extends PageBase {
    title = 'Agregar ubicación';
    okLabel = 'Aceptar';
    cancelLabel = 'Cerrar';
    targets: Array<string> = [
        "Origen",
        "Destino"
    ];
    model: DatoCartaPorteUbicacion;
    errors: any = {};
    code = 0;
    distancia = 0;
    RfcCaseEvent: (event: KeyboardEvent) => void;
    cCode: NumericHandler;
    cDistancia: CurrencyHandler;
    @observable codigoPostal: string;
    cfg: Configuration;
    pais: any;
    estado: any;
    municipio: any;
    localidad: any;
    ignorarLocalidad = false;

    constructor(ea: EventAggregator, private readonly dc: DialogController, private readonly ds: DialogService, private readonly feSvc: FeServices, config: Config) {
        super(ea, true);
        this.cfg = config.get();
    }

    async codigoPostalChanged(newValue, oldValue) {
        this.model.codigoPostal = newValue;
        try {
            this.wait(true, 'Recuperando información...', 'Espere mientras se recupera información');
            const resCop = await this.feSvc.getPaginated2(this.requestCop(this.model.codigoPostal), `${this.cfg.apis.fe.getPaginated}/cfdi/${this.model.version}/cop`);
            let codPos: any = {};
            if (resCop.recordsFiltered) {
                codPos = resCop.data[0].rootElement;
            }

            this.pais = {};
            this.estado = {};
            this.municipio = {};
            this.localidad = {};

            const resLoc = await this.feSvc.getPaginated2(this.requestLoc(codPos.location, codPos.state), `${this.cfg.apis.fe.getPaginated}/cfdi/${this.model.version}/loc`);
            if (resLoc.recordsFiltered) {
                this.localidad = resLoc.data[0].rootElement;
            }

            const resMun = await this.feSvc.getPaginated2(this.requestMun(codPos.city, codPos.state), `${this.cfg.apis.fe.getPaginated}/cfdi/${this.model.version}/mun`);
            if (resMun.recordsFiltered) {
                this.municipio = resMun.data[0].rootElement;
            }

            const resEst = await this.feSvc.getPaginated2(this.requestEst(codPos.state), `${this.cfg.apis.fe.getPaginated}/cfdi/${this.model.version}/est`);
            if (resEst.recordsFiltered) {
                this.estado = resEst.data[0].rootElement;
            }

            const resPai = await this.feSvc.getPaginated2(this.requestPai(this.estado.parent_code), `${this.cfg.apis.fe.getPaginated}/cfdi/${this.model.version}/pai`);
            if (resPai.recordsFiltered) {
                this.pais = resPai.data[0].rootElement;
            }
        }
        catch (ex) {
            this.alert(ex);
        } finally {
            this.wait(false);
        }
    }

    async findRfc() {
      const pageResult = await this.ds.open({
         viewModel: Clientes,
         lock: true
      }).whenClosed();
      if (!pageResult.wasCancelled) {
         this.model.rfc = pageResult.output.rfc;
      }
    }

    requestCop(value: string): PaginatedRequest {
        return {
            columns: [{ data: 'code', orderable: false, name: 'code', search: { regex: false, value }, searchable: true }],
            draw: 1, length: 1, order: [{ column: 0, dir: 'asc' }], search: null, start: 0
        };
    }

    requestPai(value: string): PaginatedRequest {
        return {
            columns: [{ data: 'code', orderable: false, name: 'code', search: { regex: false, value }, searchable: true }],
            draw: 1, length: 1, order: [{ column: 0, dir: 'asc' }], search: null, start: 0
        };
    }

    requestEst(value: string): PaginatedRequest {
        return {
            columns: [{ data: 'code', orderable: false, name: 'code', search: { regex: false, value }, searchable: true }],
            draw: 1, length: 1, order: [{ column: 0, dir: 'asc' }], search: null, start: 0
        };
    }

    requestMun(value: string, value2: string): PaginatedRequest {
        return {
            columns: [
                { data: 'code', orderable: false, name: 'code', search: { regex: false, value }, searchable: true },
                { data: 'parent_code', orderable: false, name: 'parent_code', search: { regex: false, value: value2 }, searchable: true }
            ],
            draw: 1, length: 1, order: [{ column: 0, dir: 'asc' }], search: null, start: 0
        };
    }

    requestLoc(value: string, value2: string): PaginatedRequest {
        return {
            columns: [
                { data: 'code', orderable: false, name: 'code', search: { regex: false, value }, searchable: true },
                { data: 'parent_code', orderable: false, name: 'parent_code', search: { regex: false, value: value2 }, searchable: true }
            ],
            draw: 1, length: 1, order: [{ column: 0, dir: 'asc' }], search: null, start: 0
        };
    }

    activate(params, _routeConfig, _navigationInstruction) {
        this.model = params;
        this.RfcCaseEvent = ToUpper;
        this.code = this.model.code != undefined
            ? numeral(this.model.code.replace(CfvRegex.carta_porte_ubicacion_tipo_code, '')).value()
            : 0;
        this.cCode = new NumericHandler(this, (value, index) => {
            this.code = value;
        }, 6);
        this.distancia = this.model.distancia;
        this.cDistancia = new CurrencyHandler(this, (value, index) => {
            this.model.distancia = value;
        });
    }

    validate() {
        this.errors = {};
        let isValid = true;
        if (!CfvRegex.carta_porte_ubicacion_tipo.test(this.model.tipo)) {
            this.errors.tipo = 'Debe seleccionar el tipo de ubicación';
            isValid = false;
        }
        if (this.code < 1) {
            this.errors.code = 'El código debe ser mayor que 0.';
            isValid = false;
        }
        if (!CfvRegex.rfc.test(this.model.rfc)) {
            this.errors.rfc = 'Debe especificar un R.F.C válido';
            isValid = false;
        }
        if (this.model.fechaHora == undefined || !moment(this.model.fechaHora).isValid()) {
            this.errors.fechaHora = 'Debe especificar una fecha y hora valida.';
            isValid = false;
        }
        if (this.pais == undefined) {
            this.errors.pais = "Debe seleccionar un país.";
            isValid = false;
        }
        if (this.estado == undefined) {
            this.errors.estado = "Debe seleccionar el estado.";
            isValid = false;
        }
        if (this.municipio == undefined) {
            this.errors.municipio = "Debe seleccionar el municipio.";
            isValid = false;
        }
        if (!this.ignorarLocalidad && this.localidad == undefined) {
            this.errors.localidad = "Debe seleccionar la localidad.";
            isValid = false;
        }
        if (!this.model.codigoPostal) {
            this.errors.codigoPostal = "Debe especificar el código postal.";
            isValid = false;
        }
        if (this.model.tipo == 'Destino' && (this.model.distancia == undefined || this.model.distancia <= 0)) {
            this.errors.distancia = "Debe especificar la distancia.";
            isValid = false;
        }

        const codeType = this.model.tipo == 'Origen' ? 'OR' : this.model.tipo == "Destino" ? 'DE' : '';
        const codeNumber = numeral(this.code).format('000000');
        this.model.code = `${codeType}${codeNumber}`;
        if (this.pais) {
            this.model.paisCode = this.pais.code;
            this.model.pais = this.pais.name;
        }
        if (this.estado) {
            this.model.estadoCode = this.estado.code;
            this.model.estado = this.estado.name;
        }
        if (this.municipio) {
            this.model.municipioCode = this.municipio.code;
            this.model.municipio = this.municipio.name;
        }
        if (this.localidad && !this.ignorarLocalidad) {
            this.model.localidadCode = this.localidad.code;
            this.model.localidad = this.localidad.name;
        } else if (this.ignorarLocalidad) {
            this.model.localidadCode = null;
            this.model.localidad = null;
        }

        return isValid;
    }

    ok() {
        if (!this.validate()) {
            this.warning('Uno o mas campos no cumplen con las validaciones');
            return;
        }
        this.dc.ok(this.model);
    }

}

