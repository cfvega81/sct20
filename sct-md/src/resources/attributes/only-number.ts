import Enumerable from "linq";

const numeral = require('numeral');
const keys = ["Backspace", "Delete", "Tab"];

export class OnlyNumberCustomAttribute {
    static inject = [Element]

    constructor(private element: Element) { }

    attached() {
        this.element.addEventListener('keydown', this.onKeyDown);
    }

    detached() {
        this.element.removeEventListener('keydown', this.onKeyDown);
    }

    onKeyDown(event: KeyboardEvent) {
        const res = Enumerable.from(keys).contains(event.key);
        if (!numeral.validate(event.key) && !res) {
            event.preventDefault();
            return null;
        }
        return event;
    }
}