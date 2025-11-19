import { EventAggregator } from 'aurelia-event-aggregator';
import { PLATFORM } from 'aurelia-framework';
import { FloatControlOptions } from 'pages/helpers/float-control';
import { Confirmation } from './notifier';
const $ = require("jquery");
PLATFORM.moduleName("./notifier");

export class PageBase {
   errors: any;
   ea: EventAggregator;
   isDialog: boolean;

   constructor(ea: EventAggregator, isDialog = false) {
      this.ea = ea;
      this.errors = {};
      this.isDialog = isDialog;
   }

   attached() {
      $('[data-bs-toggle]').tooltip();
   }

   deactivate() {
      if (!this.isDialog) {
         $('[data-bs-toggle]').tooltip('dispose');
      }
   }

   clearErrors() {
      for (const propName in this.errors) {
         if (Object.prototype.hasOwnProperty.call(this.errors, propName)) {
            this.errors[propName] = null;
         }
      }
   }

   setErrors(data: any) {
      this.errors = data.data.errors;
      this.notify('warning', data.message);
   }

   /** 
    * Envia una notificación
    * 
    * @param {string} type Tipo de notificación tip, info, success, warning, alert.
    * @param {string} message Mensaje a mostrar en la notificación.
    */
   notify(type, message) {
      this.ea.publish('notify', { type, message });
   }

   warning(message) {
      this.notify('warning', message);
   }

   alert(message) {
      this.notify('alert', message);
   }

   success(message) {
      this.notify('success', message);
   }

   information(message) {
      this.notify('info', message);
   }

   tip(message) {
      this.notify('tip', message);
   }

   confirm(option: Confirmation) {
      this.ea.publish('confirm', option);
   }

   wait(state: boolean, title?: string, comment?: string) {
      this.ea.publish("wait", {
         isVisible: state, title, comment
      });
   }

   setHelp(textHelp) {
      this.ea.publish("show-help", { textHelp });
   }

   clearHelp() {
      this.ea.publish("destroy-help");
   }

   setActions(options: FloatControlOptions) {
      this.ea.publish("float-action", options);
   }

   clearActions() {
      this.ea.publish("float-action-destroy", {});
   }

   setTopSearch(options) {
      this.ea.publish('top-search', options);
   }

   clearTopSearch() {
      this.ea.publish('top-search-destroy', {});
   }

   setBreadcrumbs(options) {
      this.ea.publish('cfv-bc', options);
   }

   clearBreadcrumbs() {
      this.ea.publish('cfv-bc-destroy', {});
   }

   isEmpty(value: string): boolean {
      return value == undefined || value == null || value == '';
   }
}
