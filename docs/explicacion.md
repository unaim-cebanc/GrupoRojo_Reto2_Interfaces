# Explicación: por qué lo hicimos así

## Un único punto de conexión

Todos los formularios pasan por el mismo sitio para hablar con el servidor. La aplicación prueba las direcciones conocidas preguntando a `/health`, se queda con la primera que responde y la reutiliza. Así, si cambia la IP, solo tocamos un archivo.

## Que no se quede congelada

Las llamadas a la API son asíncronas. Cuando una pantalla necesita dos listas, por ejemplo pedidos y clientes para mostrar el nombre en vez del número, las pide a la vez.

## Que todo se parezca

Queríamos que, aprendida una pantalla, se supieran usar las demás. Por eso repetimos la misma estructura: cabecera con título, tabla en el centro y botones abajo. Usamos la misma tipografía (Segoe UI), el mismo rojo para la acción principal y los mismos diálogos de confirmación.

## Accesibilidad y usabilidad

- Atajos de teclado con Alt en los botones y etiquetas.
- Nombres accesibles en las tablas.
- Botones desactivados cuando la acción no tiene sentido, por ejemplo sin ninguna fila seleccionada.
- En las búsquedas, la tecla Escape borra el texto.
- Mensajes de error que dicen qué ha pasado, y validaciones antes de enviar los datos.

## Un pedido nace de un presupuesto

Al principio la pantalla de Pedidos dejaba crear y borrar pedidos a mano, y en la práctica duplicaba la de Presupuestos, porque las dos llamaban a la misma ruta. Siguiendo la forma de trabajar de Odoo, lo cambiamos: un pedido solo sale de confirmar un presupuesto. En la API son el mismo recurso y lo que los distingue es el estado; Pedidos muestra únicamente los que están en «Aceptado».

## Lo que hemos aprendido

Trabajamos con ramas, Pull Requests y commits repartidos durante el reto. Nos tocó resolver conflictos de mezcla más de una vez, y también descubrimos pantallas que se solapaban, como la de Pedidos. De ahí nos llevamos que conviene acordar antes qué hace cada módulo y cómo se llama cada ruta de la API.

## Bibliografía

- Microsoft. Documentación de Windows Forms: https://learn.microsoft.com/es-es/dotnet/desktop/winforms/
- Microsoft. Documentación de HttpClient: https://learn.microsoft.com/es-es/dotnet/api/system.net.http.httpclient
- Divio. The documentation system: https://documentation.divio.com/
- Odoo. Documentación de Ventas: https://www.odoo.com/documentation/
