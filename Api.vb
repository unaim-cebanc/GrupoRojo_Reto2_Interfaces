Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Net.Http.Json
Imports System.Text
Imports System.Text.Json
Imports System.Threading

Public Module ConexionApi
    Private ReadOnly candidatos As String() = {
        "http://192.168.97.62:2080/",
        "http://100.74.200.53:2080/"
    }
    Private _http As HttpClient
    Private ReadOnly _bloqueo As New SemaphoreSlim(1, 1)

    ' Texto que ve el usuario siempre que no se llega al servidor, pase en la pantalla que pase
    Public Const MensajeSinConexion As String =
        "No se ha podido conectar con el servidor." & vbCrLf & vbCrLf &
        "Comprueba que el equipo tiene conexión a la red y vuelve a intentarlo. " &
        "Si sigue sin funcionar, avisa al responsable del servidor."

    ' Cambia los errores de red (servidor apagado, cable quitado, sin wifi...) por el aviso de arriba.
    ' Así todas las pantallas dan el mismo mensaje aunque la conexión se pierda con la aplicación abierta.
    Private Class ManejadorSinConexion
        Inherits DelegatingHandler

        Public Sub New()
            MyBase.New(New HttpClientHandler())
        End Sub

        ' No se usa Try/Await a propósito: aquí no se lanza ninguna excepción, solo se pasa el resultado.
        ' Si se lanzara, Visual Studio pararía la depuración cada vez que el servidor no responde
        Protected Overrides Function SendAsync(peticion As HttpRequestMessage,
                                               cancelacion As CancellationToken) As Task(Of HttpResponseMessage)
            Dim resultado As New TaskCompletionSource(Of HttpResponseMessage)()
            MyBase.SendAsync(peticion, cancelacion).ContinueWith(
                Sub(envio)
                    If envio.IsCanceled Then
                        ' Se ha acabado el tiempo de espera: lo trata quien hizo la petición
                        resultado.SetCanceled(cancelacion)
                    ElseIf envio.IsFaulted Then
                        Dim fallo As Exception = envio.Exception.InnerException
                        If TypeOf fallo Is HttpRequestException Then
                            Debug.WriteLine($"Sin conexión con la API ({peticion.RequestUri}): {fallo.Message}")
                            resultado.SetException(New HttpRequestException(MensajeSinConexion, fallo))
                        Else
                            resultado.SetException(envio.Exception.InnerExceptions)
                        End If
                    Else
                        resultado.SetResult(envio.Result)
                    End If
                End Sub, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default)
            Return resultado.Task
        End Function
    End Class

    Public Async Function ObtenerConexionAsync() As Task(Of HttpClient)
        If _http IsNot Nothing Then Return _http
        Await _bloqueo.WaitAsync()
        Try
            If _http Is Nothing Then
                _http = Await CrearConexionAsync()
            End If
            Return _http
        Finally
            _bloqueo.Release()
        End Try
    End Function

    ' Comprueba que el servidor sigue respondiendo (por ejemplo, antes de abrir un módulo).
    ' Si no responde, se olvida la conexión para que el siguiente intento vuelva a buscar el servidor.
    Public Async Function ComprobarServidorAsync() As Task
        Dim http As HttpClient = Await ObtenerConexionAsync()
        Try
            Using cts As New CancellationTokenSource(TimeSpan.FromSeconds(5))
                Using respuesta = Await http.GetAsync("health", HttpCompletionOption.ResponseHeadersRead, cts.Token)
                    If respuesta.IsSuccessStatusCode Then Return
                End Using
            End Using
        Catch ex As Exception When TypeOf ex Is HttpRequestException OrElse
                                   TypeOf ex Is TaskCanceledException
        End Try
        _http = Nothing
        Throw New HttpRequestException(MensajeSinConexion)
    End Function

    Public Async Function CrearConexionAsync() As Task(Of HttpClient)
        Dim errores As New List(Of String)

        ' El token se lee de la variable de entorno API_TOKEN, nunca se escribe en el código
        Dim token As String = Environment.GetEnvironmentVariable("API_TOKEN")
        If String.IsNullOrWhiteSpace(token) Then
            MessageBox.Show("No está configurada la variable de entorno API_TOKEN." & vbCrLf &
                            "Podrás consultar los datos, pero el servidor rechazará las altas, modificaciones y borrados.",
                            "Falta el token de la API", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        For Each url As String In candidatos
            Dim api As New HttpClient(New ManejadorSinConexion()) With {
                .BaseAddress = New Uri(url)
            }
            If Not String.IsNullOrWhiteSpace(token) Then
                api.DefaultRequestHeaders.Authorization = New AuthenticationHeaderValue("Bearer", token.Trim())
            End If
            Try
                ' En la red local el servidor responde enseguida: con 5 segundos basta y no se hace esperar al usuario
                Using cts As New CancellationTokenSource(TimeSpan.FromSeconds(5))
                    Using respuesta = Await api.GetAsync("health", HttpCompletionOption.ResponseHeadersRead, cts.Token)
                        If respuesta.IsSuccessStatusCode Then Return api
                    End Using
                End Using
            Catch ex As Exception When TypeOf ex Is HttpRequestException OrElse
                                       TypeOf ex Is TaskCanceledException
                errores.Add($"{url}: {If(ex.InnerException, ex).Message}")
            End Try
            api.Dispose()
        Next
        ' Al usuario se le explica qué pasa y qué hacer; el detalle técnico queda en la salida de depuración
        Debug.WriteLine("Sin conexión con la API:" & vbCrLf & String.Join(vbCrLf, errores))
        Throw New HttpRequestException(MensajeSinConexion)
    End Function
End Module

Public Module Api
    Private Const Clientes As String = "clientes/"

    Public Async Function ConsultarClientesAsync() As Task(Of List(Of Cliente))
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim resupesta = Await http.GetAsync(Clientes)
        resupesta.EnsureSuccessStatusCode()
        Return Await resupesta.Content.ReadFromJsonAsync(Of List(Of Cliente))()
    End Function

    Public Async Function ConsultarClientePorId(id As Integer) As Task(Of Cliente)
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim respuesta = Await http.GetAsync(Clientes & id.ToString())
        respuesta.EnsureSuccessStatusCode()
        Return Await respuesta.Content.ReadFromJsonAsync(Of Cliente)
    End Function

    Public Async Function CrearClienteAsync(cliente As Cliente) As Task
        Dim http = Await ConexionApi.ObtenerConexionAsync()

        Dim datos = New With {
            .nombre = cliente.Nombre,
            .contacto = cliente.Contacto,
            .correo = cliente.Correo,
            .telefono = cliente.Telefono,
            .direccion = New With {
                .calle = cliente.Direccion.Calle,
                .codigo_postal = cliente.Direccion.CodigoPostal,
                .ciudad_provincia = cliente.Direccion.CiudadProvincia
            }
        }
        Dim json As String = JsonSerializer.Serialize(datos)

        Try
            Using contenido As New StringContent(json, Encoding.UTF8, "application/json")
                Using respuesta As HttpResponseMessage = Await http.PostAsync(Clientes, contenido)
                    Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                    Await RegistroActividad.RegistrarAsync("Clientes", IdDe(cuerpo), "Crear cliente", Resultado(respuesta))
                    If respuesta.IsSuccessStatusCode Then
                        MessageBox.Show("El cliente se ha creado correctamente", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show($"Error {respuesta.StatusCode} {respuesta.ReasonPhrase}: {Environment.NewLine}{cuerpo}",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Async Function ModifcarClienteAsync(cliente As Cliente) As Task
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim datos = New With {
            .id = cliente.Id,
            .nombre = cliente.Nombre,
            .contacto = cliente.Contacto,
            .correo = cliente.Correo,
            .telefono = cliente.Telefono,
            .direccion = New With {
                .calle = cliente.Direccion.Calle,
                .codigo_postal = cliente.Direccion.CodigoPostal,
                .ciudad_provincia = cliente.Direccion.CiudadProvincia
            }
        }
        Dim json As String = JsonSerializer.Serialize(datos)

        Try
            Using contenido As New StringContent(json, Encoding.UTF8, "application/json")
                Using res As HttpResponseMessage = Await http.PutAsync(Clientes & datos.id, contenido)
                    Dim cuerpo As String = Await res.Content.ReadAsStringAsync()
                    Await RegistroActividad.RegistrarAsync("Clientes", cliente.Id.ToString(), "Modificar cliente", Resultado(res))
                    If res.IsSuccessStatusCode Then
                        MessageBox.Show("El cliente se ha modificado correctamente", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show($"Error {res.StatusCode} {res.ReasonPhrase}: {Environment.NewLine}{cuerpo}",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Const Productos As String = "productos/"

    Public Async Function ConsultarProductosAsync() As Task(Of List(Of Producto))
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim respuesta = Await http.GetAsync(Productos)
        respuesta.EnsureSuccessStatusCode()
        Return Await respuesta.Content.ReadFromJsonAsync(Of List(Of Producto))()
    End Function

    Public Async Function ConsultarProductoPorId(id As Integer) As Task(Of Producto)
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim respuesta = Await http.GetAsync(Productos & id.ToString())
        respuesta.EnsureSuccessStatusCode()
        Return Await respuesta.Content.ReadFromJsonAsync(Of Producto)
    End Function

    Private Const Oportunidades As String = "oportunidades/"

    Public Async Function ConsultarOportunidadesAsync() As Task(Of List(Of Oportunidad))
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim respuesta = Await http.GetAsync(Oportunidades)
        respuesta.EnsureSuccessStatusCode()
        Return Await respuesta.Content.ReadFromJsonAsync(Of List(Of Oportunidad))()
    End Function

    Public Async Function ConsultarOportunidadPorId(id As Integer) As Task(Of Oportunidad)
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim respuesta = Await http.GetAsync(Oportunidades & id.ToString())
        respuesta.EnsureSuccessStatusCode()
        Return Await respuesta.Content.ReadFromJsonAsync(Of Oportunidad)
    End Function
    Public Async Function ConsultarActuacionesPorId(id As Integer) As Task(Of List(Of Actuacion))
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim respuesta = Await http.GetAsync(Oportunidades & id.ToString() & "/actuaciones")
        respuesta.EnsureSuccessStatusCode()
        Return Await respuesta.Content.ReadFromJsonAsync(Of List(Of Actuacion))
    End Function

    Public Async Function RegistrarActuacionAsync(idOportunidad As Integer, tipo As String, descripcion As String) As Task
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim datos = New With {
            .tipo = tipo,
            .fecha = Date.Today.ToString("yyyy-MM-dd"),
            .descripcion = descripcion
        }
        Dim json As String = JsonSerializer.Serialize(datos)
        Using contenido As New StringContent(json, Encoding.UTF8, "application/json")
            Using respuesta As HttpResponseMessage = Await http.PostAsync(Oportunidades & idOportunidad.ToString() & "/actuaciones", contenido)
                Await RegistroActividad.RegistrarAsync("Seguimiento", idOportunidad.ToString(), $"Añadir actuación ({tipo})", Resultado(respuesta))
                If Not respuesta.IsSuccessStatusCode Then
                    Dim mensaje As String = Await LeerErrorAsync(respuesta)
                    Throw New HttpRequestException($"Error {CInt(respuesta.StatusCode)}: {mensaje}")
                End If
            End Using
        End Using
    End Function

    ' Si la oportunidad no tiene Id (0) se da de alta con POST; si lo tiene, se modifica con PUT
    Public Async Function GuardarOportunidadAsync(oportunidad As Oportunidad) As Task(Of Boolean)
        Dim esNueva As Boolean = oportunidad.Id = 0

        Dim datos As New Dictionary(Of String, Object) From {
            {"asunto", oportunidad.Asunto},
            {"idCliente", oportunidad.IdCliente},
            {"idResponsable", oportunidad.IdResponsable},
            {"etapa", oportunidad.Etapa},
            {"ingresoPrevisto", oportunidad.IngresoPrevisto},
            {"fechaIngresoEstimada", FechaApi(oportunidad.FechaIngresoEstimada)},
            {"fechaCierreEstimada", FechaApi(oportunidad.FechaCierreEstimada)},
            {"motivoPerdida", oportunidad.MotivoPerdida}
        }
        If Not esNueva Then datos("id") = oportunidad.Id
        Dim json As String = JsonSerializer.Serialize(datos)

        Try
            ' Dentro del Try: si no hay conexión se avisa en lugar de cerrarse la aplicación
            Dim http = Await ConexionApi.ObtenerConexionAsync()
            Using contenido As New StringContent(json, Encoding.UTF8, "application/json")
                Using respuesta As HttpResponseMessage = Await If(esNueva,
                        http.PostAsync(Oportunidades, contenido),
                        http.PutAsync(Oportunidades & oportunidad.Id.ToString(), contenido))
                    Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                    Await RegistroActividad.RegistrarAsync("Oportunidades",
                                                           If(esNueva, IdDe(cuerpo), oportunidad.Id.ToString()),
                                                           If(esNueva, "Crear oportunidad", $"Modificar oportunidad (etapa {oportunidad.Etapa})"),
                                                           Resultado(respuesta))
                    If respuesta.IsSuccessStatusCode Then
                        MessageBox.Show($"La oportunidad se ha {If(esNueva, "creado", "modificado")} correctamente", "OK",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return True
                    End If
                    MostrarRechazo(respuesta.StatusCode, Await LeerErrorAsync(respuesta), "la oportunidad")
                End Using
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    ' Explica por qué el servidor no ha aceptado un alta o una modificación y qué se puede hacer.
    ' Los datos del formulario no se pierden: la ventana sigue abierta para corregirlos
    Private Sub MostrarRechazo(codigo As Net.HttpStatusCode, mensaje As String, recurso As String)
        Select Case codigo
            Case Net.HttpStatusCode.BadRequest, Net.HttpStatusCode.Conflict
                MessageBox.Show($"{mensaje}{Environment.NewLine}{Environment.NewLine}Corrige ese dato y vuelve a guardar.",
                                $"No se ha podido guardar {recurso}", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Case Net.HttpStatusCode.Unauthorized, Net.HttpStatusCode.Forbidden
                MessageBox.Show("El servidor no ha aceptado el token de acceso (variable API_TOKEN), así que no deja guardar cambios." &
                                $"{Environment.NewLine}Pide el token correcto al responsable del servidor.",
                                "Sin permiso para guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Case Net.HttpStatusCode.NotFound
                If mensaje.StartsWith("El servidor no tiene esta operación") Then
                    MessageBox.Show($"{mensaje}{Environment.NewLine}Lo que has escrito no se ha perdido.",
                                    "Operación no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show($"{mensaje}{Environment.NewLine}Puede que se haya borrado mientras tanto. Recarga la lista.",
                                    "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Case Net.HttpStatusCode.ServiceUnavailable
                MessageBox.Show("El servidor no tiene configurado el token de acceso, así que ahora mismo no acepta cambios. " &
                                $"Se pueden consultar los datos.{Environment.NewLine}Avisa al responsable del servidor. Lo que has escrito no se ha perdido.",
                                "El servidor no acepta cambios", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Case Else
                MessageBox.Show($"Error {CInt(codigo)}: {mensaje}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select
    End Sub

    Private Function FechaApi(fecha As Date?) As String
        If fecha.HasValue Then Return fecha.Value.ToString("yyyy-MM-dd")
        Return Nothing
    End Function

    Public Function EliminarClienteAsync(id As Integer) As Task(Of Boolean)
        Return EliminarAsync(Clientes & id.ToString(), "cliente")
    End Function

    Public Function EliminarOportunidadAsync(id As Integer) As Task(Of Boolean)
        Return EliminarAsync(Oportunidades & id.ToString(), "oportunidad")
    End Function

    ' Borra un recurso de la API. Si tiene datos que dependen de él la API responde 409
    ' y se enseña su mensaje, que dice qué hay que borrar antes
    Private Async Function EliminarAsync(ruta As String, recurso As String) As Task(Of Boolean)
        Try
            Dim http = Await ConexionApi.ObtenerConexionAsync()
            Using respuesta As HttpResponseMessage = Await http.DeleteAsync(ruta)
                Await RegistroActividad.RegistrarAsync(If(recurso = "cliente", "Clientes", "Oportunidades"),
                                                       ruta.Substring(ruta.LastIndexOf("/"c) + 1),
                                                       $"Eliminar {recurso}", Resultado(respuesta))
                If respuesta.IsSuccessStatusCode Then Return True
                Dim mensaje As String = Await LeerErrorAsync(respuesta)
                Select Case respuesta.StatusCode
                    Case Net.HttpStatusCode.Conflict
                        MessageBox.Show(mensaje, $"No se puede eliminar el {recurso}",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Case Net.HttpStatusCode.NotFound
                        MessageBox.Show($"El {recurso} ya no existe. Recarga la lista.", "No encontrado",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Case Else
                        MessageBox.Show($"Error {CInt(respuesta.StatusCode)}: {mensaje}", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Select
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    ' La API devuelve el recurso creado; de ahí sale el id que se apunta en el registro de actividad
    Private Function IdDe(cuerpo As String) As String
        Try
            Using doc As JsonDocument = JsonDocument.Parse(cuerpo)
                Dim id As JsonElement
                If doc.RootElement.ValueKind = JsonValueKind.Object AndAlso doc.RootElement.TryGetProperty("id", id) Then
                    Return id.ToString()
                End If
            End Using
        Catch ex As JsonException
        End Try
        Return "-"
    End Function

    ' Lo que se apunta como resultado: OK, o el código con el que el servidor lo ha rechazado
    Private Function Resultado(respuesta As HttpResponseMessage) As String
        If respuesta.IsSuccessStatusCode Then Return "OK"
        Return $"Rechazado ({CInt(respuesta.StatusCode)})"
    End Function

    ' La API devuelve los errores como {"error": "texto"}; si no viene así se enseña el cuerpo tal cual
    Private Async Function LeerErrorAsync(respuesta As HttpResponseMessage) As Task(Of String)
        Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
        Try
            Using doc As JsonDocument = JsonDocument.Parse(cuerpo)
                Dim errorApi As JsonElement
                If doc.RootElement.TryGetProperty("error", errorApi) Then Return errorApi.GetString()
            End Using
        Catch ex As JsonException
        End Try
        ' Si la ruta no existe en el servidor, Express responde con una página HTML ("Cannot PUT /...").
        ' Eso pasa cuando el servidor tiene una versión antigua de la API
        If cuerpo.TrimStart().StartsWith("<") Then
            Return $"El servidor no tiene esta operación ({respuesta.RequestMessage?.Method} {respuesta.RequestMessage?.RequestUri?.AbsolutePath}). " &
                   "Puede que tenga instalada una versión antigua de la API: avisa al responsable del servidor."
        End If
        Return cuerpo
    End Function

    ' Los pedidos se guardan en la API como presupuestos
    Private Const Pedidos As String = "presupuestos/"

    Public Async Function ConsultarPedidosAsync() As Task(Of List(Of Pedido))
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim respuesta = Await http.GetAsync(Pedidos)
        respuesta.EnsureSuccessStatusCode()
        Return Await respuesta.Content.ReadFromJsonAsync(Of List(Of Pedido))()
    End Function

    Public Async Function ConsultarPedidoPorId(id As Integer) As Task(Of Pedido)
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim respuesta = Await http.GetAsync(Pedidos & id.ToString())
        respuesta.EnsureSuccessStatusCode()
        Return Await respuesta.Content.ReadFromJsonAsync(Of Pedido)
    End Function

    Public Async Function ConsultarLineasPedidoAsync(idPedido As Integer) As Task(Of List(Of LineaPedido))
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim respuesta = Await http.GetAsync("lineaventa?idPresupuesto=" & idPedido.ToString())
        respuesta.EnsureSuccessStatusCode()
        Return Await respuesta.Content.ReadFromJsonAsync(Of List(Of LineaPedido))()
    End Function

    Public Async Function CrearPedidoAsync(pedido As Pedido, lineas As IEnumerable(Of LineaPedido)) As Task(Of Boolean)
        Dim http = Await ConexionApi.ObtenerConexionAsync()

        Dim datos = New With {
            .idCliente = pedido.IdCliente,
            .idOportunidad = pedido.IdOportunidad,
            .fecha = pedido.Fecha.Value.ToString("yyyy-MM-dd"),
            .estado = pedido.Estado,
            .fechaValidez = pedido.FechaValidez.Value.ToString("yyyy-MM-dd"),
            .lineas = lineas.Select(Function(l) New With {
                .idProducto = l.IdProducto,
                .descripcion = l.Descripcion,
                .cantidad = l.Cantidad,
                .precio = l.Precio,
                .iva = l.Iva
            }).ToList()
        }
        Dim json As String = JsonSerializer.Serialize(datos)

        Try
            Using contenido As New StringContent(json, Encoding.UTF8, "application/json")
                Using respuesta As HttpResponseMessage = Await http.PostAsync(Pedidos, contenido)
                    Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                    Await RegistroActividad.RegistrarAsync("Presupuestos", IdDe(cuerpo), "Crear presupuesto", Resultado(respuesta))
                    If respuesta.IsSuccessStatusCode Then
                        MessageBox.Show("El presupuesto se ha creado correctamente", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return True
                    End If
                    MessageBox.Show($"Error {respuesta.StatusCode} {respuesta.ReasonPhrase}: {Environment.NewLine}{cuerpo}",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Using
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    ' PUT /presupuestos/:id para modificar un presupuesto en Borrador
    Public Async Function ModificarPresupuestoAsync(id As Integer,
                                                    pedido As Pedido,
                                                    lineas As IEnumerable(Of LineaPedido)) As Task(Of Boolean)
        Dim http = Await ConexionApi.ObtenerConexionAsync()

        Dim datos = New With {
            .id = id,
            .idCliente = pedido.IdCliente,
            .idOportunidad = pedido.IdOportunidad,
            .fecha = FechaApi(pedido.Fecha),
            .estado = pedido.Estado,
            .fechaValidez = FechaApi(pedido.FechaValidez),
            .lineas = lineas.Select(Function(l) New With {
                .id = l.Id,
                .idProducto = l.IdProducto,
                .descripcion = l.Descripcion,
                .cantidad = l.Cantidad,
                .precio = l.Precio,
                .iva = l.Iva,
                .total = l.Total
            }).ToList()
        }
        Dim json As String = JsonSerializer.Serialize(datos)

        Try
            Using contenido As New StringContent(json, Encoding.UTF8, "application/json")
                Using respuesta As HttpResponseMessage = Await http.PutAsync(Pedidos & id.ToString(), contenido)
                    Await RegistroActividad.RegistrarAsync("Presupuestos", id.ToString(), "Modificar presupuesto", Resultado(respuesta))
                    If respuesta.IsSuccessStatusCode Then
                        MessageBox.Show("El presupuesto se ha modificado correctamente", "OK",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return True
                    End If
                    Dim mensajeError As String = Await LeerErrorAsync(respuesta)
                    MessageBox.Show($"Error {CInt(respuesta.StatusCode)}: {mensajeError}", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Using
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    ' Confirmar presupuesto para que pase a pedido (ajusta la ruta si tu compañero la llamó distinto)
    Public Async Function ConfirmarPresupuestoAsync(id As Integer) As Task(Of Boolean)
        Return Await EjecutarAccionPresupuestoAsync(Pedidos & id.ToString() & "/confirmar",
                                                    "El presupuesto se ha confirmado y pasado a pedido.",
                                                    "Pedidos", "Confirmar pedido", id)
    End Function

    ' Cancelar presupuesto (queda marcado como Cancelado en la API y no se borra)
    Public Async Function CancelarPresupuestoAsync(id As Integer) As Task(Of Boolean)
        Return Await EjecutarAccionPresupuestoAsync(Pedidos & id.ToString() & "/cancelar",
                                                    "El presupuesto se ha marcado como Cancelado.",
                                                    "Presupuestos", "Cancelar presupuesto", id)
    End Function

    Private Async Function EjecutarAccionPresupuestoAsync(ruta As String, mensajeOk As String,
                                                          modulo As String, operacion As String, id As Integer) As Task(Of Boolean)
        Try
            Dim http = Await ConexionApi.ObtenerConexionAsync()
            Using contenido As New StringContent("{}", Encoding.UTF8, "application/json")
                Using respuesta As HttpResponseMessage = Await http.PostAsync(ruta, contenido)
                    Await RegistroActividad.RegistrarAsync(modulo, id.ToString(), operacion, Resultado(respuesta))
                    If respuesta.IsSuccessStatusCode Then
                        MessageBox.Show(mensajeOk, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return True
                    End If
                    Dim mensajeError As String = Await LeerErrorAsync(respuesta)
                    MessageBox.Show($"Error {CInt(respuesta.StatusCode)}: {mensajeError}", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Using
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Async Function EliminarPedidoAsync(id As Integer) As Task(Of Boolean)
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Try
            Using respuesta As HttpResponseMessage = Await http.DeleteAsync(Pedidos & id.ToString())
                Await RegistroActividad.RegistrarAsync("Presupuestos", id.ToString(), "Eliminar presupuesto", Resultado(respuesta))
                If respuesta.IsSuccessStatusCode Then Return True
                Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                MessageBox.Show($"Error {respuesta.StatusCode} {respuesta.ReasonPhrase}: {Environment.NewLine}{cuerpo}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function
End Module