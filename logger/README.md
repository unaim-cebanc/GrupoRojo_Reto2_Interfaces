# logger.jar · Registro de actividad

Programa Java que usa la aplicación para apuntar lo que se hace en ella y para leerlo después. Escribe en un fichero de texto:

```
C:\Users\<usuario>\Documents\logs\actividad.log
```

Si existe la variable de entorno `ACTIVIDAD_LOG`, usa la ruta que tenga en lugar de esa. Si la carpeta o el fichero no existen, los crea. Las líneas que ya hay no se tocan: cada entrada nueva se añade al final.

Cada línea tiene cinco campos separados por ` | `:

```
2026-12-18 16:29:03 | Clientes | 2 | Modificar cliente | OK
```

Fecha y hora, módulo, identificador, operación y resultado. Si algún texto trae una barra `|` se cambia por `/`, y los saltos de línea por espacios, para que cada entrada sea siempre una sola línea.

## Uso

```powershell
java -jar logger.jar true
java -jar logger.jar false
java -jar logger.jar registrar <módulo> <identificador> <operación> <resultado>
java -jar logger.jar consultar [cantidad]
```

- `true` / `false`: apunta que la aplicación se ha abierto o se ha cerrado.
- `registrar`: añade una entrada.
- `consultar`: escribe por pantalla las últimas entradas (50 si no se dice cuántas). Si el fichero todavía no existe no escribe nada.

Códigos de salida: `0` si todo ha ido bien, `1` si no se ha podido leer o escribir el fichero (con el motivo en la salida de error) y `2` si los argumentos no son correctos.

## Código

- `src/main/java/com/example/Main.java`: lee los argumentos y decide qué hacer.
- `src/main/java/com/example/service/FileManager.java`: escribe y lee el fichero.

## Compilar

Con Maven:

```powershell
mvn package
```

Deja el jar en `target\logger.jar`.

Sin Maven, solo con el JDK (desde la carpeta `logger`):

```powershell
javac -encoding UTF-8 --release 17 -d clases src\main\java\com\example\Main.java src\main\java\com\example\service\FileManager.java
jar --create --file logger.jar --main-class com.example.Main -C clases .
```

Después hay que copiar `logger.jar` a la carpeta `lib` del proyecto de Visual Basic, que es la que se copia junto al `.exe`.

Se compila para Java 17, así que funciona con Java 17 o cualquier versión posterior.
