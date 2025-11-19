import {
   AureliaGridInstance,
   Column,
   Formatter,
   Formatters,
   GridOption,
} from "aurelia-slickgrid";
import numeral from "numeral";

export abstract class BaseGrid {
   options: GridOption;
   columnDefinitions: Column[];
   aureliaGrid!: AureliaGridInstance;
   args: any[];

   constructor(args: any[]) {
      this.args = args;
      this.initialize();
   }

   abstract initialize();

   deleteCommand(id: string, deleteFunction: (_e, args) => void): Column {
      return {
         id: "delete",
         field: id,
         excludeFromColumnPicker: true,
         excludeFromGridMenu: true,
         excludeFromHeaderMenu: true,
         formatter: Formatters.deleteIcon,
         minWidth: 30,
         maxWidth: 30,
         onCellClick: (_e: Event, args: any) => {
            deleteFunction(_e, args);
         },
      };
   }

   monedaFormatter: Formatter = (
      row,
      cell,
      value,
      columDef,
      dataContext,
      grid
   ) => {
      return numeral(value).format("$0,0.00");
   };

   estatusFormatter: Formatter = (
      row,
      cell,
      value,
      columDef,
      dataContext,
      grid
   ) => {
      return `<em class='fas fa-${value ? "check" : "times"} text-${
         value ? "success" : "danger"
      }'></em>`;
   };
}
