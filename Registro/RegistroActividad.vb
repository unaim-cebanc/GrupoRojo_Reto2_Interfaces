Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports System.Threading

' Registro de actividad. La aplicación no escribe ni lee actividad.log por su cuenta:
' se lo pide al programa Java lib\logger.jar, que es el que gestiona el fichero
Public Module RegistroActividad

    ' Mismo fichero que usa logger.jar (Documents\logs\actividad.log, o el de ACTIVIDAD_LOG si está puesta)
    Public ReadOnly Property RutaFichero As String
        Get
            Dim otraRuta As String = Environment.GetEnvironmentVariable("ACTIVIDAD_LOG")
            If Not String.IsNullOrWhiteSpace(otraRuta) Then Return Path.GetFullPath(otraRuta.Trim())
            Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                                "Documents", "logs", "actividad.log")
        End Get
    End Property

    Private ReadOnly RutaJar As String = Path.Combine(AppContext.BaseDirectory, "lib", "logger.jar")

    ' Si apuntar una operación falla se avisa una sola vez, para no molestar en cada guardado
    Private avisado As Boolean

    ' Resultado de una ejecución de logger.jar
    Private Class Ejecucion
        Public Property Codigo As Integer
        Public Property Salida As String
        Public Property Errores As String
    End Class

    ' Apunta una operación en actividad.log. Si no se puede, la operación ya está hecha en el servidor,
    ' así que no se para nada: se avisa una vez y el detalle queda en la salida de depuración
    Public Async Function RegistrarAsync(modulo As String, identificador As String,
                                         operacion As String, resultado As String) As Task
        Await ApuntarAsync({"registrar", modulo, If(String.IsNullOrWhiteSpace(identificador), "-", identificador),
                            operacion, resultado})
    End Function

    ' Inicio (True) o cierre (False) de la aplicación, como lo hacía el logger desde el principio
    Public Async Function RegistrarAplicacionAsync(inicio As Boolean) As Task
        Await ApuntarAsync({inicio.ToString().ToLower()})
    End Function

    Private Async Function ApuntarAsync(argumentos As String()) As Task
        Try
            Dim ejecucion As Ejecucion = Await EjecutarJarAsync(argumentos)
            If ejecucion.Codigo <> 0 Then Throw New IOException(ExplicarError(ejecucion))
        Catch ex As Exception
            Debug.WriteLine($"No se ha podido escribir en el registro de actividad: {ex.Message}")
            If Not avisado Then
                avisado = True
                MessageBox.Show("No se ha podido apuntar la actividad en el registro (actividad.log). " &
                                "La aplicación sigue funcionando con normalidad." &
                                $"{Environment.NewLine}{Environment.NewLine}{ex.Message}",
                                "Registro de actividad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Try
    End Function

    ' Pide a logger.jar las últimas entradas. Si el fichero no existe todavía, devuelve una lista vacía
    Public Async Function ConsultarAsync(cantidad As Integer) As Task(Of List(Of EntradaActividad))
        Dim ejecucion As Ejecucion = Await EjecutarJarAsync({"consultar", cantidad.ToString()})
        If ejecucion.Codigo <> 0 Then Throw New IOException(ExplicarError(ejecucion))

        Dim entradas As New List(Of EntradaActividad)
        For Each linea As String In ejecucion.Salida.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
            entradas.Add(EntradaActividad.Leer(linea))
        Next
        Return entradas
    End Function

    Private Async Function EjecutarJarAsync(argumentos As String()) As Task(Of Ejecucion)
        If Not File.Exists(RutaJar) Then
            Throw New FileNotFoundException($"No se encuentra el programa del registro ({RutaJar}). " &
                                            "Vuelve a copiar la carpeta lib junto a la aplicación.")
        End If

        Dim psi As New ProcessStartInfo("java") With {
            .UseShellExecute = False,
            .CreateNoWindow = True,
            .RedirectStandardOutput = True,
            .RedirectStandardError = True,
            .StandardOutputEncoding = Encoding.UTF8,
            .StandardErrorEncoding = Encoding.UTF8
        }
        psi.ArgumentList.Add("-jar")
        psi.ArgumentList.Add(RutaJar)
        For Each argumento As String In argumentos
            psi.ArgumentList.Add(argumento)
        Next

        Dim proceso As Process
        Try
            proceso = Process.Start(psi)
        Catch ex As Win32Exception
            Throw New InvalidOperationException("No se ha encontrado Java en este equipo. " &
                                                "Instala Java 17 o una versión posterior y vuelve a abrir la aplicación.", ex)
        End Try

        Using proceso
            ' Las dos salidas se leen a la vez; si no, el proceso se puede quedar esperando a que alguien lea
            Dim lecturaSalida As Task(Of String) = proceso.StandardOutput.ReadToEndAsync()
            Dim lecturaErrores As Task(Of String) = proceso.StandardError.ReadToEndAsync()
            Using cts As New CancellationTokenSource(TimeSpan.FromSeconds(15))
                Try
                    Await proceso.WaitForExitAsync(cts.Token)
                Catch ex As OperationCanceledException
                    proceso.Kill(True)
                    Throw New TimeoutException("El programa del registro de actividad no ha respondido.")
                End Try
            End Using
            Return New Ejecucion With {
                .Codigo = proceso.ExitCode,
                .Salida = Await lecturaSalida,
                .Errores = Await lecturaErrores
            }
        End Using
    End Function

    Private Function ExplicarError(ejecucion As Ejecucion) As String
        Dim errores As String = ejecucion.Errores.Trim()
        ' Java instalado, pero más antiguo que la versión con la que está compilado logger.jar
        If errores.Contains("UnsupportedClassVersionError") Then
            Return "La versión de Java instalada es demasiado antigua. Hace falta Java 17 o una versión posterior."
        End If
        If errores = "" Then Return $"El programa del registro ha terminado con el código {ejecucion.Codigo}."
        Return errores
    End Function
End Module

' Una línea de actividad.log: fecha y hora | módulo | identificador | operación | resultado
Public Class EntradaActividad
    Public Property FechaHora As Date?
    Public Property Modulo As String
    Public Property Identificador As String
    Public Property Operacion As String
    Public Property Resultado As String

    Public ReadOnly Property Correcta As Boolean
        Get
            Return Resultado = "OK"
        End Get
    End Property

    Public Shared Function Leer(linea As String) As EntradaActividad
        Dim campos As String() = linea.Split(" | ")
        If campos.Length < 5 Then
            ' Línea que no tiene el formato esperado: se enseña entera para no perderla
            Return New EntradaActividad With {.Modulo = "-", .Identificador = "-", .Operacion = linea.Trim(), .Resultado = "-"}
        End If

        Dim fecha As Date
        Dim tieneFecha As Boolean = Date.TryParseExact(campos(0).Trim(), "yyyy-MM-dd HH:mm:ss",
                                                       Globalization.CultureInfo.InvariantCulture,
                                                       Globalization.DateTimeStyles.None, fecha)
        Return New EntradaActividad With {
            .FechaHora = If(tieneFecha, fecha, CType(Nothing, Date?)),
            .Modulo = campos(1).Trim(),
            .Identificador = campos(2).Trim(),
            .Operacion = campos(3).Trim(),
            .Resultado = String.Join(" | ", campos.Skip(4)).Trim()
        }
    End Function
End Class
