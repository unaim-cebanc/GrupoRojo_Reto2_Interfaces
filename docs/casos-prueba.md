# Casos de prueba · Oportunidades, Productos, informe de oportunidades y registro de actividad

Casos para comprobar los módulos de Oportunidades y Productos y el informe de oportunidades. Cada caso dice cómo repetirlo, qué tiene que pasar y qué ha pasado al probarlo.

**Datos de partida:** los datos del servidor del grupo el día de la prueba: 14 clientes, 7 oportunidades (entre ellas la nº 4 "Palas para los alumnos de la escuela", que está **Perdida**), 9 presupuestos y 6 productos. Los clientes y oportunidades "Prueba..." son de pruebas anteriores.

**Versión probada:** `master` del 17/12/2026 (commit 8afef6f), publicada con `dotnet publish` en una carpeta aparte y abierta fuera de Visual Studio, contra la API de `192.168.97.62:2080`.

**Fecha de las pruebas:** 17/12/2026

---

## Resumen

| Nº | Qué se prueba | Resultado |
|---|---|---|
| CP-01 | Lista de oportunidades: las perdidas no salen por defecto | ✅ Correcto |
| CP-02 | Búsqueda por cliente | ✅ Correcto |
| CP-03 | Filtros combinados (texto + etapa) y limpiar filtros | ✅ Correcto |
| CP-04 | Recuperar una oportunidad perdida mediante el filtro | ✅ Correcto |
| CP-05 | Crear una oportunidad con ingreso previsto y responsable | ✅ Correcto |
| CP-06 | Validación: datos incorrectos en el formulario | ✅ Correcto |
| CP-07 | Rechazo del servidor: asunto repetido (409) | ✅ Correcto |
| CP-08 | Rechazo del servidor: borrar una oportunidad con presupuesto (409) | ✅ Correcto |
| CP-09 | Ganar una oportunidad no confirma su presupuesto | ✅ Correcto |
| CP-10 | Fallo de conexión con el servidor | ✅ Correcto (tras corregir un defecto) |
| CP-11 | Sin token: se puede consultar pero no guardar | ✅ Correcto |
| CP-12 | Informe: recuentos y suma de ingresos por etapa | ✅ Correcto |
| CP-13 | Informe: filtro por periodo y aviso de fechas mal puestas | ✅ Correcto (tras corregir un defecto) |
| CP-14 | Informe: exportar a HTML | ✅ Correcto |
| CP-15 | Productos: búsqueda por nombre e id, y solo con existencias | ⚠️ Correcto en parte |
| CP-16 | Manejo con teclado | ✅ Correcto |
| CP-17 | Perder una oportunidad cancela sus presupuestos abiertos | ✅ Correcto |
| CP-18 | Registro: el fichero no existe | ✅ Correcto |
| CP-19 | Registro: escrituras seguidas | ✅ Correcto |
| CP-20 | Registro: leer las últimas entradas | ✅ Correcto |
| CP-21 | Registro: errores de acceso y de argumentos | ✅ Correcto |
| CP-22 | Registro: las operaciones se apuntan después de que conteste el servidor | ✅ Correcto |
| CP-23 | Registro: consultar y exportar a HTML desde la aplicación | ✅ Correcto |
| CP-24 | Registro: equipo sin Java | ✅ Correcto |

---

## Casos

### CP-01 · Lista de oportunidades: las perdidas no salen por defecto

- **Pasos:** abrir **Oportunidades**.
- **Esperado:** en Etapa pone "Activas (sin perdidas)". La oportunidad nº 4 (Perdida) no está en la tabla. Debajo de los filtros pone cuántas se ven de cuántas hay y "1 perdida(s) oculta(s)".
- **Observado:** Etapa pone "Activas (sin perdidas)". La nº 4 no está. El contador dice "6 de 7 oportunidades · 1 perdida(s) oculta(s): elige "Perdida" en Etapa para verlas".
- **Conclusión:** Correcto.

### CP-02 · Búsqueda por cliente

- **Pasos:** en Oportunidades, escribir en **Buscar** parte del nombre de un cliente (en minúsculas).
- **Esperado:** mientras se escribe, la tabla deja solo las oportunidades de ese cliente. No importa si se escribe en mayúsculas o minúsculas. El contador cambia.
- **Observado:** Al escribir "norte" quedan las nº 2 y 5 (Distribuciones Norte S.A.) y el contador pasa a "2 de 7 oportunidades".
- **Conclusión:** Correcto.

