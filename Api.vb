Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Net.Http.Json
Imports System.Net.Security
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
            Dim api As New HttpClient With {
                .BaseAddress = New Uri(url)
            }
            If Not String.IsNullOrWhiteSpace(token) Then
                api.DefaultRequestHeaders.Authorization = New AuthenticationHeaderValue("Bearer", token.Trim())
            End If
            Try
                Using cts As New CancellationTokenSource(TimeSpan.FromSeconds(10))
                    Using respuesta = Await api.GetAsync("health", HttpCompletionOption.ResponseHeadersRead, cts.Token)
                        If respuesta.IsSuccessStatusCode Then Return api
                    End Using
                End Using
            Catch ex As Exception When TypeOf ex Is HttpRequestException OrElse
                                       TypeOf ex Is TaskCanceledException
                errores.Add($"{url}: {ex.ToString()}")
            End Try
            api.Dispose()
        Next
        Throw New HttpRequestException("No se ha podido conectar a ninguna ruta" & vbCrLf & String.Join(vbCrLf, errores))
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
            MessageBox.Show("No se pudo conectar con el servidor: " & ex.Message, "Error",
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
            MessageBox.Show("No se pudo conectar con el servidor: " & ex.Message, "Error",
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

    Public Async Function CrearProductoAsync(producto As Producto) As Task(Of Boolean)
        Dim http = Await ConexionApi.ObtenerConexionAsync()

        Dim datos = New With {
            .nombre = producto.Nombre,
            .cantidad = producto.Cantidad,
            .precio = producto.Precio
        }
        Dim json As String = JsonSerializer.Serialize(datos)

        Try
            Using contenido As New StringContent(json, Encoding.UTF8, "application/json")
                Using respuesta As HttpResponseMessage = Await http.PostAsync(Productos, contenido)
                    If respuesta.IsSuccessStatusCode Then
                        MessageBox.Show("El producto se ha creado correctamente", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return True
                    End If
                    Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                    MessageBox.Show($"Error {respuesta.StatusCode} {respuesta.ReasonPhrase}: {Environment.NewLine}{cuerpo}",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Using
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show("No se pudo conectar con el servidor: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Async Function ModificarProductoAsync(producto As Producto) As Task(Of Boolean)
        Dim http = Await ConexionApi.ObtenerConexionAsync()

        Dim datos = New With {
            .id = producto.Id,
            .nombre = producto.Nombre,
            .cantidad = producto.Cantidad,
            .precio = producto.Precio
        }
        Dim json As String = JsonSerializer.Serialize(datos)

        Try
            Using contenido As New StringContent(json, Encoding.UTF8, "application/json")
                Using respuesta As HttpResponseMessage = Await http.PutAsync(Productos & producto.Id.ToString(), contenido)
                    If respuesta.IsSuccessStatusCode Then
                        MessageBox.Show("El producto se ha modificado correctamente", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return True
                    End If
                    Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                    MessageBox.Show($"Error {respuesta.StatusCode} {respuesta.ReasonPhrase}: {Environment.NewLine}{cuerpo}",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Using
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show("No se pudo conectar con el servidor: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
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


    ' Si la oportunidad no tiene Id (0) se da de alta con POST; si lo tiene, se modifica con PUT
    Public Async Function GuardarOportunidadAsync(oportunidad As Oportunidad) As Task(Of Boolean)
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Dim esNueva As Boolean = oportunidad.Id = 0

        Dim datos As New Dictionary(Of String, Object) From {
            {"asunto", oportunidad.Asunto},
            {"idCliente", oportunidad.IdCliente},
            {"idResponsable", oportunidad.IdResponsable},
            {"etapa", oportunidad.Etapa},
            {"fechaIngresoEstimada", FechaApi(oportunidad.FechaIngresoEstimada)},
            {"fechaCierreEstimada", FechaApi(oportunidad.FechaCierreEstimada)},
            {"motivoPerdida", oportunidad.MotivoPerdida}
        }
        If Not esNueva Then datos("id") = oportunidad.Id
        Dim json As String = JsonSerializer.Serialize(datos)

        Try
            Using contenido As New StringContent(json, Encoding.UTF8, "application/json")
                Using respuesta As HttpResponseMessage = Await If(esNueva,
                        http.PostAsync(Oportunidades, contenido),
                        http.PutAsync(Oportunidades & oportunidad.Id.ToString(), contenido))
                    If respuesta.IsSuccessStatusCode Then
                        MessageBox.Show($"La oportunidad se ha {If(esNueva, "creado", "modificado")} correctamente", "OK",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return True
                    End If
                    Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                    MessageBox.Show($"Error {respuesta.StatusCode} {respuesta.ReasonPhrase}: {Environment.NewLine}{cuerpo}",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Using
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show("No se pudo conectar con el servidor: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Private Function FechaApi(fecha As Date?) As String
        If fecha.HasValue Then Return fecha.Value.ToString("yyyy-MM-dd")
        Return Nothing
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
                    If respuesta.IsSuccessStatusCode Then
                        MessageBox.Show("El pedido se ha creado correctamente", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return True
                    End If
                    Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                    MessageBox.Show($"Error {respuesta.StatusCode} {respuesta.ReasonPhrase}: {Environment.NewLine}{cuerpo}",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Using
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show("No se pudo conectar con el servidor: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function
    Public Async Function EliminarPedidoAsync(id As Integer) As Task(Of Boolean)
        Dim http = Await ConexionApi.ObtenerConexionAsync()
        Try
            Using respuesta As HttpResponseMessage = Await http.DeleteAsync(Pedidos & id.ToString())
                If respuesta.IsSuccessStatusCode Then Return True
                Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                MessageBox.Show($"Error {respuesta.StatusCode} {respuesta.ReasonPhrase}: {Environment.NewLine}{cuerpo}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Using
        Catch ex As TaskCanceledException
            MessageBox.Show("La petición ha superado el tiempo de espera.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As HttpRequestException
            MessageBox.Show("No se pudo conectar con el servidor: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function


End Module
