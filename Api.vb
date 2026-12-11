Imports System.Net.Http
Imports System.Net.Http.Json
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
        For Each url As String In candidatos
            Dim api As New HttpClient With {
                .BaseAddress = New Uri(url)
            }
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
End Module