### CP-03 · Filtros combinados y limpiar filtros

- **Pasos:**
  1. Elegir **Etapa: En proceso**.
  2. Escribir en Buscar una palabra del asunto de una de ellas.
  3. Pulsar **Limpiar filtros**.
- **Esperado:**
  1. Solo salen las que están En proceso.
  2. Solo salen las que están En proceso **y** tienen esa palabra.
  3. El buscador se vacía, la etapa vuelve a "Activas (sin perdidas)" y el cursor queda en el buscador.
- **Observado:** Con En proceso salen 4. Al añadir "bicicletas" queda solo la nº 5. Limpiar filtros vacía el buscador, vuelve a "Activas (sin perdidas)" y deja el cursor en el buscador.
- **Conclusión:** Correcto.

### CP-04 · Recuperar una oportunidad perdida mediante el filtro

- **Pasos:**
  1. En Etapa, elegir **Perdida**.
  2. Seleccionar la nº 4 y pulsar **Modificar**.
  3. Cambiar la etapa a **En proceso** y guardar.
  4. Volver a poner Etapa en "Activas (sin perdidas)".
- **Esperado:**
  1. Aparece la nº 4. Con **Ver Oportunidad** se ve su motivo de pérdida.
  2. Se abre el formulario con sus datos.
  3. Mensaje "La oportunidad se ha modificado correctamente". La lista se vuelve a pedir al servidor.
  4. La nº 4 aparece ahora entre las activas, En proceso.
- **Observado:** Con Perdida sale la nº 4. Ver Oportunidad enseña el motivo "Precio superior al de la competencia". Al pasarla a En proceso sale "La oportunidad se ha modificado correctamente" y aparece entre las activas (7 de 7). Después se volvió a dejar Perdida con su motivo, para no cambiar los datos de demostración.
- **Conclusión:** Correcto.

### CP-05 · Crear una oportunidad con ingreso previsto y responsable

- **Pasos:** pulsar **Añadir Oportunidad** y rellenar: asunto "Prueba CP-05", un cliente, responsable "Laura Martín", ingreso previsto `2.500,00`, fecha de cierre dentro de un mes. Guardar.
- **Esperado:** mensaje de que se ha creado. Aparece en la tabla con etapa Nueva, responsable Laura Martín e ingreso previsto 2.500,00 €. Al abrir **Ver Oportunidad** salen los mismos datos.
- **Observado:** Se crea la nº 8 "Prueba CP-05" (cliente Gimnasio Prueba Transacción, ingreso 17/12/2026, cierre 17/01/2027). En la tabla sale Nueva, Laura Martín y 2.500,00 €. En el servidor se guarda `ingresoPrevisto: 2500` e `idResponsable: 1`.
- **Conclusión:** Correcto.

### CP-06 · Validación: datos incorrectos en el formulario

- **Pasos:** en Añadir Oportunidad, probar por separado:
  1. Asunto de 2 letras.
  2. Sin responsable.
  3. Ingreso previsto `abc`.
  4. Etapa Perdida sin motivo.
  5. Fecha de cierre anterior a la de ingreso.
- **Esperado:** en cada caso sale un aviso que dice qué está mal y cómo corregirlo. El cursor va al campo que hay que corregir. **No se pierde nada de lo escrito** y no se envía nada al servidor.
- **Observado:** 1. "El asunto debe tener entre 3 y 150 caracteres." 2. "Elige el responsable de la oportunidad." 3. "El ingreso previsto tiene que ser un importe en euros mayor o igual que 0 (por ejemplo 1500,00), o dejarse vacío." 4. "Indica el motivo por el que se ha perdido la oportunidad." 5. "La fecha de cierre no puede ser anterior a la de ingreso." En todos los casos el formulario sigue abierto con lo escrito y no se crea nada en el servidor.
- **Conclusión:** Correcto.

### CP-07 · Rechazo del servidor: asunto repetido (409)

