Imports System.Text.Json.Serialization

Public Class Pedido
    Public Property Id As Integer
    Public Property IdCliente As Integer
    Public Property IdOportunidad As Integer?
    Public Property Fecha As Date?
    Public Property Estado As String
    Public Property FechaValidez As Date?

    ' No viene de la API: se rellena con el nombre del cliente para mostrarlo en la tabla
    <JsonIgnore>
    Public Property NombreCliente As String
End Class
