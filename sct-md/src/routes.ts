import { PLATFORM } from "aurelia-pal";

function settings() {
   return [
      {
         route: "settings",
         name: "settings",
         nav: true,
         title: "Configuración",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-opciones"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/general/settings"),
            },
         },
      },
      {
         route: "settings/datos-grales",
         name: "datos-grales",
         nav: true,
         title: "Datos generales",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-generales"),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/datos-grales/index"
               ),
            },
         },
      },
      {
         route: "settings/usuarios",
         name: "usuarios",
         nav: true,
         title: "Administración de usuarios",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-usuarios"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/general/usuarios/index"),
            },
         },
      },
      {
         route: "settings/usuarios/add",
         name: "usuarios-add",
         nav: true,
         title: "Agregar usuario",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-usuarios"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/general/usuarios/add"),
            },
         },
      },
      {
         route: "settings/permisos",
         name: "permisos",
         nav: true,
         title: "Permisos de usuarios",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-generales"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/general/permisos/index"),
            },
         },
      },
      {
         route: "settings/e-facturacion",
         name: "e-facturacion",
         nav: true,
         title: "Facturación electrónica",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-generales"),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/index"
               ),
            },
         },
      },
      {
         route: "settings/imp-com",
         name: "imp-com",
         nav: true,
         title: "Impuestos y Comisiones",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-generales"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/general/imp-com/index"),
            },
         },
      },
      {
         route: "settings/load-data",
         name: "load-data",
         nav: true,
         title: "Cargar datos",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-generales"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/general/loads/index"),
            },
         },
      },
      {
         route: "settings/printer",
         name: "printer",
         nav: true,
         title: "Impresión",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-generales"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/general/printer/index"),
            },
         },
      },
   ];
}

function settingsFE() {
   return [
      {
         route: "settings/e-facturacion/pac",
         name: "settings-pac",
         nav: true,
         title: "Configuración PAC",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/config/pac"
               ),
            },
         },
      },
      {
         route: "settings/e-facturacion/email",
         name: "settings-email",
         nav: true,
         title: "Configuración Correo Electrónico",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/config/email"
               ),
            },
         },
      },
      {
         route: "settings/e-facturacion/certificados",
         name: "settings-certificados",
         nav: true,
         title: "Configuración Certificados",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/config/certificados"
               ),
            },
         },
      },
      {
         route: "settings/e-facturacion/carga",
         name: "settings-carga",
         nav: true,
         title: "Cargar catalogos",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/config/cargar"
               ),
            },
         },
      },
   ];
}

function settingsFECFDI() {
   return [
      {
         route: "settings/e-facturacion/cfdi/generales",
         name: "settings-cfdi-generales",
         nav: true,
         title: "CFDI - Generales",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/cfdi/generales"
               ),
            },
         },
      },
      {
         route: "settings/e-facturacion/cfdi/productos",
         name: "settings-cfdi-productos",
         nav: true,
         title: "CFDI - Productos o Servicios",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/cfdi/productos"
               ),
            },
         },
      },
   ];
}

function settingsFEPorte() {
   return [
      {
         route: "settings/e-facturacion/porte/generales",
         name: "settings-porte-generales",
         nav: true,
         title: "Generales - Carta porte",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/porte/generales"
               ),
            },
         },
      },
      {
         route: "settings/e-facturacion/porte/productos",
         name: "settings-porte-productos",
         nav: true,
         title: "Configuración productos o servicios - Carta porte",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/porte/productos"
               ),
            },
         },
      },
   ];
}

function settingsFEParams() {
   return [
      {
         route: "settings/e-facturacion/params/cuotas",
         name: "fe-config-cuotas",
         nav: true,
         title: "Configuración de parámetros de facturación electrónica de cuotas",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/params/cuotas"
               ),
            },
         },
      },
      {
         route: "settings/e-facturacion/params/viajes",
         name: "fe-config-viajes",
         nav: true,
         title: "Configuración de parámetros de facturación electrónica de viajes",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/params/viajes"
               ),
            },
         },
      },
      {
         route: "settings/e-facturacion/params/cancelacion",
         name: "fe-config-cancelacion",
         nav: true,
         title: "Configuración de parámetros de cancelación de facturación electrónica",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/sidebar-fe"
               ),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/general/e-facturacion/params/cancelacion"
               ),
            },
         },
      },
   ];
}

