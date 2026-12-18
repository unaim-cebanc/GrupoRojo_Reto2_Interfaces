# Referencia

## Tecnologías

| Elemento | Elección |
|---|---|
| Lenguaje | Visual Basic .NET |
| Interfaz | Windows Forms sobre .NET 10 |
| Comunicación | HttpClient y JSON (System.Text.Json) |
| Exportación a PDF | WebView2 |
| Registro de uso | logger.jar (Java) |
| Control de versiones | Git y GitHub |

## Módulos

| Módulo | Qué permite |
|---|---|
| Clientes | Listar, filtrar, ver, crear, modificar y eliminar |
| Productos | Listar, filtrar y ver (solo consulta) |
| Oportunidades | Listar, filtrar, ver, crear, modificar, eliminar y generar informes |
| Presupuestos | Listar, ver, crear, modificar, confirmar, cancelar y eliminar |
| Pedidos | Listar y ver detalle y estado (solo consulta) |
| Seguimiento comercial | Consultar y registrar actuaciones de cada oportunidad |
| Registro de actividad | Consultar las últimas entradas de `actividad.log` y exportarlas a HTML |

## Rutas de la API que usa la aplicación

| Recurso | Operaciones |
|---|---|
| `health` | GET |
| `clientes` | GET, POST, PUT, DELETE |
| `productos` | GET |
| `oportunidades` | GET, POST, PUT, DELETE |
| `oportunidades/{id}/actuaciones` | GET, POST |
| `presupuestos` | GET, POST, PUT, DELETE |
| `presupuestos/{id}/confirmar` y `/cancelar` | POST |
| `lineaventa?idPresupuesto={id}` | GET |

Las operaciones que cambian datos (POST, PUT y DELETE) llevan el token en la cabecera `Authorization: Bearer`. La aplicación lo lee de la variable de entorno `API_TOKEN`.

## Estructura del proyecto

- `FrmPrincipal`: menú de entrada y estado de la conexión.
- `Api.vb`: la conexión y todas las llamadas al servidor.
- `ReglasApi.vb`: las reglas de búsqueda y filtrado.
- `Clientes`, `Productos`, `Oportunidades`, `Presupuestos` y `Pedidos`: una carpeta por módulo, con sus formularios y sus clases.
- `Documentos`: el documento del presupuesto o pedido y su exportación a HTML o PDF.
- `Registro`: la llamada a `logger.jar`, la pantalla del registro de actividad y su exportación a HTML.
- `lib\logger.jar`: el registro de actividad ya compilado. Su código fuente (Java) está en `logger`.
