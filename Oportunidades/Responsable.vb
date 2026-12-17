' Comerciales que pueden llevar una oportunidad. El enunciado dice que los responsables son
' "proporcionados" (no se dan de alta desde la aplicación), por eso la lista es fija.
' Los ids coinciden con el idResponsable que guarda la API en cada oportunidad
Public Class Responsable
    Public Property Id As Integer
    Public Property Nombre As String

    Public Shared ReadOnly Lista As Responsable() = {
        New Responsable With {.Id = 1, .Nombre = "Laura Martín"},
        New Responsable With {.Id = 2, .Nombre = "Iker Etxeberria"},
        New Responsable With {.Id = 3, .Nombre = "Nerea Agirre"},
        New Responsable With {.Id = 4, .Nombre = "Carlos Ruiz"}
    }

    ' Nombre que se enseña en pantalla. Si no tiene responsable se enseña "Sin asignar",
    ' y si el id no está en la lista (datos antiguos) se enseña el número
    Public Shared Function NombreDe(id As Integer?) As String
        If Not id.HasValue OrElse id.Value = 0 Then Return "Sin asignar"
        Return If(Buscar(id)?.Nombre, $"Responsable {id.Value}")
    End Function

    ' El responsable con ese id, o Nothing si no hay o no está en la lista
    Public Shared Function Buscar(id As Integer?) As Responsable
        If Not id.HasValue Then Return Nothing
        Return Lista.FirstOrDefault(Function(r) r.Id = id.Value)
    End Function

    ' El ComboBox enseña lo que devuelve ToString
    Public Overrides Function ToString() As String
        Return Nombre
    End Function
End Class
