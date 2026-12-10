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
        For Each url As String In candidatos
            Dim api As New HttpClient With {
                .BaseAddress = New Uri(url),
                .Timeout = TimeSpan.FromSeconds(5)
            }
            Try
                Using respuesta = Await api.GetAsync("health", HttpCompletionOption.ResponseHeadersRead)
                    If respuesta.IsSuccessStatusCode Then Return api
                End Using
            Catch ex As Exception When TypeOf ex Is HttpRequestException

            End Try
            api.Dispose()
        Next
        Throw New HttpRequestException("No se ha podido conectar a ninguna ruta")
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
End Module
