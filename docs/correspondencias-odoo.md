# Correspondencias con Odoo · Oportunidades, Productos e informe

Qué pantalla u operación de Odoo (módulos CRM y Ventas, los que usamos en el Reto 1) corresponde a cada parte de nuestra aplicación. También se indican las simplificaciones, todas dentro de las que permite el enunciado.

Las capturas de cada pantalla de nuestra aplicación están en el manual de usuario.

## Oportunidades (CRM)

| Odoo | Nuestra aplicación | Diferencias / simplificaciones |
|---|---|---|
| CRM → Funnel. Las oportunidades se ven en columnas por etapa (kanban) o en lista | **Oportunidades**: lista con columna **Etapa** (con color y texto) y filtro por etapa | En lugar de columnas usamos una lista con filtro; la información es la misma |
| Buscador de CRM (por oportunidad, cliente, comercial) | **Buscar**: busca a la vez en asunto, cliente y responsable | — |
| Filtros de CRM y botón para quitarlos | Filtro **Etapa** + **Limpiar filtros** | — |
| Botón **Nuevo** → formulario de oportunidad | **Añadir Oportunidad** → formulario | — |
| Abrir una oportunidad y editarla | **Modificar** (y **Ver Oportunidad** para consultarla sin cambiarla) | — |
| Campo **Cliente** | **Cliente** (desplegable con los clientes, los mismos que en Ventas) | El cliente se comparte entre módulos, como en Odoo |
| Campo **Comercial** (vendedor) | **Responsable** (desplegable) | La lista de responsables es fija, la da la empresa. El enunciado no pide configurar equipos comerciales |
| Campo **Ingreso esperado** | **Ingreso previsto (€)** | Es un concepto distinto del total del presupuesto, igual que en Odoo |
| Campo **Cierre esperado** | **Fecha de cierre** | — |
| Etapas del funnel (Nuevo, Calificado, Propuesta, Ganado) | Etapas **Nueva, En proceso, Completada** | Etapas proporcionadas por el enunciado |
| Botón **Ganado** | Etapa **Completada** | Ganar **no** confirma el presupuesto: igual que en Odoo, son acciones distintas |
| Botón **Perdido** → ventana para elegir el **motivo de pérdida** | Etapa **Perdida** + campo **Motivo de pérdida** (obligatorio) | En Odoo "perdida" no es una etapa sino un estado; aquí se trata como una etapa más, con el mismo efecto |
| Las oportunidades perdidas desaparecen del funnel; se ven con el filtro **Perdidas** y se recuperan con **Restaurar** | Por defecto se ven las **Activas (sin perdidas)**. Con el filtro **Etapa: Perdida** se ven y, al cambiarles la etapa, se recuperan | Mismo comportamiento: oportunidad perdida recuperable mediante un filtro |
| Marcar la oportunidad como perdida: sus presupuestos abiertos siguen abiertos (la oportunidad solo se archiva) | Sus presupuestos en Borrador o Enviado pasan a **Cancelado**. Se conservan y se ven marcados como cancelados | **Decisión nuestra.** Una venta perdida no debería dejar un presupuesto vivo que alguien pueda confirmar por error. Así el cambio de etapa actualiza también el recurso relacionado (los presupuestos) y los dos ficheros se guardan en la misma operación. Se respeta lo que pide el enunciado: perder y confirmar son acciones distintas, la oportunidad se puede recuperar con el filtro y el documento cancelado se conserva |

## Informe de oportunidades

| Odoo | Nuestra aplicación | Diferencias / simplificaciones |
|---|---|---|
| CRM → Informes → **Funnel** (análisis), agrupado por etapa, con número de oportunidades e ingreso esperado | **Informe** (desde Oportunidades): agrupado por etapa, con recuentos, suma de ingresos previstos, subtotales y total | — |
| Filtros por fecha y por estado | Filtros **Cierre previsto desde / hasta** y **Situación**. El informe dice siempre qué fecha se ha usado para filtrar | — |
| Exportar | **Exportar a HTML** o **Exportar a PDF**: guarda exactamente lo que se está viendo | Odoo exporta a hoja de cálculo; el enunciado pide HTML y PDF |

## Productos (Ventas)

| Odoo | Nuestra aplicación | Diferencias / simplificaciones |
|---|---|---|
| Ventas → Productos → Productos: lista del catálogo | **Productos**: lista con nombre, existencias y precio | — |
| Buscador de productos | **Buscar** por nombre o por id | — |
| Filtro de productos disponibles | **Solo con existencias** | — |
| Abrir un producto | **Ver Producto** (solo consulta) | No hay altas ni modificaciones: el catálogo es proporcionado, como pide el enunciado |
