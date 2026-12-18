package com.example.service;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.nio.file.StandardOpenOption;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.stream.Collectors;

/**
 * Lee y escribe el fichero actividad.log.
 *
 * Cada línea es una entrada con cinco campos separados por " | ":
 * fecha y hora, módulo, identificador, operación y resultado.
 */
public class FileManager {

    public static final String SEPARADOR = " | ";

    private static final DateTimeFormatter FORMATO_FECHA = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    private final Path ruta;

    public FileManager(Path ruta) {
        this.ruta = ruta;
    }

    /**
     * Fichero que se usa si no se indica otro: Documents\logs\actividad.log dentro de la carpeta del usuario.
     * Para las pruebas se puede cambiar con la variable de entorno ACTIVIDAD_LOG.
     */
    public static Path rutaPorDefecto() {
        String otraRuta = System.getenv("ACTIVIDAD_LOG");
        if (otraRuta != null && !otraRuta.isBlank()) {
            return Paths.get(otraRuta.trim());
        }
        return Paths.get(System.getProperty("user.home"), "Documents", "logs", "actividad.log");
    }

    public Path getRuta() {
        return ruta;
    }

    /**
     * Añade una entrada al final del fichero. Lo que ya había se conserva.
     * Si no existen la carpeta o el fichero, se crean.
     */
    public void registrar(String modulo, String identificador, String operacion, String resultado) throws IOException {
        Path carpeta = ruta.toAbsolutePath().getParent();
        if (carpeta != null) {
            Files.createDirectories(carpeta);
        }

        String linea = String.join(SEPARADOR,
                LocalDateTime.now().format(FORMATO_FECHA),
                limpiar(modulo),
                limpiar(identificador),
                limpiar(operacion),
                limpiar(resultado)) + System.lineSeparator();

        // CREATE crea el fichero la primera vez; APPEND escribe al final sin borrar las entradas anteriores
        Files.writeString(ruta, linea, StandardCharsets.UTF_8,
                StandardOpenOption.CREATE, StandardOpenOption.WRITE, StandardOpenOption.APPEND);
    }

    /**
     * Devuelve las últimas entradas del fichero, de la más antigua a la más reciente.
     * Si el fichero todavía no existe no es un error: simplemente no hay actividad.
     */
    public List<String> consultar(int cantidad) throws IOException {
        if (!Files.exists(ruta)) {
            return List.of();
        }

        List<String> entradas = Files.readAllLines(ruta, StandardCharsets.UTF_8).stream()
                .filter(linea -> !linea.isBlank())
                .collect(Collectors.toList());

        int desde = Math.max(0, entradas.size() - cantidad);
        return entradas.subList(desde, entradas.size());
    }

    /**
     * Cada entrada tiene que ocupar una sola línea y el separador no puede aparecer dentro de un campo,
     * si no, al leer el fichero no se sabría dónde empieza cada dato.
     */
    static String limpiar(String texto) {
        if (texto == null || texto.isBlank()) {
            return "-";
        }
        return texto.replace("|", "/")
                .replace("\r", " ")
                .replace("\n", " ")
                .trim();
    }
}
