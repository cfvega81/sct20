import { inject, bindable } from 'aurelia-framework';
import { ToUpper, ToLower, ToNothing } from "components/html-events";

@inject(Element)
export class CfvTextCustomElement {
    CaseEvent: (e: KeyboardEvent) => void;

    @bindable label: string;
    @bindable value: any;
    @bindable readOnly: boolean;
    @bindable maxLength: number;
    @bindable hasError: boolean;
    @bindable errorText: string;

    constructor(private element: Element) {
    }

    attached() {
        this.CaseEvent = ToUpper;
    }
}
