package com.example;

import com.example.service.FileManager;

import java.io.FileDescriptor;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.PrintStream;
import java.nio.charset.CharacterCodingException;
import java.nio.charset.StandardCharsets;
import java.nio.file.AccessDeniedException;
import java.nio.file.FileSystemException;

/**
 * Registro de actividad de la aplicación del Grupo Rojo.
 *
 * Uso:
 *   java -jar logger.jar true | false
 *       Apunta que se ha abierto (true) o cerrado (false) la aplicación.
 *   java -jar logger.jar registrar módulo identificador operación resultado
 *       Añade una entrada a actividad.log.
 *   java -jar logger.jar consultar [cantidad]
 *       Escribe por la salida estándar las últimas entradas (50 si no se indica la cantidad).
 *
 * Códigos de salida: 0 si todo ha ido bien, 1 si no se ha podido leer o escribir el fichero
 * y 2 si los argumentos no son correctos. Los mensajes de error salen por la salida de errores.
 */
public class Main {

    static final int CORRECTO = 0;
    static final int ERROR_FICHERO = 1;
    static final int ERROR_ARGUMENTOS = 2;

    static final int CANTIDAD_POR_DEFECTO = 50;

    public static void main(String[] args) {
        // La aplicación lee la salida en UTF-8. En Windows la consola usa otra codificación y se perderían las tildes
        PrintStream salida = new PrintStream(new FileOutputStream(FileDescriptor.out), true, StandardCharsets.UTF_8);
        PrintStream errores = new PrintStream(new FileOutputStream(FileDescriptor.err), true, StandardCharsets.UTF_8);

        System.exit(ejecutar(args, new FileManager(FileManager.rutaPorDefecto()), salida, errores));
    }

    static int ejecutar(String[] args, FileManager fichero, PrintStream salida, PrintStream errores) {
        if (args.length == 0) {
            errores.println("Falta la operación.");
            mostrarUso(errores);
            return ERROR_ARGUMENTOS;
        }

        try {
            switch (args[0].toLowerCase()) {
                case "true":
                    fichero.registrar("Aplicación", "-", "Inicio de la aplicación", "OK");
                    return CORRECTO;

                case "false":
                    fichero.registrar("Aplicación", "-", "Cierre de la aplicación", "OK");
                    return CORRECTO;

                case "registrar":
                    if (args.length != 5) {
                        errores.println("Para registrar hacen falta cuatro datos: módulo, identificador, operación y resultado.");
                        mostrarUso(errores);
                        return ERROR_ARGUMENTOS;
                    }
                    fichero.registrar(args[1], args[2], args[3], args[4]);
                    return CORRECTO;

                case "consultar":
                    int cantidad = CANTIDAD_POR_DEFECTO;
                    if (args.length > 1) {
                        try {
                            cantidad = Integer.parseInt(args[1].trim());
                        } catch (NumberFormatException e) {
                            cantidad = 0;
                        }
                        if (cantidad < 1) {
                            errores.println("La cantidad de entradas tiene que ser un número mayor que 0.");
                            return ERROR_ARGUMENTOS;
                        }
                    }
                    for (String entrada : fichero.consultar(cantidad)) {
                        salida.println(entrada);
                    }
                    return CORRECTO;

                default:
                    errores.println("Operación desconocida: " + args[0]);
                    mostrarUso(errores);
                    return ERROR_ARGUMENTOS;
            }
        } catch (IOException e) {
            errores.println("No se ha podido usar el fichero " + fichero.getRuta().toAbsolutePath() + ": " + explicar(e));
            return ERROR_FICHERO;
        }
    }

    /** Traduce los errores más habituales a un mensaje que se entienda en la aplicación. */
    static String explicar(IOException e) {
        if (e instanceof AccessDeniedException) {
            return "no hay permiso para leerlo o escribirlo (puede que sea de solo lectura o que lo tenga abierto otro programa).";
        }
        if (e instanceof CharacterCodingException) {
            return "el contenido no es texto válido.";
        }
        if (e instanceof FileSystemException && ((FileSystemException) e).getReason() != null) {
            return ((FileSystemException) e).getReason();
        }
        return e.getMessage() != null ? e.getMessage() : e.getClass().getSimpleName();
    }

    static void mostrarUso(PrintStream errores) {
        errores.println("Uso:");
        errores.println("  java -jar logger.jar true | false");
        errores.println("  java -jar logger.jar registrar <módulo> <identificador> <operación> <resultado>");
        errores.println("  java -jar logger.jar consultar [cantidad]");
    }
}
