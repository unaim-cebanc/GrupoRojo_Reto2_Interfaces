Public Module ReglasApi
    Public Function ClienteCoincide(cliente As Cliente, id As Integer, nombre As String) As Boolean
        Dim coincideId As Boolean = (id = 0) OrElse cliente.Id = id
        Dim coincideNombre As Boolean = String.IsNullOrEmpty(nombre) OrElse
        (cliente.Nombre IsNot Nothing AndAlso
         cliente.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
        Return coincideId AndAlso coincideNombre
    End Function

    Public Function ProductoCoincide(producto As Producto, id As Integer, nombre As String) As Boolean
        Dim coincideId As Boolean = (id = 0) OrElse producto.Id = id
        Dim coincideNombre As Boolean = String.IsNullOrEmpty(nombre) OrElse
            (producto.Nombre IsNot Nothing AndAlso
             producto.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
        Return coincideId AndAlso coincideNombre
    End Function


End Module
