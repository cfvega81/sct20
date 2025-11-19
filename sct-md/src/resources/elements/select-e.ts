import { bindable, bindingMode, observable } from 'aurelia-framework';
import { inject } from "aurelia-dependency-injection";
import { BaseService } from 'services/base-service';
const $ = require('jquery');

@inject(Element)
export class SelectE {
   @bindable name: string;
   @bindable options: any;
   @bindable({ defaultBindingMode: bindingMode.twoWay }) @observable value: Array<any>;
   $select: any;

   constructor(private element: Element) {

   }

   valueChanged(newValue, oldValue) {
      if (newValue.length == 0) {
         if (this.$select == null)
            this.initSelect();
         if (this.$select.hasClass('select2-hidden-accessible'))
            this.$select.select2('destroy');
         this.$select.select2(this.options);
         this.$select.val(null).trigger('change');
      }
   }

   initSelect() {
      let select = this.element.querySelector(`select[name="${this.name}"]`);
      if (this.options.multiple) {
         select.setAttribute("multiple", "multiple");
      }
      this.$select = $(select).select2(this.options);
   }

   attached() {
      let self = this;
      this.initSelect();
      this.$select
         .on('select2:select', function (e) {
            self.value = self.value || [];
            if (!self.options.multiple)
               self.value = [];
            self.value.push(e.params.data.id);
            (self.options.onSelect || function (v) { }).call(self.options.context, e.params.data);
         });
      this.$select
         .on('select2:unselect', function (e) {
            self.value = self.value || [];
            if (!self.options.multiple)
               self.value = [];
            let ndx = self.value.indexOf(parseInt(e.params.data.id));
            self.value.splice(ndx, 1);
            (self.options.onUnselect || function (v) { }).call(self.options.context, e.params.data);
         });
   }

   detached() {
      this.$select.off('select2:select');
      this.$select.off('select2:unselect');
   }
}

class PaginatedTransport {

   constructor(private svc: BaseService, private propertyName: string, private map: Function) {
   }

   contador = 0;
   pagina = 0;
   lastSearch = "";

   async paginatedTransport(data, success, failure, context, paginatedUrl: string = null) {
      let request = new PaginatedRequest();
      if (this.lastSearch != data.term) {
         this.pagina = 0;
         this.lastSearch = data.term;
      }
      var l = context;
      request.draw = this.contador++;
      request.columns = [];
      request.columns.push({
         searchable: true,
         search: {
            value: data.term,
            regex: false
         },
         data: this.propertyName,
         name: "",
         orderable: false,
      });
      request.order = [];
      request.order.push({
         column: 0,
         dir: "asc"
      });
      request.length = 15;
      request.start = this.pagina * request.length;
      this.pagina++;
      let res = paginatedUrl ? await this.svc.getPaginated2(request, paginatedUrl) : await this.svc.getPaginated(request);
      if (res.data) {
         success(res);
      } else {
         failure();
      }
   }

   processResult(data, params) {
      const dat = data.data.map(this.map);
      return {
         results: dat,
         pagination: {
            more: data.more
         }
      };
   }
}

class PaginatedTransport2 {
   constructor(private fn: Function, private propertyName: string, private map: Function) {
   }


   contador = 0;
   pagina = 0;
   lastSearch = "";

   async paginatedTransport(data, success, failure, context, paginatedUrl: string = null) {
      let request = new PaginatedRequest();
      if (this.lastSearch != data.term) {
         this.pagina = 0;
         this.lastSearch = data.term;
      }
      var l = context;
      request.draw = this.contador++;
      request.columns = [];
      request.columns.push({
         searchable: true,
         search: {
            value: data.term,
            regex: false
         },
         data: this.propertyName,
         name: "",
         orderable: false,
      });
      request.order = [];
      request.order.push({
         column: 0,
         dir: "asc"
      });
      request.length = 15;
      request.start = this.pagina * request.length;
      this.pagina++;
      let res = await this.fn(request);
      if (res.data) {
         success(res);
      } else {
         failure();
      }
   }

   processResult(data, params) {
      const dat = data.data.map(this.map);
      return {
         results: dat,
         pagination: {
            more: data.more
         }
      };
   }
}

export class SocioPaginatedTransport extends PaginatedTransport {
   constructor(svc: BaseService) {
      super(svc, "razonSocial", (e) => { return { id: e.socioId, text: `${e.razonSocial} (${e.rfc})` }; });
   }
}

export class PermisoCamionPaginatedTransport extends PaginatedTransport2 {
   constructor(fn: Function) {
      super(fn, "", (e) => { return { id: '', text: '' }; })
   }
}

export class PermisoPaginatedTransport extends PaginatedTransport {
   constructor(svc: BaseService) {
      super(svc, "numero", (e) => { return { id: e.permisoId, text: `${e.numero}` }; });
   }
}

export class FeCatalogPaginatedTransport extends PaginatedTransport {
   constructor(svc: BaseService) {
      super(svc, "name", (e) => { let p = e.rootElement; return { id: p.code, text: `${p.name} (${p.code})` }; });
   }
}

export class PaginatedRequest {
   columns: PaginatedColumn[];
   draw: number;
   length: number;
   order: PaginatedOrder[];
   search: PaginatedSearch;
   start: number;
}

export class PaginatedColumn {
   data: string;
   name: string;
   orderable: boolean;
   search: PaginatedSearch;
   searchable: boolean;
}

export class PaginatedSearch {
   value: string;
   regex: boolean;
}

export class PaginatedOrder {
   column: number;
   dir: string;
}