function generales() {
   return [
      {
         route: ["", "dashboard"],
         name: "dashboard",
         nav: true,
         title: "Tablero",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-opciones"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/helpers/dashboard"),
            },
         },
      },
      {
         route: "catalogs",
         name: "catalogs",
         nav: true,
         title: "Catálogos",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-catalogos"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/helpers/dashboard"),
            },
         },
      },
      {
         route: "operation",
         name: "operation",
         nav: true,
         title: "Operación",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/helpers/dashboard"),
            },
         },
      },
      {
         route: "profile",
         name: "profile",
         nav: true,
         title: "Perfil",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-opciones"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/general/profile") },
         },
      },
      {
         route: "log",
         name: "log",
         nav: true,
         title: "Log de Actividades",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-opciones"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/general/log") },
         },
      },
      {
         route: "logout",
         name: "logout",
         nav: true,
         title: "Hasta luego...",
         settings: { auth: false },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/no-sidebar"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/auth/logout") },
         },
      },
   ];
}

function camiones() {
   return [
      {
         route: "camiones",
         name: "camiones",
         nav: true,
         title: "Camiones",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-catalogos"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/camiones/index") },
         },
      },
      {
         route: "camiones/add",
         name: "camiones-add",
         nav: true,
         title: "Agregar Camiones",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-catalogos"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/camiones/add") },
         },
      },
   ];
}

function bancos() {
   return [
      {
         route: "bancos",
         name: "bancos",
         nav: true,
         title: "Bancos",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-catalogos"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/bancos/index") },
         },
      },
   ];
}

function clientes() {
   return [
      {
         route: "clientes",
         name: "clientes",
         nav: true,
         title: "Clientes",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-catalogos"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/clientes/index") },
         },
      },
      {
         route: "clientes/add",
         name: "clientes-add",
         nav: true,
         title: "Agregar Clientes",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-catalogos"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/clientes/add") },
         },
      },
   ];
}

function concesiones() {
   return [
      {
         route: "concesiones",
         name: "concesiones",
         nav: true,
         title: "Concesiones",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-catalogos"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/concesiones/index"),
            },
         },
      },
      {
         route: "concesiones/add",
         name: "concesiones-add",
         nav: true,
         title: "Agregar Concesión",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-catalogos"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/concesiones/add") },
         },
      },
   ];
}

function cuotas() {
   return [
      {
         route: "cuotas",
         name: "cuotas",
         nav: true,
         title: "Cuotas",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/cuotas/index") },
         },
      },
      {
         route: "cuotas/pagadas",
         name: "cuotas-pagadas",
         nav: true,
         title: "Cuotas pagadas",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/cuotas/index-pagadas"),
            },
         },
      },
      {
         route: "cuotas/canceladas",
         name: "cuotas-canceladas",
         nav: true,
         title: "Cuotas canceladas",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/cuotas/index-canceladas"),
            },
         },
      },
      {
         route: "cuotas/generate",
         name: "cuotas-generate",
         nav: true,
         title: "Generar Cuotas",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/cuotas/generate") },
         },
      },
   ];
}

function facturas() {
   return [
      {
         route: "facturas",
         name: "facturas",
         nav: true,
         title: "Facturas",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/comprobantes/index"),
            },
         },
      },
      {
         route: "facturas/canceladas",
         name: "facturas-canceladas",
         nav: true,
         title: "Facturas",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/comprobantes/index-canceladas"
               ),
            },
         },
      },
      {
         route: "facturas/notas-credito",
         name: "notas-credito",
         nav: true,
         title: "Notas de crédito",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/comprobantes/index-notas-credito"
               ),
            },
         },
      },
      {
         route: "facturas/monitor-cancelaciones",
         name: "monitor-cancelaciones",
         nav: true,
         title: "Monitor de cancelaciones",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/comprobantes/index-monitor-cancelaciones"
               ),
            },
         },
      },      
      {
         route: "facturas/generate",
         name: "facturas-generate",
         nav: true,
         title: "Generar Facturas",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/comprobantes/generate"),
            },
         },
      },
      {
         route: "facturas/generate/carta-porte",
         name: "facturas-generate-carta-porte",
         nav: true,
         title: "Generar Carta Porte",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/comprobantes/generate-carta-porte-steps/index"
               ),
            },
         },
      },
      {
         route: "facturas/pagar",
         name: "pagar-facturas",
         nav: true,
         title: "Pagar Facturas",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/comprobantes/pagar"),
            },
         },
      },
   ];
}

