Imports System.Text.Json.Serialization

Public Class Oportunidad
    Public Property Id As Integer
    Public Property Asunto As String
    Public Property IdCliente As Integer
    ' Puede venir vacío (null) de la API si la oportunidad se creó sin responsable
    Public Property IdResponsable As Integer?
    Public Property Etapa As String
    ' Dinero que se espera ganar, en euros. Nothing si no se ha indicado
    Public Property IngresoPrevisto As Decimal?
    Public Property FechaIngresoEstimada As Date?
    Public Property FechaCierreEstimada As Date?
    Public Property MotivoPerdida As String

    ' No viene de la API: lo rellenamos con el nombre del cliente para mostrarlo en la tabla
    <JsonIgnore>
    Public Property NombreCliente As String

    ' Tampoco viene de la API: el nombre sale de la lista fija de responsables
    <JsonIgnore>
    Public ReadOnly Property NombreResponsable As String
        Get
            Return Responsable.NombreDe(IdResponsable)
        End Get
    End Property
End Class