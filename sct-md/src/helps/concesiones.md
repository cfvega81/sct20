# Concesiones

## Flujos

### Listado
   Al entrar a esta página se mostrará la información registrada de las concesiones, entre la información que se muestra en el lista esta la siguiente información:

   |Columna|Descripción|
   |---|---|
   |N° de concesión|El número de concesión al cual se estará asociando todos los movimientos realizados en el sistema tales como: viajes, cuotas, facturas, liquidaciones, entre otros.|
   |Estatus|Muestra el estatus con una flecha blanca en un circulo verde ![active](medias/active.png) para cuando está activo, y un simbolo de prohibido en rojo ![inactive](medias/inactive.png) para los inactivos.|

#### Busquedas
   Al final del listado existe un campo por cada columna, en estos campos se puede hacer filtrados de información, para filtrar información deberá considerar lo siguiente:

   |Campo|Valores de busqueda|
   |---|---|
   |N° de concesión|Cualquier texto, el texto escrito se buscará dentro del campo, si el n° de concesión contiene una parte del texto, este será considerado para mostrarse en el filtrado.|
   |Estatus|1 o 0, si escribe 1 obtendrá los registros activos, si escribe 0 obtendrá los registros inactivos.|

#### Selección de registro
   Hacer clic sobre el registro deseado, esto habilitará comandos adicionales para el registro seleccionado. Los comandos pueden ser:
   * ![edit](medias/edit.png) Editar concesión (Amarillo al colocar el puntero por encima)
   * ![suspend](medias/suspend.png) Suspender concesión (Rojo al colocar el puntero por encima)
   * ![activate](medias/activate.png) Activar concesión (Verde al colocar el puntero por encima)

### Registrar concesión
   Hacer clic en el boton con el signo de más ![add](medias/add.png), esto lo llevará a la pantalla de registro de concesiones, en la pantalla de registro podrás abrir la ayuda de registrar concesión.

### Editar concesión
   Seleccionar el registro deseado, y hacer clic sobre el botón con el signo del lapiz ![edit](medias/edit.png), se abrirá una ventana de dialogo, sobre la cual se podrá modificar la concesión seleccionada.

#### Campos
|Nombre|Tipo|Ejemplo|
|---|---|---|
|N° de concesión|Alfanumérico|123, A123, A1-BCX|

#### Flujo
1. Capturar el **N° de concesión**
1. Hacer clic en el botón ***Editar concesión***   

### Suspender concesión
   Seleccionar el registro deseado, y hacer clic sobre el botón con el signo del bote de basura ![suspend](medias/suspend.png), se abrirá una ventana de dialogo, sobre la cual se podrá suspender la concesión seleccionada.

#### Campos
|Nombre|Tipo|Ejemplo|
|---|---|---|
|N° de concesión|Alfanumérico|123, A123, A1-BCX|

#### Flujo
1. Hacer clic en el botón ***Suspender concesión***   

### Activar concesión
   Seleccionar el registro deseado, y hacer clic sobre el botón con el signo del bote de basura con una flecha apuntando arriba ![activate](medias/activate.png), se abrirá una ventana de dialogo, sobre la cual se podrá activar la concesión seleccionada.

#### Campos
|Nombre|Tipo|Ejemplo|
|---|---|---|
|N° de concesión|Alfanumérico|123, A123, A1-BCX|

#### Flujo
1. Hacer clic en el botón ***Activar concesión***   