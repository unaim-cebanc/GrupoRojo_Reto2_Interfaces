# Manual de usuario · Grupo Rojo · ERP

Este manual explica cómo usar la aplicación en el día a día: consultar y gestionar los datos maestros (clientes y productos), llevar las oportunidades de venta hasta el pedido y sacar informes.

Para instalar la aplicación o resolver problemas de conexión está el **Manual de soporte e instalación**.

## Índice

1. [Primeros pasos](#1-primeros-pasos)
2. [Cómo funcionan todas las pantallas](#2-cómo-funcionan-todas-las-pantallas)
3. [Clientes](#3-clientes)
4. [Productos](#4-productos)
5. [Oportunidades](#5-oportunidades)
6. [Seguimiento comercial](#6-seguimiento-comercial)
7. [Presupuestos](#7-presupuestos)
8. [Pedidos](#8-pedidos)
9. [Informes](#9-informes)
10. [Registro de actividad](#10-registro-de-actividad)
11. [Mensajes y qué hacer](#11-mensajes-y-qué-hacer)
12. [Atajos de teclado](#12-atajos-de-teclado)

---

## 1. Primeros pasos

Abre la aplicación con el icono **Grupo Rojo · ERP**. Sale la **página principal**, con un botón por cada módulo.

![Página principal con los módulos y el estado de la conexión](capturas/01-pagina-principal.png)

Abajo se ve el estado de la conexión con el servidor:

- **● Conectado a la API**: todo funciona.
- **● Sin conexión con la API**: no se pueden ver ni guardar datos. Mira el apartado 11.

### El recorrido de una venta

La aplicación sigue el mismo proceso que Odoo:

**Cliente → Oportunidad → Seguimiento → Presupuesto → Pedido confirmado → Documento**

1. El **cliente** se da de alta una vez y se usa en todos los módulos.
2. Cuando hay una posible venta, se crea una **oportunidad** para ese cliente.
3. Las llamadas, reuniones y notas se apuntan en el **seguimiento**.
4. Desde la oportunidad se hace el **presupuesto** con los productos.
5. Si el cliente lo acepta, el presupuesto se **confirma** y pasa a ser un **pedido**.
6. Del presupuesto o pedido se saca el **documento** para el cliente.

**Importante:** marcar una oportunidad como ganada **no** confirma su presupuesto. Son dos pasos distintos, igual que en Odoo.

---

## 2. Cómo funcionan todas las pantallas

Todos los módulos se manejan igual:

- **Arriba:** el nombre del módulo.
- **En el centro:** la lista de registros. Haz **doble clic** en una fila para ver su detalle.
- **Abajo:** los botones de lo que se puede hacer. Los que necesitan una fila (Modificar, Ver, Eliminar) se activan al seleccionarla.
- **Recargar:** vuelve a pedir los datos al servidor. Úsalo si otra persona ha cambiado algo.
- **Salir:** cierra el módulo y vuelve a la página principal. Antes pregunta si estás seguro.

En Oportunidades y Productos la lista se filtra **mientras escribes**, y debajo de los filtros se ve cuántos registros salen de cuántos hay. En Clientes el filtro se aplica al pulsar **Aplicar filtro**.

Cuando algo se guarda bien sale un mensaje de confirmación y la lista se actualiza sola.

---

## 3. Clientes

Los clientes se dan de alta una vez y después se eligen en las oportunidades y en los presupuestos. Desde esta pantalla se **consultan**, se **añaden**, se **modifican** y se **eliminan**.

![Lista de clientes filtrada por nombre](capturas/13-lista-clientes.png)

La lista enseña de cada cliente su **id**, **nombre**, **persona de contacto**, **correo** y **teléfono**. Arriba a la derecha se ve cuántos salen del total, por ejemplo "3 de 13 clientes recibidos".

### Buscar un cliente

- Escribe en **Buscar** parte del nombre o del código postal (da igual mayúsculas o minúsculas).
- En **Código Postal** elige uno de la lista para ver solo los clientes de esa zona. La lista se rellena sola con los códigos de los clientes que hay.
- Pulsa **Aplicar filtro**. **Limpiar filtros** quita los dos filtros y vuelve a enseñarlos todos.

### Añadir un cliente

1. Pulsa **Añadir Cliente**.
2. Rellena el nombre, la persona de contacto, el correo, el teléfono y la dirección (calle, código postal y ciudad o provincia). Todos los campos son obligatorios.
3. Pulsa **Añadir**. Si el servidor lo acepta, sale el aviso "El cliente se ha creado correctamente".
4. De vuelta en la lista, pulsa **Recargar** para que aparezca el cliente nuevo.

![Formulario para añadir un cliente](capturas/14-anadir-cliente.png)

Antes de enviar nada, el formulario comprueba los datos. Si alguno falta o no cumple, avisa con un mensaje y deja el cursor en ese campo:

- **Nombre, contacto y ciudad o provincia:** entre 2 y 100 caracteres.
- **Correo:** entre 5 y 100 caracteres.
- **Teléfono:** entre 9 y 20 caracteres.
- **Calle:** entre 3 y 150 caracteres.
- **Código postal:** exactamente 5 caracteres.

**Volver** cierra el formulario sin guardar nada.

### Modificar un cliente

1. Selecciona el cliente en la lista y pulsa **Modificar Cliente**. Se abre el mismo formulario con sus datos ya puestos.
2. Cambia lo que haga falta y pulsa **Guardar**. Se comprueban los mismos datos que al añadir.
3. Pulsa **Recargar** en la lista para ver los cambios.

### Ver el detalle

Selecciona el cliente y pulsa **Ver Cliente** (o haz doble clic en la fila). La ficha enseña todos sus datos, también la dirección completa, sin poder cambiar nada. **Volver** la cierra.

![Ficha de un cliente](capturas/15-detalle-cliente.png)

### Eliminar un cliente

Selecciona el cliente y pulsa **Eliminar Cliente**. Antes de borrar, la aplicación pide confirmación y avisa de que no se puede deshacer.

Un cliente que tiene oportunidades o presupuestos no se puede eliminar: el servidor lo rechaza y sale el aviso "No se puede eliminar el cliente", que dice cuántos tiene de cada. Hay que borrarlos antes (apartado 11).

Todos los botones de la pantalla tienen tecla rápida: **Alt** más la letra subrayada (por ejemplo, **Alt+A** para Añadir Cliente).

---

## 4. Productos

El catálogo de productos lo da la empresa. Desde la aplicación **se consulta**, pero no se pueden dar de alta ni modificar productos.

![Lista de productos con la barra de filtros](capturas/02-lista-productos.png)

La lista enseña de cada producto su **id**, **nombre**, **existencias** y **precio**.

### Buscar un producto

- Escribe en **Buscar** parte del nombre (da igual mayúsculas o minúsculas), o el **número de id** del producto.
- Marca **Solo con existencias** para ocultar los productos que se han agotado.
- **Limpiar filtros** quita los dos filtros.

### Ver el detalle

Selecciona el producto y pulsa **Ver Producto** (o haz doble clic en la fila). Se abre una ficha con el nombre, las existencias y el precio. **Volver** la cierra.

![Detalle de un producto](capturas/03-detalle-producto.png)

---

## 5. Oportunidades

Una oportunidad es una posible venta a un cliente. Tiene una **etapa** que dice en qué punto está:

| Etapa | Qué significa |
|---|---|
| **Nueva** | Recién creada, todavía no se ha trabajado |
| **En proceso** | Se está trabajando (pasa sola a esta etapa al hacerle un presupuesto) |
| **Completada** | Ganada |
| **Perdida** | No ha salido. Se guarda el motivo |

En la lista, cada etapa sale con su nombre y un color, para distinguirlas de un vistazo.

![Lista de oportunidades](capturas/04-lista-oportunidades.png)

### Buscar y filtrar

- **Buscar:** busca a la vez en el asunto, el nombre del cliente y el del responsable.
- **Etapa:**
  - **Activas (sin perdidas)** es lo que sale al abrir: todas menos las perdidas.
  - **Todas** enseña también las perdidas.
  - O elige una etapa concreta.
- Los dos filtros se pueden usar a la vez. Por ejemplo, "En proceso" y el nombre de un cliente.
- **Limpiar filtros** vuelve a la vista inicial.

Si hay oportunidades perdidas que no se ven, el texto de debajo lo avisa: "1 perdida(s) oculta(s): elige "Perdida" en Etapa para verlas".

### Crear una oportunidad

1. Pulsa **Añadir Oportunidad**.
2. Rellena los datos:

   | Campo | Obligatorio | Cómo se rellena |
   |---|---|---|
   | Asunto | Sí | De 3 a 150 caracteres. Un cliente no puede tener dos oportunidades con el mismo asunto |
   | Cliente | Sí | Elígelo de la lista |
   | Responsable | Sí | El comercial que lleva la oportunidad |
   | Etapa | Sí | Normalmente **Nueva** |
   | Ingreso previsto (€) | No | El dinero que se espera ganar. Por ejemplo `1500`, `1.500,50` o `1500,50 €` |
   | Fecha de ingreso | No | Marca la casilla para poner fecha |
   | Cierre estimado | No | Cuándo se espera cerrar la venta. No puede ser anterior a la fecha de ingreso |
   | Motivo de pérdida | Solo si es Perdida | Se activa al elegir la etapa Perdida |

3. Pulsa **Añadir oportunidad**.

![Formulario de nueva oportunidad rellenado](capturas/05-nueva-oportunidad.png)

Si falta algo o hay un dato mal, la aplicación avisa de qué hay que corregir y lleva el cursor a ese campo. **Lo que has escrito no se pierde.**

El **ingreso previsto** no es lo mismo que el total del presupuesto: es una estimación que se pone al crear la oportunidad. El total del presupuesto se calcula con los productos.

### Modificar una oportunidad

Selecciónala, pulsa **Modificar**, cambia lo que haga falta y pulsa **Guardar cambios**.

Si la oportunidad ya tiene presupuesto, no se le puede cambiar el cliente.

### Marcar una oportunidad como ganada o perdida

Modifica la oportunidad y cambia la **Etapa**:

- **Completada** si se ha ganado. Esto **no** confirma el presupuesto: para eso hay que ir a Presupuestos.
- **Perdida** si no ha salido. Es obligatorio escribir el **motivo de pérdida**. Los presupuestos que tuviera abiertos pasan a **Cancelado**: no se borran y siguen viéndose como cancelados.

### Recuperar una oportunidad perdida

Las oportunidades perdidas no se borran, solo se ocultan de la vista normal:

1. En **Etapa**, elige **Perdida**.
2. Selecciona la oportunidad y pulsa **Modificar**.
3. Cambia la etapa (por ejemplo a **En proceso**) y guarda.

La oportunidad vuelve a salir entre las activas y el motivo de pérdida se borra. Si se quiere, se le puede hacer un presupuesto nuevo.

![Filtro Etapa = Perdida con una oportunidad seleccionada](capturas/06-filtro-perdidas.png)

### Ver el detalle

Selecciona la oportunidad y pulsa **Ver Oportunidad** (o haz doble clic). Se ven todos sus datos sin poder cambiarlos. El motivo de pérdida solo aparece si está perdida.

![Detalle de una oportunidad perdida, con su motivo](capturas/07-detalle-oportunidad.png)

### Eliminar una oportunidad

Selecciónala y pulsa **Eliminar**. La aplicación pide confirmación, porque no se puede deshacer.

Solo se puede eliminar si **no tiene presupuestos**. Si los tiene, el servidor no deja borrarla y la aplicación lo avisa. En la mayoría de los casos es mejor marcarla como **Perdida**, que la conserva.

---

## 6. Seguimiento comercial

Aquí se apuntan las llamadas, reuniones y notas de cada oportunidad (las **actuaciones**).

### Consultar las actuaciones

1. Entra en **Seguimiento comercial** (abre la lista de oportunidades) o en **Oportunidades**.
2. Selecciona la oportunidad y pulsa **Ver Actuaciones**.
3. Elige qué quieres ver: **Llamadas**, **Reuniones** o **Notas**. Cada actuación sale con su fecha y su descripción.

### Apuntar una actuación nueva

1. En **Nueva actuación**, elige **Llamada**, **Reunión** o **Nota**.
2. Escribe la descripción.
3. Pulsa **Guardar actuación**. Se guarda con la fecha del día y aparece en la lista.

---

## 7. Presupuestos

La lista enseña los presupuestos que todavía no son pedidos: en **Borrador**, **Enviado**, **Rechazado** o **Cancelado**. Cuando se confirma uno, pasa a **Pedidos**.

![Listado de presupuestos activos](capturas/16-lista-presupuestos.png)

### Crear un presupuesto

1. Pulsa **Crear presupuesto**.
2. Elige el **Cliente**. En **Oportunidad** salen solo las de ese cliente.
3. Revisa la **Fecha** y el campo **Válido hasta**.
4. Añade las líneas: elige el producto y la cantidad y pulsa **Agregar línea**. **Quitar línea** borra la seleccionada. El total se calcula solo.
5. Pulsa **Añadir**.

![Formulario para crear un presupuesto con tres líneas](capturas/17-crear-presupuesto.png)

Antes de guardar se comprueba que haya cliente, que la validez no sea anterior a la fecha y que haya al menos una línea. Al crear el presupuesto, la oportunidad pasa de **Nueva** a **En proceso**. Una oportunidad no puede tener dos presupuestos abiertos, y a una oportunidad ganada o perdida no se le puede hacer uno nuevo.

### Modificar, confirmar o cancelar

Selecciona el presupuesto y pulsa **Ver presupuesto**. Mientras esté en **Borrador**:

- Cambia la fecha, la validez o las líneas y pulsa **Guardar cambios**.
- **Confirmar pedido** lo convierte en pedido: pasa a **Aceptado** y aparece en **Pedidos**.
- **Cancelar** lo deja como **Cancelado**.

![Detalle de un presupuesto en Borrador](capturas/18-detalle-presupuesto.png)

Antes de confirmar o cancelar, la aplicación explica lo que va a pasar y pide que lo confirmes. Si el presupuesto no está en Borrador, se puede consultar pero no cambiar.

Si una oportunidad se marca como **Perdida**, sus presupuestos abiertos pasan a **Cancelado**.

### Eliminar un presupuesto

Selecciona el presupuesto y pulsa **Eliminar presupuesto**. Pide confirmación antes de borrarlo.

---

## 8. Pedidos

Un pedido es un presupuesto confirmado. Esta pantalla es **solo de consulta**: los pedidos no se crean ni se borran aquí, salen de confirmar un presupuesto (apartado 7).

![Lista de pedidos](capturas/19-lista-pedidos.png)

1. Entra en **Pedidos**. La lista enseña los presupuestos en estado **Aceptado**.
2. Selecciona uno y pulsa **Ver Pedido** (o doble clic). Se ven el cliente, la fecha, el estado, la validez, las líneas y el total.
3. **Documento del pedido** saca el documento para el cliente (apartado 9.2).

![Detalle de un pedido](capturas/20-detalle-pedido.png)

---

## 9. Informes

### 9.1 Informe de oportunidades

Resume las oportunidades agrupadas por etapa: cuántas hay en cada una y cuánto suman sus ingresos previstos.

Se abre desde **Oportunidades → Informe**.

![Informe de oportunidades con un periodo puesto](capturas/08-informe-oportunidades.png)

**Filtros** (el informe se actualiza al cambiarlos):

- **Cierre previsto desde / hasta:** el periodo. Se filtra por la **fecha prevista de cierre** de cada oportunidad. Marca la casilla de cada fecha para usarla; si no está marcada, no hay límite por ese lado.
- **Situación:**
  - Todas.
  - Abiertas (Nueva y En proceso).
  - Una etapa concreta.
  - Ganadas.
  - Perdidas.
- **Limpiar filtros** vuelve a "todas las fechas" y "Todas".

**Qué enseña el informe:**

1. **Cabecera:** cuándo se ha generado y los criterios usados (la fecha usada para filtrar, el periodo y la situación).
2. **Resumen por etapa:** número de oportunidades e ingreso previsto de cada etapa, y el total.
3. **Detalle de cada etapa:** sus oportunidades (id, asunto, cliente, responsable, fecha de cierre e ingreso previsto) y el subtotal. En las perdidas sale también el motivo.

**Avisos que puede dar:**

- Si hay un periodo puesto, las oportunidades **sin fecha de cierre** no entran, y el informe dice cuántas son.
- Las oportunidades **sin ingreso previsto** cuentan como 0 €, y el informe dice cuántas son.
- Si la fecha "desde" es posterior a "hasta", en lugar del informe sale un aviso para corregirlo.

**Exportar a HTML o PDF:**

1. Pulsa **Exportar a HTML** o **Exportar a PDF**.
2. Elige dónde guardarlo. El nombre propuesto lleva la fecha y la hora.
3. Al terminar, la aplicación ofrece abrir el fichero.

El fichero tiene exactamente lo que se estaba viendo: mismos datos y mismos filtros. Se puede abrir en cualquier navegador, enviar o imprimir.

**Recargar datos** vuelve a pedir las oportunidades al servidor, por si han cambiado mientras el informe estaba abierto.

### 9.2 Documento de presupuesto o pedido

Es el documento que se le da al cliente. Se saca desde el detalle de cada presupuesto o pedido:

1. En **Presupuestos**, selecciona uno y pulsa **Ver presupuesto**. En **Pedidos**, pulsa **Ver Pedido**.
2. Pulsa **Documento** (en el pedido, **Documento del pedido**).
3. Elige el formato:
   - **PDF**: listo para imprimir o enviar al cliente. Es la opción marcada.
   - **HTML**: se abre en cualquier navegador.
4. Elige dónde guardarlo. El nombre propuesto es `presupuesto-` o `pedido-` seguido del número.
5. Al terminar, la aplicación ofrece **Abrir** el documento.

![Detalle de un presupuesto con el botón Documento](capturas/10-detalle-presupuesto-documento.png)

**Qué contiene:**

- **Emisor:** los datos de la empresa.
- **Cliente:** nombre, persona de contacto, dirección, correo y teléfono.
- **Datos del documento:** número, fecha, estado, oportunidad de la que viene y, si es un presupuesto, hasta cuándo es válido.
- **Líneas:** producto, cantidad, precio, IVA, base y total de cada una.
- **Totales:** base imponible, IVA de cada tipo y total. El total es el mismo que se ve en la pantalla.
- En los presupuestos, una nota con la fecha de validez.

![Documento de un presupuesto exportado a PDF](capturas/11-documento-presupuesto.png)

Si has cambiado un presupuesto en borrador y no lo has guardado, la aplicación pide que pulses **Guardar cambios** antes de sacar el documento. Así el cliente recibe lo mismo que queda guardado.

---

## 10. Registro de actividad

La aplicación apunta en un fichero de texto lo que se hace con ella, para poder revisar después qué se ha hecho y cuándo:

```
C:\Users\<usuario>\Documents\logs\actividad.log
```

Se apunta al abrir y al cerrar la aplicación, y cada vez que se crea, modifica o elimina algo: clientes, oportunidades, actuaciones de seguimiento y presupuestos, y también cuando un presupuesto se confirma como pedido o se cancela. Solo se apunta después de que el servidor conteste, con lo que dijo:

- **OK** si el servidor lo ha guardado.
- **Rechazado (código)** si no lo ha aceptado, por ejemplo `Rechazado (401)` si falta el token o `Rechazado (409)` si el asunto ya existe.

Cada línea lleva la fecha y hora, el módulo, el número del registro, la operación y el resultado:

```
2026-12-18 16:29:03 | Clientes | 2 | Modificar cliente | OK
```

### Consultar el registro

En la ventana principal, pulsa **Registro de actividad**. Esta pantalla no necesita el servidor, así que se puede abrir aunque no haya conexión.

- Arriba se elige cuántas de las últimas entradas se quieren ver (100 por defecto). Al cambiar el número y pulsar **Intro** o **Recargar** se vuelve a leer el fichero.
- Lo más reciente sale arriba. Las operaciones rechazadas se ven en rojo, y al lado del número se indica cuántas han dado error.
- **Exportar a HTML** guarda en una página web lo que se está viendo, con la fecha en la que se ha generado. Al terminar se puede abrir en el navegador.

![Registro de actividad con una operación rechazada](capturas/21-registro-actividad.png)

Si el equipo no tiene Java, la aplicación avisa una vez al abrirla y sigue funcionando con normalidad; lo único que no se hace es apuntar la actividad. Para arreglarlo, mira el manual de instalación (apartado 3.2).

---

## 11. Mensajes y qué hacer

| Mensaje | Qué pasa | Qué hacer |
|---|---|---|
| **● Sin conexión con la API** / "No se ha podido conectar con el servidor" | La aplicación no llega al servidor. Si sale al abrir un módulo, el módulo no se abre | Comprueba la red y vuelve a intentarlo (dentro de un módulo, con **Recargar**). Si sigue igual, avisa a informática |
| "Falta el token de la API" | El equipo no tiene configurado el permiso para guardar | Puedes consultar, pero no guardar. Avisa a informática |
| "Sin permiso para guardar" | El servidor no ha aceptado el permiso del equipo | Avisa a informática |
| "El servidor no acepta cambios" | El servidor está mal configurado y no deja guardar | Se puede seguir consultando. Avisa a informática; lo que has escrito no se pierde |
| "No se ha podido guardar la oportunidad" + un motivo | El servidor ha rechazado el dato (por ejemplo, un asunto repetido para el mismo cliente) | Corrige lo que dice el mensaje y vuelve a guardar. Lo escrito no se pierde |
| "No se puede eliminar..." | El registro tiene otros que dependen de él (por ejemplo, una oportunidad con presupuestos) | Es normal: los datos con historial no se borran. Marca la oportunidad como Perdida en su lugar |
| "... ya no existe. Recarga la lista." | Otra persona lo ha borrado mientras tanto | Pulsa **Recargar** |
| "La petición ha superado el tiempo de espera" | El servidor tarda demasiado | Vuelve a intentarlo en un momento |
| "No se ha podido apuntar la actividad en el registro" | Falta Java, es muy antiguo o el fichero `actividad.log` no se puede escribir | La aplicación sigue funcionando. Avisa a informática |

![Aviso cuando no hay conexión con el servidor](capturas/09-sin-conexion.png)

---

## 12. Atajos de teclado

Toda la aplicación se puede manejar sin ratón.

| Atajo | Qué hace |
|---|---|
| **Tab** / **Mayús+Tab** | Pasa al siguiente / anterior campo o botón |
| **Alt + letra subrayada** | Pulsa ese botón o va a ese campo (por ejemplo **Alt+A** = Añadir, **Alt+R** = Recargar, **Alt+S** = Salir) |
| **Ctrl+F** | En Oportunidades y Productos, va al buscador |
| **Esc** en el buscador | Borra lo escrito |
| **Intro** en una fila / **doble clic** | Abre el detalle |
| **Flechas** en la lista | Cambian la fila seleccionada |

En **Oportunidades**:

| Atajo | Qué hace |
|---|---|
| **Alt+B** | Buscar |
| **Alt+T** | Etapa |
| **Alt+L** | Limpiar filtros |
| **Alt+I** | Informe |
