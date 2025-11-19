import { autoinject } from "aurelia-framework";
import { EventAggregator } from "aurelia-event-aggregator";
import { PageBase } from 'components/page-base';

@autoinject
export class Generales extends PageBase {
    catSelected = "";
    versionCfdi: string = "";

    constructor(ea: EventAggregator) {
        super(ea);
    }
}