- **Pasos:** crear una oportunidad con **el mismo asunto y el mismo cliente** que una que ya existe.
- **Esperado:** el servidor la rechaza (409). La aplicación enseña el aviso "No se ha podido guardar la oportunidad" con el motivo que da el servidor ("El cliente ya tiene una oportunidad con ese asunto") y cómo seguir. El formulario sigue abierto con los datos para poder corregirlos.
- **Observado:** Sale "No se ha podido guardar la oportunidad" con "El cliente ya tiene una oportunidad con ese asunto" y "Corrige ese dato y vuelve a guardar." El formulario sigue abierto con los datos.
- **Conclusión:** Correcto.

### CP-08 · Rechazo del servidor: borrar una oportunidad con presupuesto (409)

- **Pasos:** seleccionar una oportunidad que tenga presupuesto, pulsar **Eliminar** y confirmar.
- **Esperado:** el servidor lo rechaza (409) y la aplicación avisa de que tiene presupuestos. La oportunidad sigue en la lista.
- **Observado:** Con la nº 7 (tiene el presupuesto 9): primero pide confirmación y, al aceptar, sale "No se puede borrar la oportunidad: tiene 1 presupuesto(s)". La oportunidad sigue en la lista.
- **Conclusión:** Correcto.

### CP-09 · Ganar una oportunidad no confirma su presupuesto

- **Pasos:** modificar una oportunidad que tenga un presupuesto en Borrador o Enviado y ponerla en **Completada**. Después mirar el presupuesto en Presupuestos.
- **Esperado:** la oportunidad queda Completada y el presupuesto **sigue en el mismo estado**. Como en Odoo, ganar la oportunidad y confirmar el presupuesto son dos acciones distintas.
- **Observado:** A la nº 8 se le hizo el presupuesto 10 (Borrador). Al poner la oportunidad en Completada, el servidor la guarda Completada y el presupuesto 10 sigue en Borrador.
- **Conclusión:** Correcto.

### CP-10 · Fallo de conexión con el servidor

- **Pasos:** con la API parada (o el equipo sin red), abrir la aplicación, entrar en Oportunidades, pulsar **Añadir Oportunidad** y abrir el Informe. Después encender la API y pulsar **Recargar**.
- **Esperado:** la página principal pone "Sin conexión con la API". Oportunidades enseña un mensaje de error en vez de quedarse colgada. Añadir Oportunidad avisa de que no puede cargar los clientes y se cierra sin dejar la aplicación colgada. El informe enseña un aviso con lo que hay que hacer y no deja exportar. Al volver la API, Recargar trae los datos.
- **Observado:** se paró la API en el servidor (`systemctl stop api-rest`). La página principal pone "● Sin conexión con la API". Oportunidades no se queda colgada, pero el aviso tardaba unos 40 segundos en salir y enseñaba el detalle técnico completo del error (varias pantallas de texto en inglés). Lo mismo al abrir Añadir Oportunidad ("Error al cargar los clientes"), que después se cierra sin dejar la aplicación colgada. El watchdog del servidor volvió a arrancar la API en menos de 2 minutos y **Recargar** trajo las 6 oportunidades activas.
- **Defecto y corrección:** el mensaje se cambió a "No se ha podido conectar con el servidor. Comprueba que el equipo tiene conexión a la red y vuelve a intentarlo. Si sigue sin funcionar, avisa al responsable del servidor." y la espera por dirección se bajó de 10 a 5 segundos. Repetida la prueba sin conexión (con la aplicación apuntando a un proxy inexistente): el aviso sale en unos 14 segundos y se entiende (captura `capturas/09-sin-conexion.png`). El informe enseña "No se han podido cargar las oportunidades. No hay conexión con el servidor. Comprueba que el equipo tiene red y pulsa Recargar datos..." y Exportar a HTML queda en gris.
- **Segundo defecto y corrección (versión con exportación a PDF):** al repetir la prueba aparecieron dos fallos más. (1) Sin conexión, al pulsar un módulo en la página principal parecía que no pasaba nada: el aviso salía, pero escondido detrás de la ventana del módulo, que se abría vacía. (2) Si el servidor se caía con un módulo abierto, Recargar enseñaba el mensaje técnico de Windows ("No se puede establecer una conexión ya que el equipo de destino denegó expresamente dicha conexión..."). Se corrigió en la conexión común a todos los módulos: antes de abrir un módulo se comprueba que el servidor responde y, si no, el aviso sale encima de la página principal y el módulo no se abre; y cualquier fallo de red, pase cuando pase, se convierte en el mismo aviso claro. Repetida la prueba: el aviso sale delante al pulsar Oportunidades sin conexión, y con Oportunidades abierto y la conexión cortada, Recargar enseña "No se ha podido conectar con el servidor..." en lugar del texto técnico.
- **Conclusión:** Correcto tras corregir los defectos del mensaje.