function liquidaciones() {
   return [
      {
         route: "liquidaciones",
         name: "liquidaciones",
         nav: true,
         title: "Liquidaciones",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/liquidaciones/index"),
            },
         },
      },
   ];
}

function socios() {
   return [
      {
         route: "socios",
         name: "socios",
         nav: true,
         title: "Socios",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-catalogos"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/socios/index") },
         },
      },
      {
         route: "socios/add",
         name: "socios-add",
         nav: true,
         title: "Agregar Socios",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-catalogos"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/socios/add") },
         },
      },
   ];
}

function viajes() {
   return [
      {
         route: "viajes",
         name: "viajes",
         nav: true,
         title: "Viajes",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/viajes/index") },
         },
      },
      {
         route: "viajes/generate/:id",
         name: "registrar-contrarecibo",
         href: "registrar-contrarecibo",
         nav: true,
         title: "Registrar Contrarecibo",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/helpers/sidebar-operaciones-back"
               ),
            },
            content: { moduleId: PLATFORM.moduleName("pages/viajes/generate") },
         },
      },
      {
         route: "viajes/edit/:id",
         name: "editar-contrarecibo",
         href: "editar-contrarecibo",
         nav: true,
         title: "Editar Contrarecibo",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName(
                  "pages/helpers/sidebar-operaciones-back"
               ),
            },
            content: { moduleId: PLATFORM.moduleName("pages/viajes/update") },
         },
      },
      {
         route: "viajes/generate/odt/:id",
         name: "registrar-odt",
         href: "registrar-odt",
         nav: true,
         title: "Registrar Orden de Trabajo",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/viajes/generate-odt"),
            },
         },
      },
      {
         route: "viajes/cliente/:id",
         name: "views-customer",
         href: "views-customer",
         nav: true,
         title: "Ver contrarecibos del cliente",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/viajes/views-customer"),
            },
         },
      },
      {
         route: "viajes/views/odts/:id",
         name: "views-odts",
         href: "views-odts",
         nav: true,
         title: "Ver ordenes de trabajo de viaje",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/viajes/views-odts"),
            },
         },
      },
      {
         route: "viajes/views/odt/:id",
         name: "views-odt",
         href: "views-odt",
         nav: true,
         title: "Ver orden de trabajo de viaje",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: {
               moduleId: PLATFORM.moduleName("pages/viajes/views-odt"),
            },
         },
      },
   ];
}

function reports() {
   return [
      {
         route: "reports",
         name: "reports",
         nav: true,
         title: "Reportes",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-reportes"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/reportes/index") },
         },
      },
      {
         route: "reports/pending-fees-relation",
         name: "reports-pending-fees-relation",
         nav: true,
         title: "Relación de cuotas pendientes",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-reportes"),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/reportes/relacion-cuotas-pendientes/index"
               ),
            },
         },
      },
      {
         route: "reports/incoming-handled-account",
         name: "reports-incoming-handled-account",
         nav: true,
         title: "Ingreso por manejo de cuenta",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-reportes"),
            },
            content: {
               moduleId: PLATFORM.moduleName(
                  "pages/reportes/ingresos-por-manejo-de-cuenta/index"
               ),
            }
         }
      },
   ];
}

function cajas() {
   return [
      {
         route: "cajas",
         name: "cajas",
         nav: true,
         title: "Cajas",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/cajas/index") },
         },
      },
   ];
}

function documents() {
   return [
      {
         route: "documents",
         name: "documents",
         nav: true,
         title: "Busqueda de documentos",
         settings: { auth: true },
         viewPorts: {
            sidebar: {
               moduleId: PLATFORM.moduleName("pages/helpers/sidebar-operacion"),
            },
            content: { moduleId: PLATFORM.moduleName("pages/documents/index") },
         },
      },
   ];
}

export function routes() {
   return []
      .concat(generales())
      .concat(settings())
      .concat(settingsFE())
      .concat(settingsFECFDI())
      .concat(settingsFEPorte())
      .concat(settingsFEParams())
      .concat(camiones())
      .concat(bancos())
      .concat(clientes())
      .concat(concesiones())
      .concat(cuotas())
      .concat(facturas())
      .concat(liquidaciones())
      .concat(socios())
      .concat(viajes())
      .concat(cajas())
      .concat(reports())
      .concat(documents());
}
