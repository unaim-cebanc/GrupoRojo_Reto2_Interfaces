# Tutorial: nuestro primer presupuesto

En este reto nos propusimos hacer una aplicación de escritorio para el día a día comercial de una empresa: saber quiénes son nuestros clientes, qué vendemos, qué oportunidades tenemos abiertas, qué presupuestos hemos enviado y cuáles han acabado en pedido. La hemos hecho con Windows Forms en Visual Basic .NET, y todos los datos los pide y los guarda a través de nuestra propia API REST.

Este recorrido está pensado para alguien que abre la aplicación por primera vez. Al terminarlo habrá creado un presupuesto y lo habrá visto convertirse en pedido.

## Antes de empezar

- Un equipo con Windows y el SDK de .NET 10.
- Java instalado y accesible desde la línea de comandos, porque el registro de entrada y salida es un `.jar`.
- La variable de entorno `API_TOKEN` configurada, para poder guardar (ver el [manual de instalación](manual-instalacion.md), apartado 3.3).
- Acceso a la red en la que está publicada la API.

## Pasos

1. Abre la solución `GrupoRojo_Reto2.slnx` y pulsa **Iniciar**, o ejecuta `dotnet run` en la carpeta del proyecto.
2. En la pantalla principal, espera a ver **Conectado a la API** en verde.
3. Entra en **Presupuestos** y pulsa **Crear presupuesto**.
4. Elige un cliente, revisa las fechas y añade al menos una línea de producto.
5. Guarda. El presupuesto aparece en la lista.
6. Ábrelo con **Ver presupuesto** y, mientras esté en Borrador, confírmalo.
7. Vuelve al inicio y entra en **Pedidos**: el presupuesto confirmado aparece allí, con su detalle.