### CP-11 · Sin token: se puede consultar pero no guardar

- **Pasos:** quitar la variable `API_TOKEN`, volver a entrar en Windows y abrir la aplicación. Consultar oportunidades e intentar modificar una.
- **Esperado:** al conectar sale el aviso "Falta el token de la API". La consulta funciona. Al guardar, el servidor lo rechaza (401) y la aplicación enseña "Sin permiso para guardar". No cambia nada en el servidor.
- **Observado:** al arrancar sale "Falta el token de la API" con "No está configurada la variable de entorno API_TOKEN. Podrás consultar los datos, pero el servidor rechazará las altas, modificaciones y borrados." La lista de oportunidades se carga. Al guardar la nº 7 sale "Sin permiso para guardar": "El servidor no ha aceptado el token de acceso (variable API_TOKEN), así que no deja guardar cambios. Pide el token correcto al responsable del servidor." El formulario sigue abierto con los datos y en el servidor no cambia nada.
- **Conclusión:** Correcto. Para probarlo sin cerrar la sesión de Windows se abrió la aplicación desde una consola sin la variable. Antes de esta prueba se corrigió un cambio que hacía leer el token de la configuración de la aplicación (y lo dejaba escrito en el repositorio); ahora se lee otra vez de la variable de entorno.

### CP-12 · Informe: recuentos y suma de ingresos por etapa

- **Pasos:** dar importe a varias oportunidades. Abrir **Informe** desde Oportunidades, sin tocar los filtros.
- **Esperado:** la cabecera dice "Fecha utilizada para filtrar: Fecha prevista de cierre", "Periodo: Sin límite" y "Situación: Todas". El resumen tiene una fila por etapa. Los recuentos coinciden con la lista de Oportunidades (con Etapa en "Todas"). Las sumas coinciden con los importes, y el total es la suma de las etapas. En las perdidas sale el motivo.
- **Observado:** Sin filtros: Nueva 1 (4.000,00 €), En proceso 5 (2.500,00 €), Completada 1 (0,00 €), Perdida 1 (2.500,00 €). Total 8 oportunidades y 9.000,00 €, igual que la lista con Etapa en "Todas". Sale "5 oportunidad(es) no tienen ingreso previsto y suman 0 €." En la perdida sale el motivo.
- **Conclusión:** Correcto.

### CP-13 · Informe: filtro por periodo y aviso de fechas mal puestas

- **Pasos:**
  1. Marcar **desde** y **hasta** con un periodo que contenga solo algunas fechas de cierre.
  2. Poner "desde" posterior a "hasta".
- **Esperado:**
  1. Solo entran las oportunidades con fecha de cierre dentro del periodo. La cabecera dice el periodo. Si alguna no tiene fecha de cierre, sale un aviso de que no entra.
  2. En lugar del informe sale el aviso "La fecha desde es posterior a la fecha hasta..." y el botón Exportar se desactiva.
- **Observado:** 1. Del 01/01/2026 al 31/12/2026 salen 4 (3 En proceso y 1 Completada, 2.500,00 €) y la cabecera dice "del 01/01/2026 al 31/12/2026". No salió el aviso de oportunidades sin fecha porque todas tenían fecha de cierre. 2. Con "desde" 01/01/2027 sale "La fecha "desde" es posterior a la fecha "hasta". Cambia una de las dos para ver el informe." y Exportar a HTML no hace nada.
- **Conclusión:** Correcto, con un defecto: el botón Exportar, aunque estaba desactivado, se seguía viendo rojo como si se pudiera pulsar. **Corregido:** ahora se pone gris al desactivarse y vuelve a rojo al corregir la fecha (comprobado el 17/12/2026).

### CP-14 · Informe: exportar a HTML

