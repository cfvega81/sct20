# Elemento table-e 

Control para renderizar tablas

## Sintaxis

### HTML

```html
<div as-element="table-e" class="col-12 px-0" options.bind="options" items.bind="items"></div>
```

### Typescript

```js
import { TableEOptions } from 'resources/elements/table-e';

export class MyClass {
    options: TableEOptions;
    items: Array<any>;

    async activate() {
        await this.initTableE();
    }

    async initTableE() {
        let res = await this.service.getData();

        this.options = {
            columns: [
                {
                    header: 'Nombre Columna 1',
                    size: 'clases de estilo para tamaño de columna',
                    property: 'propertyName1'
                },
                {
                    header: 'Nombre Columna 2',
                    size: 'clases de estilo para tamaño de columna',
                    property: 'propertyName2'
                }
            ]
        }
    }
}   
```

## Options

| Propiedad | Descripción | Tipo |
| --- | --- | --- |
| columns | Define las columnas que se mostrarán como parte de la tabla | ```Array<TableEColumn>``` |
| selectionMode | Define el modo de selección de renglones en la tabla | SelectionMode |

### TableEColumn

| Propiedad | Descripción | Tipo |
|---|---|---|
| header | Título del encabezado de la columna | string |
| size | Clase(s) para definir el tamaño de la columna | string | 
| property | Nombre de la propiedad del objeto donde obtendra el valor | string |
| hasFooter | Define si la columna tiene un pie de columna | boolean? |
| format | Formato a mostrar el dato en la columna | string? |
| render | Función para renderizar el valor de la columna a mostrar | Function? |
| canEdit | Define si la columna permite modificar el valor del campo | boolean? |
| shake | Define si el texto a mostrar debe desplazarse de manera automatica para mostrar todo el contenido | boolean? |
| validation | No implementado | IValidation? |
| agregate | Define la función de agregado a usar para mostrar el pie de columna |  Function? |
| footer | Define la función a usar para mostrar el valor del pie de columna | TableEFooter? |



