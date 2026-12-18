# Manual de soporte e instalación · Grupo Rojo · ERP

Este manual es para la persona de informática que instala la aplicación en los equipos de la empresa y la mantiene funcionando. Para el uso diario de la aplicación está el manual de usuario.

La aplicación tiene dos partes:

- **La aplicación de escritorio** (este manual): se instala en cada equipo que la vaya a usar.
- **La API**: es un servidor central donde se guardan los datos. Ya está montada en el servidor de la empresa; sus detalles están en el apartado 7.

---

## 1. Qué se entrega

Una carpeta llamada `GrupoRojo_ERP` con estos ficheros:

| Fichero | Para qué sirve |
|---|---|
| `GrupoRojo_Reto2.exe` | La aplicación. Es lo que se abre. Lleva dentro .NET y los componentes de WebView2 que usa para guardar los informes y los documentos en PDF |
| `GrupoRojo_Reto2.dll.config` | Configuración de la aplicación |
| `lib\logger.jar` | Programa Java que apunta en un fichero de texto lo que se hace en la aplicación (registro de actividad) |

La carpeta `lib` tiene que estar siempre **al lado** del `.exe`. Si se mueve el `.exe` solo, la aplicación funciona pero no puede apuntar la actividad.

---

## 2. Requisitos del equipo

| Requisito | Detalle |
|---|---|
| Sistema operativo | Windows 10 u 11 de 64 bits |
| .NET | **No hace falta instalarlo.** La aplicación lo lleva incluido |
| Java | **Java 17 o posterior.** Lo usa el registro de actividad. Se comprueba con `java -version` |
| WebView2 | Para exportar a PDF. Viene con Windows 11; en Windows 10 se instala con Microsoft Edge actualizado o desde la web de Microsoft (*Microsoft Edge WebView2 Runtime*) |
| Red | El equipo tiene que llegar al servidor de la API (apartado 4) |
| Pantalla | 1366 × 768 o más con el escalado de Windows al 100 %. En pantallas Full HD (1920 × 1080) funciona hasta con el escalado al 125 % |

---

## 3. Instalación paso a paso

### 3.1 Copiar la carpeta

Copia la carpeta `GrupoRojo_ERP` entera en el equipo. Recomendamos `C:\Program Files\GrupoRojo_ERP`, aunque funciona en cualquier carpeta.

Si se quiere, crea un acceso directo a `GrupoRojo_Reto2.exe` en el escritorio.

### 3.2 Comprobar Java

Abre PowerShell y escribe:

```powershell
java -version
```

Tiene que salir `java version "17..."` o un número mayor. Si sale un error o una versión más baja, instala Java desde https://www.oracle.com/java/technologies/downloads/ y vuelve a probar.

### 3.3 Configurar el token de la API

Para crear, modificar o borrar datos, la API pide una contraseña de acceso llamada **token**. La aplicación la lee de una variable de entorno de Windows llamada `API_TOKEN`. Así el token no está escrito en ningún fichero de la aplicación.

El token lo da el responsable del servidor. **No lo envíes por correo ni lo apuntes en un papel.**

En PowerShell, con el usuario que va a usar la aplicación:

```powershell
[Environment]::SetEnvironmentVariable("API_TOKEN", "<el token>", "User")
```

Después **cierra la sesión de Windows y vuelve a entrar** (o reinicia), para que la aplicación vea la variable.

Sin el token, la aplicación lo avisa con el mensaje "Falta el token de la API". Se pueden consultar los datos, pero el servidor rechaza las altas, modificaciones y borrados.

### 3.4 Primer arranque

Abre `GrupoRojo_Reto2.exe`. Tiene que salir la página principal con los módulos (Clientes, Oportunidades, Productos...).

Windows puede enseñar el aviso "Windows protegió tu PC" la primera vez, porque la aplicación no está firmada. Pulsa **Más información** y después **Ejecutar de todas formas**.

---

## 4. Conexión con el servidor

La aplicación prueba estas dos direcciones, en este orden, y usa la primera que responda:

| Dirección | Cuándo se usa |
|---|---|
| `http://192.168.97.62:2080/` | Desde la red de la empresa |
| `http://100.74.200.53:2080/` | Desde fuera, por la VPN (Tailscale) |

Para comprobar que el servidor responde, abre en el navegador:

```
http://192.168.97.62:2080/health
```

Tiene que salir algo como `{"status":"ok", ...}`.

---

## 5. Problemas frecuentes

