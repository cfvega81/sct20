/* eslint-disable @typescript-eslint/no-empty-function */
/* eslint-disable @typescript-eslint/no-this-alias */
import { DialogService } from "aurelia-dialog";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { PLATFORM, inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { NotifyComponent } from "components/notify-component";
import Enumerable from "linq";
import { DatoCartaPorteUbicacion, DatosCartaPorte, GenerarCartaPorteModel } from "models/comprobantes";
import { TableEOptions } from "resources/elements/table-e";
import { AddLocation } from "./components/add-location";
PLATFORM.moduleName('./components/add-location');

@inject(EventAggregator, DialogService, NotifyComponent)
export class S04LetterLocations implements IStepFlow<GenerarCartaPorteModel> {
    title = "Carta porte - ubicaciones";
    name = "s04-letter-locations";
    errorMessage = "Debe existir por lo menos una ubicación Origen y una ubicación Destino";
    model: GenerarCartaPorteModel;
    subs: Subscription;
    options: TableEOptions;
    items: Array<DatoCartaPorteUbicacion> = [];

    constructor(private ea: EventAggregator, private ds: DialogService, private notify: NotifyComponent) {
        this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
        const rq = new RegisterAction<GenerarCartaPorteModel>();
        rq.flow = this;
        ea.publish(FlowConstants.REGISTER, rq);
    }

    async init(model: GenerarCartaPorteModel) {
        this.model = model;
        this.model.datosCartaPorte = this.model.datosCartaPorte ?? new DatosCartaPorte();
        this.model.datosCartaPorte.ubicaciones = this.model.datosCartaPorte.ubicaciones ?? [];
        await this.initTableE();
    }

    detached() {
        this.subs.dispose();
    }

    validate(): boolean {
        this.model.datosCartaPorte.ubicaciones = this.items;
        const q = Enumerable.from(this.items);
        return q.where(e => e.tipo == 'Origen').any() && q.where(e => e.tipo == 'Destino').any();
    }

    next() {
        const rq = new MoveAction<GenerarCartaPorteModel>();
        rq.ver = '2';
        rq.from = this.name;
        rq.model = this.model;
        rq.to = "s05-letter-merchandise";
        this.ea.publish(FlowConstants.MOVE2, rq);
    }

    async initTableE() {
        this.options = {
            columns: [
                {
                    header: 'Tipo',
                    size: 'col-1',
                    property: 'tipo'
                },
                {
                    header: 'Identificador',
                    size: 'col-1',
                    property: 'code'
                },
                {
                    header: 'R.F.C.',
                    size: 'col-2',
                    property: 'rfc'
                },
                {
                    header: 'Fecha/Hora',
                    size: 'col-2',
                    property: 'fechaHora'
                },
                {
                    header: 'País',
                    size: 'col-2',
                    property: 'pais'
                },
                {
                    header: 'C.P.',
                    size: 'col-1',
                    property: 'codigoPostal'
                },
                {
                    header: 'Estado',
                    size: 'col-2',
                    property: 'estado'
                },
                {
                    header: '',
                    size: 'col-1',
                    property: 'code',
                    isAction: true,
                    actions: [
                        {
                            action: async (i) => { await this.edit(i); },
                            class: 'col-5 text-warning',
                            context: this,
                            icon: 'fa-edit',
                            title: 'Editar ubicación'
                        },
                        {
                            action: async (i) => {
                                const self = this;
                                this.notify.confirm('Quitar ubicación', '¿Deseas quitar la ubicación?', () => {
                                    self.items.splice(self.items.indexOf(i), 1);
                                }, () => { });
                            },
                            class: 'offset-1 col-5 text-danger',
                            context: this,
                            icon: 'fa-trash',
                            title: 'Quitar ubicación'
                        }
                    ]
                }
            ]
        }
    }

    async add(model: DatoCartaPorteUbicacion) {
        model = model || new DatoCartaPorteUbicacion();
        model.version = this.model.versionCfdi;
        const page = await this.ds.open({ viewModel: AddLocation, model, lock: true }).whenClosed();
        if (page.wasCancelled) {
            this.notify.warning('Se ha cancelado el registro de la ubicación');
            return;
        }
        await this.validateLocation(page.output);
    }

    async edit(model: DatoCartaPorteUbicacion) {
        if (!model) {
            this.notify.warning('No ha seleccionado ubicación a editar.');
            return;
        }
        const page = await this.ds.open({ viewModel: AddLocation, model, lock: true }).whenClosed();
        if (page.wasCancelled) {
            this.notify.warning('Se ha cancelado el registro de la ubicación');
            return;
        }
        await this.validateLocation(page.output, true);
    }

    async validateLocation(model: DatoCartaPorteUbicacion, isEdit = false) {
        const errMsg = 'Ya existe una ubicación con ese código, favor de corregirla';
        const q = Enumerable.from(this.items).where(e => e.code == model.code);
        if (!isEdit && q.any()) {
            this.notify.warning(errMsg);
            await this.add(model);
        } else if (!isEdit) {
            this.items.push(model);
        } else if (isEdit && q.count() > 1) {
            this.notify.warning(errMsg);
            await this.edit(model);
        }
    }
}
