# Grupo Rojo · ERP

Aplicación de escritorio para el día a día comercial de una empresa: clientes, catálogo de productos, oportunidades de venta con su seguimiento, presupuestos y pedidos. Está hecha en **Visual Basic .NET con Windows Forms (.NET 10)** y todos los datos los pide y los guarda a través de la **API REST** del equipo ([repositorio de la API](https://github.com/unaim-cebanc/GrupoRojo_Reto2_Procesos)).

## Módulos

| Módulo | Qué permite |
|---|---|
| Clientes | Listar, filtrar, ver, crear, modificar y eliminar |
| Productos | Listar, filtrar y ver (solo consulta) |
| Oportunidades | Listar, filtrar, ver, crear, modificar, eliminar y sacar el informe en HTML o PDF |
| Seguimiento comercial | Consultar y apuntar las llamadas, reuniones y notas de cada oportunidad |
| Presupuestos | Listar, ver, crear, modificar, confirmar, cancelar, eliminar y sacar el documento en HTML o PDF |
| Pedidos | Listar y ver el detalle (solo consulta) y sacar el documento en HTML o PDF |

## Documentación

| Documento | Para quién |
|---|---|
| [Manual de usuario](docs/manual-usuario.md) | Quien usa la aplicación cada día |
| [Manual de soporte e instalación](docs/manual-instalacion.md) | Quien la instala y la mantiene |
| [Casos de prueba](docs/casos-prueba.md) | Pruebas hechas, con lo esperado y lo obtenido |
| [Correspondencias con Odoo](docs/correspondencias-odoo.md) | Qué parte de Odoo corresponde a cada pantalla |
| [Tríptico](docs/triptico/triptico.pdf) | Resumen de una hoja para el usuario |

La documentación técnica sigue el formato [DIVIO](https://documentation.divio.com/):

| Tipo | Para qué sirve | Documento |
|---|---|---|
| **Tutorial** | Aprender a usar la aplicación desde cero | [Nuestro primer presupuesto](docs/tutorial.md) |
| **Guías prácticas** | Resolver una tarea concreta | [Guías](docs/guias.md) |
| **Referencia** | Consultar tecnologías, módulos, rutas y estructura | [Referencia](docs/referencia.md) |
| **Explicación** | Entender por qué está hecha así | [Explicación](docs/explicacion.md) |

## Requisitos rápidos

- Windows 10 u 11.
- Visual Studio con el SDK de .NET 10 (solo para compilarla; la carpeta de instalación ya lo lleva incluido).
- Java 17 o posterior en el `PATH` (lo usa el registro de actividad, `lib\logger.jar`; su código está en `logger/`).
- La variable de entorno de usuario `API_TOKEN` para poder guardar cambios (apartado 3.3 del manual de instalación).
- Acceso de red a la API del equipo.

## Equipo

Grupo Rojo · 2DM3 · Reto 2
