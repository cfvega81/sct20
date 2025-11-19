import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { Router } from "aurelia-router";
import { PageBase } from "components/page-base";
import { SettingsServices } from "services/settings-services";

@autoinject
export class Index extends PageBase {

    constructor(ea: EventAggregator, private settingsSvc: SettingsServices, private router: Router) {
        super(ea);
    }

}