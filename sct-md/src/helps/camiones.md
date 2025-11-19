# Camiones

## Flujos

### Listado
   Al entrar a esta página se mostrará la información registrada de los camiones, entre la información que se muestra en el lista esta la siguiente información:

   |Columna|Descripción|
   |---|---|
   |N° económico|El número económico con el cual se identifica al camión.|
   |Placas|La placa vehicular que porta al camión.|
   |Clave vehicular|La clave vehicular de la tarjeta de circulación del camión.|
   |Estatus|Muestra el estatus con una flecha blanca en un circulo verde ![active](medias/active.png) para cuando está activo, y un simbolo de prohibido en rojo ![inactive](medias/inactive.png) para los inactivos.|

> Esta información es importante ya que es fiscalizada.

#### Busquedas
   Al final del listado existe un campo por cada columna, en estos campos se puede hacer filtrados de información, para filtrar información deberá considerar lo siguiente:

   |Campo|Valores de busqueda|
   |---|---|
   |N° económico|Cualquier texto, el texto escrito se buscará dentro del campo, si el n° económico contiene una parte del texto, este será considerado para mostrarse en el filtrado.|
   |Placas|Cualquier texto, el texto escrito se buscará dentro del campo, si la placa contiene una parte del texto, este será considerado para mostrarse en el filtrado.|
   |Clave vehicular|Cualquier texto, el texto escrito se buscará dentro del campo, si la clave vehicular contiene una parte del texto, este será considerado para mostrarse en el filtrado.|
   |Estatus|1 o 0, si escribe 1 obtendrá los registros activos, si escribe 0 obtendrá los registros inactivos.|

#### Selección de registro
   Hacer clic sobre el registro deseado, esto habilitará comandos adicionales para el registro seleccionado. Los comandos pueden ser:
   * ![edit](medias/edit.png) Editar camión (Amarillo al colocar el puntero por encima)
   * ![suspend](medias/suspend.png) Suspender camión (Rojo al colocar el puntero por encima)
   * ![activate](medias/activate.png) Activar camión (Verde al colocar el puntero por encima)

### Registrar camión
   Hacer clic en el boton con el signo de más ![add](medias/add.png), esto lo llevará a la pantalla de registro de camión, en la pantalla de registro podrás abrir la ayuda de registrar camión.

### Editar camión
   Seleccionar el registro deseado, y hacer clic sobre el botón con el signo del lapiz ![edit](medias/edit.png), se abrirá una ventana de dialogo, sobre la cual se podrá modificar el camión seleccionado.

#### Campos
|Nombre|Tipo|Ejemplo|
|---|---|---|
|N° económico|Alfanumérico|123, A123, A1-BCX|
|Placas|Alfanumérico|123, A123, A1-BCX|
|Clave vehicular|Alfanumérico|123, A123, A1-BCX|

#### Flujo
1. Capturar el **n° económico**
1. Capturar la **placa**
1. Capturar la **clave vehicular**
1. Hacer clic en el botón ***Editar camión***   

### Suspender camión
   Seleccionar el registro deseado, y hacer clic sobre el botón con el signo del bote de basura ![suspend](medias/suspend.png), se abrirá una ventana de dialogo, sobre la cual se podrá suspender el camión seleccionado.

#### Campos
|Nombre|Tipo|Ejemplo|
|---|---|---|
|N° económico|Alfanumérico|123, A123, A1-BCX|
|Placas|Alfanumérico|123, A123, A1-BCX|
|Clave vehicular|Alfanumérico|123, A123, A1-BCX|

#### Flujo
1. Hacer clic en el botón ***Suspender camión***   

### Activar camión
   Seleccionar el registro deseado, y hacer clic sobre el botón con el signo del bote de basura con una flecha apuntando arriba ![activate](medias/activate.png), se abrirá una ventana de dialogo, sobre la cual se podrá activar el camión seleccionado.

#### Campos
|Nombre|Tipo|Ejemplo|
|---|---|---|
|N° económico|Alfanumérico|123, A123, A1-BCX|
|Placas|Alfanumérico|123, A123, A1-BCX|
|Clave vehicular|Alfanumérico|123, A123, A1-BCX|

#### Flujo
1. Hacer clic en el botón ***Activar camión***   