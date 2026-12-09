Public Module ReglasApi
    Public Function ClienteCoincide(cliente As Cliente, id As Integer, nombre As String) As Boolean
        Dim coincideId As Boolean = (id = 0) OrElse cliente.Id = id
        Dim coincideNombre As Boolean = String.IsNullOrEmpty(nombre) OrElse
        (cliente.Nombre IsNot Nothing AndAlso
         cliente.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
        Return coincideId AndAlso coincideNombre
    End Function
End Module
