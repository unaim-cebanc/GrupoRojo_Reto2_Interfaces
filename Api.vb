Imports System.Net.Http
Imports System.Net.Http.Json
Imports System.Text.Json

Public Module Api
    Private ReadOnly api As New HttpClient With {
        .BaseAddress = New Uri("http://100.74.200.53:2080/"),
        .Timeout = TimeSpan.FromSeconds(5)
    }
    Private Const Clientes As String = "clientes"

    Public Async Function ConsultarClientesAsync() As Task(Of List(Of Cliente))
        Using respuesta As HttpResponseMessage = Await api.GetAsync(Clientes)
            respuesta.EnsureSuccessStatusCode()
            Dim filas As List(Of Cliente) = Await respuesta.Content.ReadFromJsonAsync(Of List(Of Cliente))()
            If filas Is Nothing Then Throw New JsonException("Se esperaba un JSON")
            Return filas
        End Using
    End Function
End Module
