import { BindingEngine, inject, observable } from 'aurelia-framework';
import { bindable } from "aurelia-templating";
import * as momentLoad from 'moment';
import numeral from 'numeral';
const moment = momentLoad.default;

@inject(BindingEngine)
export class TableE {
   @bindable @observable options: TableEOptions;
   @bindable items: Array<any>;
   @bindable onSelected: (selected) => void;
   private fnSelectionMode: any = {};

   constructor(private be: BindingEngine) {
      this.fnSelectionMode[SelectionMode.Desactivado] = function (_item: any) { return; };
      this.fnSelectionMode[SelectionMode.Un_Renglon] = function (item: any) {
         const value = item.selected ?? false;
         this.items.map(e => {
            e.selected = false;
         });
         item.selected = !value;
         if(this.onSelected != null) {
            this.onSelected(item);
         }
      };
      this.fnSelectionMode[SelectionMode.Muchos_Renglones] = function (item: any) {
         const value = item.selected ?? false;
         item.selected = !value;
         if(this.onSelected != null) {
            this.onSelected(item);
         }
      };
   }

   optionsChanged(newValue: TableEOptions) {
      newValue.selectionMode = newValue.selectionMode ?? SelectionMode.Desactivado;
      newValue.columns.forEach((column: TableEColumn, index) => {
         column.shake = column.shake ?? false;
         column.render = column.render ?? TableENoneFormat;
         column.isAction = column.isAction ?? false;
         column.actions = column.actions ?? [];
         column.hasFooter = column.hasFooter ?? column.agregate != null;
         column.agregate = column.agregate ?? TableENoneAgregate;
         column.canEdit = column.canEdit ?? false;
         if (column.hasFooter) {
            column.footer = new TableEFooter(column.agregate, column.format, column.render, newValue.columns[index].property, this.items);
         }
         if (column.isAction) {
            column.actions.forEach(action => {
               action.execute = (item) => {
                  action.action.call(action.context, item);
               };
            });
         }
      });
   }

   select(item: any) {
      this.fnSelectionMode[this.options.selectionMode].call(this, item);
   }
}

export class TableEOptions {
   columns: Array<TableEColumn>;
   selectionMode?: SelectionMode;
}

export enum SelectionMode {
   Desactivado = 0,
   Un_Renglon = 1,
   Muchos_Renglones = 2
}

export class TableEColumn {
   header: string;
   size: string;
   property: string;
   hasFooter?: boolean;
   format?: string;
   render?: Function;
   canEdit?: boolean;
   isAction?: boolean;
   shake?: boolean;
   validation?: IValidation;
   agregate?: Function;
   footer?: TableEFooter;
   onChange?: (v: any) => void;
   actions?: TableEAction[];
}

export class TableEAction {
   class: string;
   icon: string;
   title: string;
   context: any;
   action: Function;
   execute?: Function;
}

export class TableEFooter {
   constructor(private agregate: Function, private format: string, private render: Function, private property: string, private collection: Array<any>) {
   }

   get display(): string {
      if (this.property && this.collection)
         return this.render(this.agregate(this.property, this.collection), this.format);
      else
         return "";
   }
}

export function TableENoneFormat(v, f) {
   return v;
}

export function TableECurrencyFormat(v, f) {
   return numeral(v).format(f || "$ (0,0.00)");
}

export function TableENumericFormat(v, f) {
   return numeral(v).format(f || "(0,0.000000)");
}


export function TableEDateFormat(v, f) {
   return moment(v).format(f || "DD-MM-YYYY")
}

export function TableENoneAgregate(p, c) {
   return 0;
}

export function TableESumAgregate(p, c) {
   let sum = 0;
   c.forEach(item => {
      sum += item[p];
   });
   return sum;
}

export function TableECountAgregate(p, c) {
   return c.length;
}

export interface IValidation {
   validate(model: any);
}