| Lo que pasa | Causa probable | Qué hacer |
|---|---|---|
| Sale **"Sin conexión con la API"** | El servidor está apagado o el equipo no llega a él | Comprueba `http://192.168.97.62:2080/health` en el navegador. Si no responde, avisa al responsable del servidor (apartado 7). Si responde por la VPN pero no por la red local, revisa que el equipo esté en la red de la empresa |
| Sale **"No está configurada la variable de entorno API_TOKEN"** | Falta el paso 3.3 | Haz el paso 3.3 y vuelve a entrar en Windows |
| Al guardar sale un error **401 o 403** | El token no es el correcto | Vuelve a poner el token del paso 3.3 (puede que haya cambiado) |
| Al guardar sale un error **503** | El servidor no tiene configurado su token | Avisa al responsable del servidor |
| Al abrir sale **"No se ha podido apuntar la actividad en el registro"** | Falta Java o es anterior a la 17, o la carpeta `lib` no está al lado del `.exe` | Haz el paso 3.2 y comprueba que existe `lib\logger.jar`. Mientras tanto la aplicación funciona, pero no apunta nada |
| Las ventanas se ven cortadas | La pantalla es pequeña para el escalado de Windows que tiene puesto (apartado 2) | Maximiza la ventana o baja el escalado en Configuración → Pantalla |
| Un dato no aparece después de guardarlo | La lista no se ha vuelto a pedir al servidor | Pulsa **Recargar** en esa pantalla |

---

## 6. Registro de actividad

La aplicación apunta lo que se hace en un fichero de texto, con el programa `lib\logger.jar`. Las líneas anteriores no se borran: cada vez se añaden al final. Si la carpeta o el fichero no existen, se crean solos.

El fichero está en:

```
C:\Users\<usuario>\Documents\logs\actividad.log
```

Para usar otro fichero (por ejemplo, para pruebas), se puede poner su ruta completa en la variable de entorno `ACTIVIDAD_LOG`.

Cada línea lleva la fecha y hora, el módulo, el número del registro, la operación y el resultado (`OK` o `Rechazado (código)`). Se apunta al abrir y cerrar la aplicación y en cada alta, modificación, borrado, confirmación o cancelación, siempre después de que conteste el servidor. Desde la aplicación se consulta en **Registro de actividad** (manual de usuario, apartado 10).

`logger.jar` también se puede usar a mano desde PowerShell:

```powershell
java -jar lib\logger.jar consultar 20
java -jar lib\logger.jar registrar Clientes 3 "Modificar cliente" OK
```

El código fuente está en la carpeta `logger` del repositorio, junto con los pasos para compilarlo.

---

## 7. El servidor de la API

Esto solo lo necesita quien mantiene el servidor. Todos los detalles (rutas, códigos de error, cómo se guardan los datos) están en el README del repositorio de la API.

| Qué | Dónde |
|---|---|
| Servidor | `sysadmin@192.168.97.62` (Ubuntu) |
| Programa | `/opt/api-rest/api.js` (Node.js), ejecutado por el usuario `www-data` |
| Datos | `/opt/api-rest/data/*.json` |
| Configuración | `/etc/api-rest.env` (puerto, dirección y huella del token) |
| Servicio | `api-rest` (systemd): arranca solo al encender el servidor |
| Vigilancia | `/usr/local/bin/watchdog.sh`, cada 2 minutos: si la API no responde, la reinicia |

Comandos útiles en el servidor:

```bash
systemctl status api-rest --no-pager    # ver si está funcionando
sudo systemctl restart api-rest         # reiniciarla
journalctl -u api-rest -n 50 --no-pager # ver los últimos mensajes
```

Copias de seguridad: cada día a las 02:00, `backup-api.sh` (lanzado por cron como root) comprime los datos de `/opt/api-rest/data` en un `.tar.gz` con la fecha en el nombre y lo guarda en `/var/backups/api-rest` (carpeta con permisos 700). Las copias de más de 7 días se borran solas. Para recuperar los datos, se descomprime la copia en una carpeta aparte, se compara con `diff -qr` y se copian los ficheros a `/opt/api-rest/data` con la API parada.

---

## 8. Generar la carpeta de instalación desde el código

Esto es para quien tenga el código fuente y quiera generar otra vez la carpeta `GrupoRojo_ERP` (por ejemplo, después de un cambio).

Hace falta el SDK de .NET 10. En la carpeta del proyecto:

```powershell
dotnet publish GrupoRojo_Reto2.vbproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish\GrupoRojo_ERP
```

- `--self-contained true`: mete .NET dentro, por eso los equipos no necesitan instalarlo.
- `-p:PublishSingleFile=true`: deja toda la aplicación en un solo `.exe`.
- `-p:IncludeNativeLibrariesForSelfExtract=true`: mete también dentro del `.exe` las librerías nativas (las de WebView2), así que no hace falta copiarlas aparte.

El resultado queda en `publish\GrupoRojo_ERP` (la carpeta `publish` no se sube a GitHub). Los ficheros `GrupoRojo_Reto2.pdb` y `Microsoft.Web.WebView2.*.xml` que aparecen también solo sirven para depurar y programar, así que no hace falta copiarlos a los equipos. Lo que se entrega son los tres ficheros del apartado 1.