- **Pasos:** con un filtro puesto (por ejemplo Situación: Abiertas), pulsar **Exportar a HTML**, guardarlo y elegir **Abrir en el navegador**.
- **Esperado:** se guarda el fichero `.html`. En el navegador se ve el mismo informe que en la aplicación: mismos datos, misma situación y periodo en la cabecera, y la fecha y hora de generación.
- **Observado:** Con Situación "Abiertas (Nueva y En proceso)": 6 oportunidades y 6.500,00 €. Se guarda `informe-oportunidades-abiertas.html` (copia en `docs/ejemplos`). Sale "Informe guardado" con el botón "Abrir en el navegador". En el navegador se ve lo mismo que en la aplicación, con la situación, el periodo y "Generado el 17/12/2026 a las 11:50".
- **Conclusión:** Correcto.

### CP-15 · Productos: búsqueda por nombre e id, y solo con existencias

- **Pasos:** abrir **Productos**.
  1. Buscar parte de un nombre.
  2. Buscar un número de id.
  3. Marcar **Solo con existencias**.
- **Esperado:**
  1. Salen los productos con ese texto en el nombre.
  2. Sale el producto con ese id.
  3. Desaparecen los que tienen 0 existencias.
  
  No hay botones para dar de alta ni modificar productos (catálogo proporcionado).
- **Observado:** "pala" deja solo "Pala de pádel". "6" deja solo "Bicicleta estática". Al marcar Solo con existencias siguen los 6, porque ninguno tiene 0 existencias. Solo hay botones Ver Producto, Recargar y Salir.
- **Conclusión:** Correcto, pero el filtro de existencias no se ha podido ver quitando productos: haría falta un producto con 0 existencias.

### CP-16 · Manejo con teclado

- **Pasos:** en Oportunidades, sin usar el ratón:
  1. Pulsar **Ctrl+F**, escribir algo y pulsar **Esc**.
  2. Recorrer la ventana con **Tab**. En la tabla, elegir una fila con las flechas y pulsar **Intro**.
  3. Abrir el formulario con **Alt+A**, rellenarlo con Tab y guardar con **Alt+A** (botón "Añadir oportunidad").
- **Esperado:**
  1. El cursor va al buscador y Esc lo vacía.
  2. El orden es: filtros, tabla y botones. Intro abre el detalle de la fila.
  3. Se puede hacer todo el alta con el teclado.
- **Observado:** Ctrl+F lleva al buscador y Esc lo vacía. Con Tab: buscador, etapa, Limpiar filtros y tabla. Con las flechas e Intro se abre el detalle de la nº 3. Alt+A abre el alta; se rellenó con el teclado y se guardó con Alt+A (nº 9 "Prueba CP-16 teclado").
- **Conclusión:** Correcto. Nota: en las listas desplegables cada letra salta al primer elemento que empieza por ella, así que hay que escribir solo la primera letra (por ejemplo "G" para "Gimnasio...").

### CP-17 · Perder una oportunidad cancela sus presupuestos abiertos

- **Pasos:** modificar una oportunidad que tenga un presupuesto en Borrador o Enviado, ponerla en **Perdida** con un motivo y guardar. Después mirar el presupuesto en Presupuestos.
- **Esperado:** la oportunidad deja de verse entre las activas y sale con el filtro Perdida. Su presupuesto pasa a **Cancelado**: no se borra, se conserva marcado como cancelado.
- **Observado:** la nº 8 (con el presupuesto 10 en Borrador) se puso Perdida con el motivo "El cliente ha encontrado un precio más bajo en otra tienda.". Desaparece de las activas ("1 perdida(s) oculta(s)" pasa a 2) y en el servidor el presupuesto 10 queda **Cancelado**.
- **Conclusión:** Correcto.

---

## Registro de actividad

Probado el 18/12/2026 con la rama `feature/registro-actividad`. Para no mezclar las pruebas con el registro real, en CP-18 a CP-21 la variable `ACTIVIDAD_LOG` apuntaba a una carpeta de pruebas (`...\cp\logs\actividad.log`) y el jar se lanzó a mano desde PowerShell.

### CP-18 · Registro: el fichero no existe

- **Pasos:** con la carpeta `cp` sin crear, ejecutar `java -jar logger.jar consultar` y después `java -jar logger.jar registrar Presupuestos 1 "Crear presupuesto" OK`.
- **Esperado:** consultar no da error, simplemente no devuelve nada. Al registrar se crean la carpeta `cp\logs` y el fichero `actividad.log`.
- **Observado:** consultar no escribe nada y termina con código 0; la carpeta sigue sin existir. Al registrar aparecen la carpeta y el fichero con la primera línea.
- **Conclusión:** Correcto.

