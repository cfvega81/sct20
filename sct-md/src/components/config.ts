import apis from "config/apis.json";
import environment from "config/environment.json";
import servers from "config/servers.json";

export class Config {
   configuration: Configuration;
   paths: Configuration;

   constructor() {
      this.configuration = new Configuration();
      this.paths = new Configuration();

      const _servers = this.generateServers();
      const _apis = this.generateApis();
      const routes: { [key: string]: { [key: string]: string } } = {};

      for (const cnt in _apis) {
         if (Object.prototype.hasOwnProperty.call(_apis, cnt)) {
            const actions = _apis[cnt];
            routes[cnt] = {};
            for (const action in actions) {
               if (Object.prototype.hasOwnProperty.call(actions, action)) {
                  const route = actions[action];
                  if (/\{\w+\}/gi.test(route)) {
                     const [key, env] = /\{(\w+)\}/gi.exec(route);
                     const destiny = _servers[env];
                     _apis[cnt][action] = `${destiny}${route.replace(key, "")}`;

                     const server = servers[env];
                     routes[cnt][action] = `${server.base}${route.replace(
                        key,
                        ""
                     )}`;
                  } else {
                     const destiny = _servers[environment.apis[cnt]];
                     _apis[cnt][action] = `${destiny}${route}`;
                     const server = servers[environment.apis[cnt]];
                     routes[cnt][action] = `${server.base}${route}`;
                  }
               }
            }
            this.configuration.apis[cnt] = _apis[cnt];
            this.paths.apis[cnt] = routes[cnt];
         }
      }
   }

   generateServers(): { [key: string]: string } {
      const result: { [key: string]: string } = {};
      for (const key in servers) {
         if (Object.prototype.hasOwnProperty.call(servers, key)) {
            const location = window.location;
            const env = servers[key];
            const protocol = env.protocol
               ? `${env.protocol}://`
               : `${location.protocol}//`;
            const hostname = env.server
               ? `${env.server}`
               : `${location.hostname}`;
            const port = env.port ? `:${env.port}` : `:${location.port}`;
            const url = `${protocol}${hostname}${port}${env.base}`;
            result[key] = url;
         }
      }
      return result;
   }

   generateApis(): { [key: string]: { [key: string]: string } } {
      const result: { [key: string]: { [key: string]: string } } = {};

      for (const cnt in apis) {
         if (Object.prototype.hasOwnProperty.call(apis, cnt)) {
            const actions = apis[cnt];
            result[cnt] = {};
            for (const action in actions) {
               if (Object.prototype.hasOwnProperty.call(actions, action)) {
                  const route = actions[action];
                  result[cnt][action] = `/${cnt}${route}`;
               }
            }
         }
      }
      return result;
   }

   get(): Configuration {
      return this.configuration;
   }

   getPaths(): Configuration {
      return this.paths;
   }
}

export class Configuration {
   constructor() {
      this.apis = new ConfigurationApi();
      this.paths = new ConfigurationPaths();
      this.lang = new ConfigurationDataTable();
   }

   debug: boolean;
   testing: boolean;
   environment: string;
   enableLocalStorage: boolean;
   appTitle: string;
   apis: ConfigurationApi;
   paths: ConfigurationPaths;
   lang: ConfigurationDataTable;
}

class ConfigurationPaths {
   img: string;
   base: string;
   port: number;
}

class ConfigurationApi {
   constructor() {
      this.auth = new ConfigurationApiAuth();
      this.dash = new ConfigurationApiDash();
      this.employee = new ConfigurationApiEmployees();
      this.settings = new ConfigurationApiSettings();
      this.logger = new ConfigurationApiLogger();
      this.fe = new ConfigurationApiFE();
      this.comprobantes = new ConfigurationApiComprobantes();
      this.cliente = new ConfigurationApiCliente();
      this.socio = new ConfigurationApiSocio();
      this.camion = new ConfigurationApiCamion();
      this.banco = new ConfigurationApiBanco();
      this.permiso = new ConfigurationApiPermiso();
      this.viajes = new ConfigurationApiViaje();
      this.cuota = new ConfigurationApiCuota();
      this.printer = new ConfigurationApiPrinter();
      this.caja = new ConfigurationApiCaja();
      this.liquidaciones = new ConfigurationApiLiquidaciones();
      this.importador = new ConfigurationApiImportador();
      this.reportes = new ConfigurationApiReportes();
   }

   auth: ConfigurationApiAuth;
   dash: ConfigurationApiDash;
   employee: ConfigurationApiEmployees;
   settings: ConfigurationApiSettings;
   logger: ConfigurationApiLogger;
   fe: ConfigurationApiFE;
   cliente: ConfigurationApiCliente;
   camion: ConfigurationApiCamion;
   banco: ConfigurationApiBanco;
   permiso: ConfigurationApiPermiso;
   socio: ConfigurationApiSocio;
   cuota: ConfigurationApiCuota;
   comprobantes: ConfigurationApiComprobantes;
   viajes: ConfigurationApiViaje;
   printer: ConfigurationApiPrinter;
   caja: ConfigurationApiCaja;
   liquidaciones: ConfigurationApiLiquidaciones;
   importador: ConfigurationApiImportador;
   reportes: ConfigurationApiReportes;
}

class ConfigurationApiReportes {
   base: string;
   port: number;
   relacionCuotasPendientesPorPagar: string;
}

class ConfigurationApiImportador {
   base: string;
   port: number;
   obtenerSociosDeudores: string;
   obtenerSocios: string;
   obtenerCuotasImportadas: string;
   importarCuotas: string;
}

class ConfigurationApiAuth {
   base: string;
   port: number;
   login: string;
   logout: string;
   validate: string;
   authorize: string;
   requestAuthorize: string;
   changePassword: string;
   restorePassword: string;
   getPermissions: string;
}

