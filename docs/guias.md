# Guías prácticas

## Dar de alta, modificar o borrar un cliente

En **Clientes** usamos **Añadir Cliente**, **Modificar Cliente** o **Eliminar Cliente** sobre la fila seleccionada. Antes de borrar, la aplicación pide confirmación. Un cliente con oportunidades o presupuestos no se puede borrar.

Para encontrar un cliente escribimos parte del nombre o del código postal, o elegimos un código postal de la lista, y aplicamos el filtro. **Limpiar filtros** vuelve a mostrarlos todos.

## Consultar el catálogo

En **Productos** podemos buscar por nombre o por identificador y marcar que solo se muestren los que tienen existencias. **Ver Producto** abre la ficha. El catálogo es solo de consulta.

## Seguir una oportunidad

1. Entra en **Oportunidades**. Por defecto se muestran las activas, sin las perdidas.
2. Filtra por etapa (Nueva, En proceso, Completada, Perdida) o busca por asunto, cliente o responsable.
3. Añade o modifica la oportunidad, con su responsable y el ingreso previsto; si la marcas como perdida, hay que indicar el motivo.
4. Abre las actuaciones para ver las llamadas, reuniones y notas.

## Registrar una actuación

1. Entra en **Seguimiento comercial** o en **Oportunidades** y selecciona una oportunidad.
2. Pulsa **Ver Actuaciones**.
3. En **Nueva actuación**, elige Llamada, Reunión o Nota y escribe la descripción.
4. Pulsa **Guardar actuación**. Se guarda con la fecha del día y aparece en la lista.

## Sacar el informe de oportunidades

1. En **Oportunidades**, pulsa **Informe**.
2. Elige la situación (todas, abiertas, ganadas, perdidas…) y, si quieres, un periodo por fecha prevista de cierre.
3. El informe muestra un resumen por etapa con los ingresos previstos y el detalle de cada oportunidad.
4. Expórtalo a HTML o a PDF y ábrelo.

## Modificar, confirmar o cancelar un presupuesto

Las tres acciones están en el detalle del presupuesto y solo se activan si está en Borrador. En ese estado se pueden editar las fechas y las líneas, y el total se recalcula al momento.

## Sacar el documento de un presupuesto o pedido

En el detalle del presupuesto pulsa **Documento** (en el pedido, **Documento del pedido**), elige PDF o HTML y dónde guardarlo.

## Consultar un pedido

En **Pedidos** seleccionamos uno y pulsamos **Ver Pedido**, o hacemos doble clic. Vemos el cliente, la fecha, el estado, la validez y las líneas. No se puede crear, modificar ni borrar.

## Si no conecta

Si en la pantalla principal aparece **Sin conexión con la API**, comprobamos que el servidor está arrancado y que nuestro equipo llega a alguna de las direcciones configuradas en `Api.vb`.