### CP-19 · Registro: escrituras seguidas

- **Pasos:** registrar tres presupuestos seguidos y después `registrar Clientes 4 "Nombre | raro" "Rechazado (409)"`.
- **Esperado:** quedan las cuatro líneas, en orden y sin borrar las anteriores. La barra `|` que venía en el texto no rompe la línea.
- **Observado:** el fichero tiene las cuatro líneas en orden. La última queda como `Clientes | 4 | Nombre / raro | Rechazado (409)`.
- **Conclusión:** Correcto.

### CP-20 · Registro: leer las últimas entradas

- **Pasos:** con las cuatro líneas de CP-19, ejecutar `java -jar logger.jar consultar 2`.
- **Esperado:** salen solo las dos últimas, la más antigua primero.
- **Observado:** salen la del presupuesto 3 y la del cliente 4. Código 0.
- **Conclusión:** Correcto.

### CP-21 · Registro: errores de acceso y de argumentos

- **Pasos:**
  1. Marcar `actividad.log` como solo lectura y registrar una entrada.
  2. Ejecutar `consultar 0`.
  3. Ejecutar una operación que no existe (`borrar`).
- **Esperado:** ninguno se queda colgado ni muestra un error de Java sin explicar. Cada caso dice qué ha pasado y termina con un código distinto de 0.
- **Observado:**
  1. "No se ha podido usar el fichero ...actividad.log: no hay permiso para leerlo o escribirlo (puede que sea de solo lectura o que lo tenga abierto otro programa)." Código 1.
  2. "La cantidad de entradas tiene que ser un número mayor que 0." Código 2.
  3. "Operación desconocida: borrar" y la forma de uso. Código 2.
- **Conclusión:** Correcto.

### CP-22 · Registro: las operaciones se apuntan después de que conteste el servidor

- **Pasos:** abrir la aplicación, guardar el cliente 2 sin cambiar nada y cerrar. Volver a abrirla sin la variable `API_TOKEN` e intentar guardar el cliente 1.
- **Esperado:** se apuntan la apertura, el cliente 2 con `OK`, el cierre, la nueva apertura y el cliente 1 con el código con el que lo ha rechazado el servidor.
- **Observado:** en el fichero quedan, en orden: Inicio de la aplicación, `Clientes | 2 | Modificar cliente | OK`, Inicio de la aplicación, `Clientes | 1 | Modificar cliente | Rechazado (401)` y Cierre de la aplicación. El cliente 2 queda igual en el servidor.
- **Conclusión:** Correcto.

### CP-23 · Registro: consultar y exportar a HTML desde la aplicación

- **Pasos:** en la ventana principal, abrir **Registro de actividad**, mirar la tabla y pulsar **Exportar a HTML**.
- **Esperado:** se ven las últimas entradas con la más reciente arriba y la rechazada en rojo. El HTML tiene las mismas filas y el mismo orden.
- **Observado:** la pantalla muestra "4 entradas (1 con error)" y la ruta del fichero; la fila del 401 sale en rojo. El HTML guardado tiene las 4 filas en el mismo orden, "Correctas / con error: 3 / 1" y la fecha en la que se generó.
- **Conclusión:** Correcto. Antes de esta prueba la exportación daba un error de conversión: el nombre de la función que escapa el HTML coincidía con el de una variable (en Visual Basic no se distinguen mayúsculas). Se cambió el nombre y se volvió a probar.

### CP-24 · Registro: equipo sin Java

- **Pasos:** abrir la aplicación con un `PATH` en el que no hay Java.
- **Esperado:** la aplicación avisa de que no puede apuntar la actividad, pero se abre y funciona.
- **Observado:** sale una sola vez el aviso "No se ha podido apuntar la actividad en el registro (actividad.log). La aplicación sigue funcionando con normalidad." y "No se ha encontrado Java en este equipo. Instala Java 17 o una versión posterior y vuelve a abrir la aplicación." Después la ventana principal funciona con normalidad.
- **Conclusión:** Correcto. Antes de este cambio, sin Java la aplicación fallaba al arrancar.