class ConfigurationApiDash {
   base: string;
   port: number;
   facturacion: string;
   cuotas: string;
   viajes: string;
}

class ConfigurationApiViaje {
   base: string;
   port: number;
   getPaginated: string;
   getPaginatedODT: string;
   getContrareciboPaginated: string;
   getContrareciboDetallePaginated: string;
   registrarContrarecibo: string;
   registrarOdt: string;
   doOperation: string;
   find: string;
   find2: string;
   obtenerOdts: string;
   obtenerOdt: string;
   consultar: string;
   conciliacion: string;
   obtenerPorNC: string;
   limpiarPorNC: string;
   obtenerContrarecibo: string;
   editarContrarecibo: string;
   cancelarContrarecibo: string;
}

class ConfigurationApiEmployees {
   base: string;
   port: number;
   current: string;
   getByEmail: string;
   register: string;
   update: string;
   suspend: string;
   activate: string;
   getPaginated: string;
   getAll: string;
}

class ConfigurationApiSettings {
   base: string;
   port: number;
   get: string;
   update: string;
   updateEmail: string;
}

class ConfigurationApiLogger {
   base: string;
   port: number;
   getPaginated: string;
}

class ConfigurationApiFE {
   base: string;
   port: number;
   loadGeneralCer: string;
   loadGeneralKey: string;
   loadGeneralPfx: string;
   changeKeyPassword: string;
   loadGeneralCatalogs: string;
   loadProductCatalogs: string;
   loadPorteCatalogs: string;
   loadPorteProductCatalogs: string;
   getPaginated: string;
   get: string;
   getAllFiltered: string;
   getAll: string;
   guardarConfigComprobante: string;
   obtenerConfigComprobante: string;
   guardarConfigFE: string;
   obtenerConfigFE: string;
}

class ConfigurationDataTable {
   dataTable: ConfigurationDataTableLanguage;
}

class ConfigurationDataTableLanguage {
   decimal: string;
   emptyTable: string;
   info: string;
   infoEmpty: string;
   infoFiltered: string;
   infoPostFix: string;
   thousands: string;
   lengthMenu: string;
   loadingRecords: string;
   processing: string;
   search: string;
   zeroRecords: string;
   paginate: ConfigurationDataTableLanguagePaginate;
   aria: ConfigurationDataTableLanguageAria;
}

class ConfigurationDataTableLanguagePaginate {
   first: string;
   last: string;
   next: string;
   previous: string;
}

class ConfigurationDataTableLanguageAria {
   sortAscending: string;
   sortDescending: string;
}

class ConfigurationApiCliente {
   base: string;
   port: number;
   get: string;
   register: string;
   update: string;
   suspend: string;
   activate: string;
   getPaginated: string;
   getAssigned: string;
   getUnassigned: string;
   getAll: string;
   changeRfc: string;
}

class ConfigurationApiCamion {
   base: string;
   port: number;
   get: string;
   register: string;
   update: string;
   suspend: string;
   activate: string;
   getPaginated: string;
   getAssigned: string;
   getUnassigned: string;
   getAll: string;
}

class ConfigurationApiBanco {
   base: string;
   port: number;
   get: string;
   register: string;
   update: string;
   suspend: string;
   activate: string;
   getPaginated: string;
   getAll: string;
   getByStatus: string;
}

class ConfigurationApiSocio {
   base: string;
   port: number;
   get: string;
   register: string;
   update: string;
   suspend: string;
   activate: string;
   getPaginated: string;
   getConcessions: string;
   getTrucks: string;
   getAll: string;
   saveConcessions: string;
   generateLetter: string;
   getSelection: string;
   saveTrucks: string;
   load: string;
   changeRfc: string;
   changeCurp: string;
   find: string;
   loadLetter: string;
   tasks: string;
   getRFCs: string;
}

class ConfigurationApiPermiso {
   base: string;
   port: number;
   get: string;
   register: string;
   update: string;
   suspend: string;
   activate: string;
   getPaginated: string;
   getAssigned: string;
   getUnassigned: string;
   getUntrucked: string;
   getSelection: string;
   getAll: string;
   find: string;
}

class ConfigurationApiCuota {
   base: string;
   port: number;
   getPaginated: string;
   getPaginatedPagadas: string;
   getPaginatedCanceladas: string;
   generate: string;
   pagar: string;
   cancelar: string;
   cancelarPago: string;
   cancelarCuotasPagadas: string;
   porPagarSocio: string;
   pagadasSocio: string;
   pagadasSocioSinComprobante: string;
   canceladasSocio: string;
}

class ConfigurationApiComprobantes {
   base: string;
   port: number;
   generate: string;
   generateConsignmentNote: string;
   generateCreditNote: string;
   getPaginated: string;
   getPaginatedCanceled: string;
   getPaginatedNC: string;
   getDetail: string;
   cancel: string;
   cancelPays: string;
   pagar: string;
   buscar: string;
   buscarNC: string;
   send: string;
   getPays: string;
   export: string;
   getMonitorCancellation: string;
   getMonitorCancellationDetail: string;
   retryCancel: string;
   linkTravel: string;
}

class ConfigurationApiPrinter {
   base: string;
   local: string;
   port: number;
   generate: string;
   print: string;
   settings: string;
   hostname: string;
}

class ConfigurationApiCaja {
   base: string;
   port: number;
   getPaginated: string;
   registrar: string;
   getSaldo: string;
}

class ConfigurationApiLiquidaciones {
   base: string;
   port: number;
   getPaginated: string;
   get: string;
   generate: string;
   cancel: string;
   search: string;
   generateTransfer: string;
   registrarRelacionNC: string;
   generateCheck: string;
   deliver: string;
}
