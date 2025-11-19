import { PageBase } from 'components/page-base';
import { EventAggregator } from 'aurelia-event-aggregator';
import { BancoTableComponent } from './components/banco-table-component';
import { BancoAddComponent } from './components/banco-add-component';
import { autoinject } from 'aurelia-framework';
import { BancoEditComponent } from './components/banco-edit-component';
import { BancoSuspendComponent } from './components/banco-suspend-component';
import { BancoActivateComponent } from './components/banco-activate-component';
import { BancoViewComponent } from './components/banco-view-component';
//const textHelp = require("helps/bancos.md").default;

@autoinject
export class Index extends PageBase {
    selected: any;

    constructor(ea: EventAggregator
        , private table: BancoTableComponent
        , private addComponent: BancoAddComponent
        , private editComponent: BancoEditComponent
        , private suspendComponent: BancoSuspendComponent
        , private activateComponent: BancoActivateComponent
        , private viewComponent: BancoViewComponent) {
        super(ea);
    }

    activate() {
        //this.setHelp(textHelp);
    }

    deactivate() {
        //this.clearHelp();
        super.deactivate();
    }

    attached() {
        var self = this;
        this.table.init(this, this.onSelected, this.onDeselected);
        super.attached();
    }

    onSelected(item: any) {
        this.selected = item;
    }

    onDeselected() {
        this.selected = null;
    }

    async add() {
        await this.addComponent.execute();
        this.table.refresh();
    }

    async edit() {
        await this.editComponent.execute(this.selected.bancoId);
        this.table.refresh();
    }

    async suspend() {
        await this.suspendComponent.execute(this.selected.bancoId);
        this.table.refresh();
    }

    async reactivate() {
        await this.activateComponent.execute(this.selected.bancoId);
        this.table.refresh();
    }

    async view() {
        await this.viewComponent.execute(this.selected.bancoId);
    }
}
