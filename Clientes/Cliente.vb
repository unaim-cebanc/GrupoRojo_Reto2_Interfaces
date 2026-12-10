Imports System.Text.Json.Serialization
Public Class Direccion
    Public Property Calle As String

    <JsonPropertyName("codigo_postal")>
    Public Property CodigoPostal As String

    <JsonPropertyName("ciudad_provincia")>
    Public Property CiudadProvincia As String
End Class
Public Class Cliente
    Public Property Id As Integer
    Public Property Nombre As String
    Public Property Contacto As String
    Public Property Correo As String
    Public Property Telefono As String
    Public Property Direccion As New Direccion()
End Class
